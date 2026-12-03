-- Inicia desde master para comprobar si existe la base del inventario. GO separa lotes para la herramienta que ejecuta el archivo.
USE [master];
GO

-- Crea la base si todavía no existe. El script solo inicializa las tablas que faltan.
IF DB_ID(N'SupermercadoDB') IS NULL
    CREATE DATABASE [SupermercadoDB];
GO

-- Los comandos siguientes se ejecutan dentro de la base del inventario.
USE [SupermercadoDB];
GO

-- Si falla la creación de una tabla o la carga inicial, SQL Server revierte la transacción.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- El SKU combina el prefijo de la categoría con el ID. El primer producto de abarrotes recibe ABA-001.
IF OBJECT_ID(N'dbo.Abarrotes', N'U') IS NULL
BEGIN
    -- ID se incrementa desde 1 y es la clave primaria. VARCHAR(100) limita el nombre y DECIMAL(10,2) guarda centavos.
    CREATE TABLE dbo.[Abarrotes] (
        ID INT IDENTITY (1,1) PRIMARY KEY,
        Nombre_Producto VARCHAR(100) NOT NULL,
        Precio DECIMAL (10,2) NOT NULL,
        Existencias INT NOT NULL,
        SKU AS ('ABA-' + CASE WHEN ID < 1000 THEN RIGHT('000' + CAST (ID AS VARCHAR (10)), 3)
            ELSE CAST(ID AS VARCHAR (10)) END)
    );

    -- EXEC prepara el INSERT después de crear la tabla.
    EXEC (N'INSERT INTO dbo.[Abarrotes] (Nombre_Producto, Precio, Existencias) VALUES (''Arroz 1 kg'', 28.99, 5),(''Manteca'', 46.99, 5),(''Rib Eye 1 kg'', 28.99, 5);');
END;

-- Lácteos utiliza la misma estructura, con el prefijo LAC en el SKU.
IF OBJECT_ID(N'dbo.Lacteos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Lacteos] (
        ID INT IDENTITY (1,1) PRIMARY KEY,
        Nombre_Producto VARCHAR(100) NOT NULL,
        Precio DECIMAL (10,2) NOT NULL,
        Existencias INT NOT NULL,
        SKU AS ('LAC-' + CASE WHEN ID < 1000 THEN RIGHT('000' + CAST (ID AS VARCHAR (10)), 3)
            ELSE CAST(ID AS VARCHAR (10)) END)
    );

    EXEC (N'INSERT INTO dbo.[Lacteos] (Nombre_Producto, Precio, Existencias) VALUES (''Queso 500 Gr'', 28.99, 5),(''Crema 600 Gr'', 46.99, 5),(''Leche 1 Lto'', 28.99, 5);');
END;

-- Frutas y verduras guarda sus productos en su propia tabla y usa el prefijo FYV.
IF OBJECT_ID(N'dbo.FrutasVerduras', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[FrutasVerduras] (
        ID INT IDENTITY (1,1) PRIMARY KEY,
        Nombre_Producto VARCHAR(100) NOT NULL,
        Precio DECIMAL (10,2) NOT NULL,
        Existencias INT NOT NULL,
        SKU AS ('FYV-' + CASE WHEN ID < 1000 THEN RIGHT('000' + CAST (ID AS VARCHAR (10)), 3)
            ELSE CAST(ID AS VARCHAR (10)) END)
    );

    EXEC (N'INSERT INTO dbo.[FrutasVerduras](Nombre_Producto, Precio, Existencias) VALUES (''Manzana 1 kg'', 28.99, 5),(''Apio'', 46.99, 5),(''Naranja'', 28.99, 5);');
END;

-- Limpieza queda en una tabla independiente y sus SKU empiezan por LMP.
IF OBJECT_ID(N'dbo.Limpieza', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Limpieza] (
        ID INT IDENTITY (1,1) PRIMARY KEY,
        Nombre_Producto VARCHAR(100) NOT NULL,
        Precio DECIMAL (10,2) NOT NULL,
        Existencias INT NOT NULL,
        SKU AS ('LMP-' + CASE WHEN ID < 1000 THEN RIGHT('000' + CAST (ID AS VARCHAR (10)), 3)
            ELSE CAST(ID AS VARCHAR (10)) END)
    );

    EXEC (N'INSERT INTO dbo.[Limpieza](Nombre_Producto, Precio, Existencias) VALUES (''Cloro'', 28.99, 5),(''Detergente'', 46.99, 5),(''Jabon'', 28.99, 5);');
END;

-- Confirma las tablas y los productos iniciales creados en esta transacción.
COMMIT TRANSACTION;
GO
