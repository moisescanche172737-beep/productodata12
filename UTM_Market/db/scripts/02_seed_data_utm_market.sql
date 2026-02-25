/*
===============================================================================
SEEDER DE DATOS - UTM MARKET 2025
Descripción: Carga de 250 productos de alta rotación (Tienditas México).
Estándar: EAN-13 (Prefijo 750), Precios proyectados 2025.
===============================================================================
*/

USE desarrollador_utm_mscr;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

BEGIN TRY
    PRINT 'Limpiando tabla Producto...';
    -- Eliminamos dependencias si existen (DetalleVenta) antes de truncar o limpiar
    IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
    BEGIN
        DELETE FROM [dbo].[DetalleVenta];
    END
    
    DELETE FROM [dbo].[Producto];
    DBCC CHECKIDENT ('dbo.Producto', RESEED, 0);

    PRINT 'Iniciando carga masiva de productos...';
    SET IDENTITY_INSERT [dbo].[Producto] ON;

