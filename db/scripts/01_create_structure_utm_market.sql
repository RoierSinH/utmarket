/*
  =============================================================================
  Script de Creación de Estructura de Base de Datos - UTM Market
  Motor: Microsoft SQL Server 2022 Express
  Arquitecto: Senior Database Architect
  Fecha: 2026-02-27
  =============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Asegurar que se use la base de datos correcta
-- Nota: Se asume que [develop-utm14] es el nombre de la DB según el contexto del proyecto
USE [develop-utm14];
GO

-- 1. Tabla: Producto
-- Almacena el catálogo maestro de artículos disponibles para la venta.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100)       NOT NULL,
        [SKU]        VARCHAR(20)         NOT NULL,
        [Marca]      NVARCHAR(50)        NULL,
        [Precio]     DECIMAL(19,4)       NOT NULL,
        [Stock]      INT                 NOT NULL,
        
        -- Primary Key
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID]),
        
        -- Unique Constraints
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        
        -- Check Constraints para integridad de datos
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock]  CHECK ([Stock] >= 0)
    );
    
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END
GO

-- 2. Tabla: Venta
-- Encabezado de transacciones comerciales realizadas.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]        INT IDENTITY(1,1) NOT NULL,
        [Folio]          VARCHAR(20)         NOT NULL,
        [FechaVenta]     DATETIME            NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT                 NOT NULL,
        [TotalVenta]     DECIMAL(19,4)       NOT NULL,
        [Estatus]        TINYINT             NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada
        
        -- Primary Key
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID]),
        
        -- Unique Constraints
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        
        -- Check Constraints para integridad de datos
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3)), -- 1: Pendiente, 2: Completada, 3: Cancelada
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0)
    );
    
    PRINT 'Tabla [Venta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Venta] ya existe.';
END
GO

-- 3. Tabla: DetalleVenta
-- Relación 1:N que detalla los productos incluidos en cada venta.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT                 NOT NULL,
        [ProductoID]     INT                 NOT NULL,
        [PrecioUnitario] DECIMAL(19,4)       NOT NULL,
        [Cantidad]       INT                 NOT NULL,
        [TotalDetalle]   DECIMAL(19,4)       NOT NULL,
        
        -- Primary Key
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID]),
        
        -- Foreign Keys
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID]),
            
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),
        
        -- Check Constraints para integridad de datos
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_Precio]   CHECK ([PrecioUnitario] >= 0)
    );
    
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END
GO

-- 4. Tabla: Cliente
-- Almacena la información de los clientes registrados.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cliente]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Cliente] (
        [CustomerID] INT IDENTITY(1,1) NOT NULL,
        [FullName]   NVARCHAR(150)       NOT NULL,
        [Email]      NVARCHAR(100)       NOT NULL,
        [IsActive]   BIT                 NOT NULL DEFAULT 1,
        
        -- Primary Key
        CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([CustomerID]),
        
        -- Unique Constraints
        CONSTRAINT [UQ_Cliente_Email] UNIQUE ([Email])
    );
    
    PRINT 'Tabla [Cliente] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Cliente] ya existe.';
END
GO
