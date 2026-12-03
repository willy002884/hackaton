using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace PracticaRepaso2RicardoChavero.Pages
{
    // Representa en C# una fila del inventario que se va a mostrar en pantalla.
    public class Producto
    {
        // El SKU identifica el producto. El prefijo distingue la categoría.
        public string SKU { get; set; } = "";
        // Nombre del producto tal como se muestra en la tabla.
        public string Nombre { get; set; } = "";
        // Decimal permite representar el precio con centavos.
        public decimal Precio { get; set; }
        // Cantidad de unidades disponibles, expresada como entero.
        public int Existencia { get; set; }
        // Etiqueta visible de la categoría a la que pertenece la fila.
        public string Categoria { get; set; } = "";
    }

    // Razor usa este modelo para procesar la página principal. Recibe la configuración y el registrador de errores.
    public class IndexModel(IConfiguration configuracion, ILogger<IndexModel> logger) : PageModel
    {
        // La instancia y el nombre de la base se configuran en appsettings.json.
        private readonly string conexionString = configuracion.GetConnectionString("Supermercado")
            ?? throw new InvalidOperationException("Falta la cadena de conexión Supermercado.");

        // Conserva el aviso para mostrarlo después de redirigir al usuario.
        [TempData]
        public string? MensajeSistema { get; set; }

        // La vista recorre esta lista para dibujar el inventario.
        public List<Producto> Productos { get; } = new();

        // Relaciona las opciones del formulario con las tablas permitidas.
        private static readonly Dictionary<string, string> Categorias = new()
        {
            { "Abarrotes", "Abarrotes" },
            { "Lacteos", "Lacteos" },
            { "Frutas y Verduras", "FrutasVerduras" },
            { "Limpieza", "Limpieza" }
        };

        // Al abrir la página, carga los productos de las cuatro categorías.
        public void OnGet()
        {
            try
            {
                // using libera la conexión al terminar este bloque, incluso si ocurre un error.
                using var conexion = new SqlConnection(conexionString);
                conexion.Open();

                // UNION ALL reúne todas las filas en una sola lista para la vista.
                var consultas = Categorias.Select(categoria =>
                {
                    var columnas = ObtenerColumnas(conexion, categoria.Value);
                    return $"SELECT SKU, [{columnas.Nombre}], N'{categoria.Key}', Precio, [{columnas.Existencia}] FROM dbo.[{categoria.Value}]";
                });
                // Une los SELECT y ejecuta la consulta final. El lector avanza una fila por vez.
                using var comando = new SqlCommand(string.Join(" UNION ALL ", consultas), conexion);
                using var reader = comando.ExecuteReader();
                // Cada llamada a Read avanza una fila. Los índices empiezan en cero y siguen el orden del SELECT.
                while (reader.Read())
                {
                    Productos.Add(new Producto
                    {
                        SKU = reader.GetString(0),
                        Nombre = reader.GetString(1),
                        Categoria = reader.GetString(2),
                        Precio = reader.GetDecimal(3),
                        Existencia = reader.GetInt32(4)
                    });
                }
            }
            // El registro guarda el detalle técnico. El formulario muestra un texto breve para el usuario.
            catch (SqlException ex)
            {
                logger.LogError(ex, "Error al cargar los productos de SupermercadoDB.");
                MensajeSistema = "No se pudo cargar el almacén. Revisa la conexión y la configuración de SupermercadoDB.";
            }
        }

        // Vuelve a validar el formulario en el servidor antes de guardar.
        public IActionResult OnPost(string nombre, decimal precio, int existencia, string categoria)
        {
            // Elimina espacios al principio y al final. Un nombre ausente se trata como texto vacío.
            nombre = nombre?.Trim() ?? "";
            // Rechaza conversiones fallidas, nombres fuera de tamaño, precios fuera de rango, existencias negativas y categorías desconocidas.
            if (!ModelState.IsValid || nombre.Length is 0 or > 100 ||
                precio < 0.01m || precio > 99999999.99m || existencia < 0 ||
                categoria is null || !Categorias.TryGetValue(categoria, out var tabla))
            {
                MensajeSistema = "Por favor, complete todos los campos correctamente.";
                return RedirectToPage("/Index");
            }

            try
            {
                using var conexion = new SqlConnection(conexionString);
                conexion.Open();

                var columnas = ObtenerColumnas(conexion, tabla);
                // La tabla sale del diccionario. Los parámetros mantienen los datos del formulario separados de la consulta.
                string consulta = $"""
                    INSERT INTO dbo.[{tabla}] ([{columnas.Nombre}], Precio, [{columnas.Existencia}])
                    OUTPUT INSERTED.SKU
                    VALUES (@Nombre, @Precio, @Existencia);
                    """;
                using var comando = new SqlCommand(consulta, conexion);
                comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                // Coincide con DECIMAL(10,2) de SQL Server: diez dígitos en total y dos decimales.
                var parametroPrecio = comando.Parameters.Add("@Precio", SqlDbType.Decimal);
                parametroPrecio.Precision = 10;
                parametroPrecio.Scale = 2;
                parametroPrecio.Value = precio;
                comando.Parameters.Add("@Existencia", SqlDbType.Int).Value = existencia;

                // OUTPUT devuelve el SKU que SQL Server calculó para la fila nueva.
                var sku = (string)comando.ExecuteScalar()!;
                MensajeSistema = $"Producto agregado correctamente. SKU: {sku}";
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Error al agregar un producto a SupermercadoDB.");
                MensajeSistema = "No se pudo agregar el producto. Revisa la conexión y la configuración de SupermercadoDB.";
            }

            // Redirige a GET para que actualizar la página no repita el alta.
            return RedirectToPage("/Index");
        }

        // Devuelve los dos nombres de columna que se usarán en el SELECT o el INSERT.
        private static (string Nombre, string Existencia) ObtenerColumnas(SqlConnection conexion, string tabla)
        {
            // COL_LENGTH devuelve NULL si la columna no existe. Así se elige el nombre que usa cada tabla.
            using var comando = new SqlCommand("""
                SELECT
                    CASE WHEN COL_LENGTH(@Tabla, 'Nombre_Producto') IS NULL THEN 0 ELSE 1 END,
                    CASE WHEN COL_LENGTH(@Tabla, 'Existencias') IS NULL THEN 0 ELSE 1 END;
                """, conexion);
            // Pasa a COL_LENGTH el nombre completo de una tabla del esquema dbo.
            comando.Parameters.Add("@Tabla", SqlDbType.NVarChar, 128).Value = $"dbo.{tabla}";
            using var reader = comando.ExecuteReader();
            // El SELECT de metadatos siempre devuelve una fila con dos indicadores.
            reader.Read();
            return (reader.GetInt32(0) == 1 ? "Nombre_Producto" : "Nombre",
                    reader.GetInt32(1) == 1 ? "Existencias" : "Existencia");
        }
    }
}
