USE desarrollador_utm_mscr;
GO

-- Drop tables if they exist to ensure a clean slate for script execution
IF OBJECT_ID('detalles_de_ventas', 'U') IS NOT NULL
    DROP TABLE detalles_de_ventas;
GO

IF OBJECT_ID('ventas', 'U') IS NOT NULL
    DROP TABLE ventas;
GO

IF OBJECT_ID('productos', 'U') IS NOT NULL
    DROP TABLE productos;
GO

-- Create 'productos' table
CREATE TABLE productos (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(255) NOT NULL,
    Marca NVARCHAR(255) NOT NULL,
    SKU NVARCHAR(50) UNIQUE NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL,
    Stock INT NOT NULL
);
GO

-- Create 'ventas' table
CREATE TABLE ventas (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Folio NVARCHAR(50) UNIQUE NOT NULL,
    Fecha_de_venta DATETIME NOT NULL DEFAULT GETDATE(),
    Metodo_de_pago NVARCHAR(50) NOT NULL,
    Total_productos_vendidos INT NOT NULL,
    Total_de_la_venta DECIMAL(10, 2) NOT NULL
);
GO

-- Create 'detalles_de_ventas' table
CREATE TABLE detalles_de_ventas (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Venta_ID INT NOT NULL,
    Producto_ID INT NOT NULL,
    Precio_unitario DECIMAL(10, 2) NOT NULL,
    Cantidad_de_Productos INT NOT NULL,
    Total_del_detalle DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (Venta_ID) REFERENCES ventas(ID),
    FOREIGN KEY (Producto_ID) REFERENCES productos(ID)
);
GO