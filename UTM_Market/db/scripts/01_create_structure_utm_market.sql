/*
===============================================================================
ARQUITECTURA DE BASE DE DATOS - UTM MARKET
Motor: Microsoft SQL Server 2022 Express
Base de Datos: desarrollador_utm_mscr
Descripción: Creación de tablas base para gestión de productos y ventas.
===============================================================================
*/

USE desarrollador_utm_mscr;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

PRINT 'Iniciando creación de estructura de tablas...';

-- =============================================
-- 1. TABLA: Producto
-- Almacena el catálogo de artículos disponibles.
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100) NOT NULL,
        [SKU]        VARCHAR(20) NOT NULL,
        [Marca]      NVARCHAR(50) NULL,
        [Precio]     DECIMAL(19,4) NOT NULL,
        [Stock]      INT NOT NULL,
        
        -- Restricciones
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock]  CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END

-- =============================================
-- 2. TABLA: Venta
-- Encabezado de transacciones comerciales.
-- Estatus: 1=Pendiente, 2=Completada, 3=Cancelada
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]       INT IDENTITY(1,1) NOT NULL,
        [Folio]         VARCHAR(20) NOT NULL,
        [FechaVenta]    DATETIME NOT NULL DEFAULT (GETDATE()),
        [TotalArticulos] INT NOT NULL,
        [TotalVenta]    DECIMAL(19,4) NOT NULL,
        [Estatus]       TINYINT NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada
        
        -- Restricciones
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0),
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3))
    );
    PRINT 'Tabla [Venta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Venta] ya existe.';
END

-- =============================================
-- 3. TABLA: DetalleVenta
-- Relación N:N entre Venta y Producto con datos históricos.
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT NOT NULL,
        [ProductoID]     INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad]       INT NOT NULL,
        [TotalDetalle]   DECIMAL(19,4) NOT NULL,
        
        -- Restricciones
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT [CK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END

PRINT 'Proceso de creación de estructura finalizado.';
GO
