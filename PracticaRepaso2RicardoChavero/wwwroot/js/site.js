// Recorre los temas en orden y vuelve al primero después del último.
const catalogo = document.getElementById('catalogo');
const tituloInventario = document.getElementById('catalogo-titulo');
const avisoModo = document.getElementById('catalogo-modo');

if (catalogo && tituloInventario && avisoModo) {
    const temas = [
        { nombre: 'original', mensaje: 'Tema original' },
        { nombre: 'noche', mensaje: 'Modo nocturno desbloqueado' },
        { nombre: 'bosque', mensaje: 'Tema bosque' },
        { nombre: 'oceano', mensaje: 'Tema océano' }
    ];
    let temaActual = 0;

    tituloInventario.addEventListener('click', () => {
        temaActual = (temaActual + 1) % temas.length;
        const tema = temas[temaActual];
        catalogo.dataset.tema = tema.nombre;
        avisoModo.textContent = tema.mensaje;
    });
}
