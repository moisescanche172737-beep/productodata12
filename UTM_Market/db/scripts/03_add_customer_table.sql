/*
================================================================================
Script: 03_create_structure_customer.sql
Description: Arquitectura de tabla Customer para el sistema UTM_Market.
Database: desarrollador_utm_mscr
Motor: Microsoft SQL Server 2022 Express
================================================================================
*/

USE USE desarrollador_utm_mscr;
GO

-- Configuraciones de seguridad y eficiencia
SET NOCOUNT ON;     -- Reduce el tráfico de red al evitar mensajes de "n filas afectadas"
SET XACT_ABORT ON;  -- Revierte la transacción si ocurre un error en tiempo de ejecución
GO

PRINT 'Iniciando validación de estructura para la tabla [Customer]...';

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customer' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        CREATE TABLE dbo.Customer (
            -- Identificador Único: Autoincremental para optimizar índices clúster
            CustomerId INT IDENTITY(1,1) NOT NULL,
            
            -- Datos de Usuario: NVARCHAR para soporte internacional (Unicode)
            FullName NVARCHAR(150) NOT NULL,
            
            -- Correo Electrónico: Índice único para integridad de datos
            Email NVARCHAR(150) NOT NULL,
            
            -- Estado: BIT para optimización de almacenamiento (1 byte)
            IsActive BIT NOT NULL CONSTRAINT DF_Customer_IsActive DEFAULT 1,
            
            -- Restricciones de Integridad
            CONSTRAINT PK_Customer PRIMARY KEY CLUSTERED (CustomerId),
            CONSTRAINT UQ_Customer_Email UNIQUE (Email),
            
            -- Validación de Formato: Regla de negocio básica para emails
            CONSTRAINT CK_Customer_Email CHECK (Email LIKE '%@%.%')
        );

        -- Comentarios de Arquitectura (Metadata)
        EXEC sys.sp_addextendedproperty 
            @name = N'MS_Description', @value = N'Tabla maestra de clientes del sistema.', 
            @level0type = N'SCHEMA', @level0name = N'dbo', 
            @level1type = N'TABLE', @level1name = N'Customer';

        COMMIT TRANSACTION;
        PRINT 'Tabla [Customer] creada exitosamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        PRINT 'ERROR: No se pudo crear la tabla [Customer]. Detalle: ' + ERROR_MESSAGE();
    END CATCH
END
ELSE
BEGIN
    PRINT 'Aviso: La tabla [Customer] ya existe en la base de datos.';
END
GO