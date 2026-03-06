1. Script DDL (SQL Server):
   - Crear tabla `Clientes` con atributos:
     * CustomerID (INT IDENTITY PRIMARY KEY)
     * FullName (NVARCHAR(200) NOT NULL)
     * Email (NVARCHAR(320) NOT NULL UNIQUE)
     * IsActive (BIT NOT NULL DEFAULT 1)
   - Validar formato de `Email` mediante constraint CHECK (opcional).

2. Entidad de Dominio (Customer.cs):
   - Implementar propiedad `Email` con validación en el setter usando `field` (C# 14).
   - Usar Primary Constructor para inicialización.

3. Interfaz en capa Core (`ICustomerRepository.cs`):
   - `Task<Customer?> GetByEmailAsync(string email)`
   - `Task AddAsync(Customer customer)`

4. Implementación en capa Infrastructure:
   - Crear repositorio concreto con mapeo manual usando `SqlDataReader`.
   - Inyección de dependencias mediante Primary Constructor.

5. Estándares de codificación:
   - Uso obligatorio de Primary Constructors.
   - Evitar ORM, usar ADO.NET puro para compatibilidad con Native AOT.