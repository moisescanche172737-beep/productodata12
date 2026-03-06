/*
================================================================================
Script: 04_seed_data_customers.sql
Description: Inserta 20 clientes de ejemplo en la tabla Clientes.
Database: desarrollador_utm_mscr
Motor: Microsoft SQL Server 2022 Express
================================================================================
*/

-- Uncomment the following lines if you need to set the database context
-- USE desarrollador_utm_mscr;
-- GO

INSERT INTO Clientes (FullName, Email, IsActive) VALUES
('Ana García', 'ana.garcia@example.com', 1),
('Luis Rodríguez', 'luis.rodriguez@example.com', 1),
('María González', 'maria.gonzalez@example.com', 1),
('Juan Fernández', 'juan.fernandez@example.com', 0),
('Sofía López', 'sofia.lopez@example.com', 1),
('Carlos Martínez', 'carlos.martinez@example.com', 1),
('Laura Sánchez', 'laura.sanchez@example.com', 1),
('José Pérez', 'jose.perez@example.com', 1),
('Elena Gómez', 'elena.gomez@example.com', 1),
('Miguel Martín', 'miguel.martin@example.com', 0),
('Carmen Jiménez', 'carmen.jimenez@example.com', 1),
('David Ruiz', 'david.ruiz@example.com', 1),
('Paula Hernández', 'paula.hernandez@example.com', 1),
('Javier Díaz', 'javier.diaz@example.com', 1),
('Isabel Moreno', 'isabel.moreno@example.com', 1),
('Francisco Álvarez', 'francisco.alvarez@example.com', 0),
('Marta Romero', 'marta.romero@example.com', 1),
('Antonio Alonso', 'antonio.alonso@example.com', 1),
('Cristina Gutiérrez', 'cristina.gutierrez@example.com', 1),
('Manuel Navarro', 'manuel.navarro@example.com', 1);
