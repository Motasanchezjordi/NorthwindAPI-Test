# Northwind API — .NET 8 + MySQL

API REST desarrollada en .NET 8 con Entity Framework Core para administrar *Productos* y *Categorías* de la base de datos Northwind. Incluye operaciones CRUD completas, validaciones de integridad de datos y cobertura de pruebas unitarias con xUnit.

---

## Tecnologías utilizadas

- .NET 8
- Entity Framework Core (Pomelo.EntityFrameworkCore.MySql)
- MySQL Server 8.0+
- xUnit + EF Core InMemory (pruebas unitarias)
- Swagger / OpenAPI

---

## Requisitos previos

- .NET 8 SDK
- MySQL Server 8.0 o superior
- Cliente SQL (MySQL Workbench, DBeaver, etc.)

---

## Configuración e instalación

### 1. Clonar el repositorio

bash
git clone https://github.com/Motasanchezjordi/NorthwindAPI-Test.git
cd NorthwindAPI


### 2. Preparar la base de datos

#### 2.1 Importar el script base de Northwind

Importa el script original de Northwind en tu servidor MySQL. Puedes obtenerlo desde:
https://github.com/dalers/mywind

#### 2.2 Ejecutar el script de migración

El script original almacena las categorías como texto (VARCHAR) dentro de la tabla products, sin una tabla categories independiente. Para cumplir con el requerimiento de consultar categorías por ID y mantener integridad referencial, se realizó una normalización a Tercera Forma Normal.

Ejecuta el siguiente script en tu base de datos northwind:

sql
USE northwind;

-- 1. Crear tabla de categorías
CREATE TABLE categories (
  id INT NOT NULL AUTO_INCREMENT,
  category_name VARCHAR(50) NOT NULL,
  PRIMARY KEY (id)
);

-- 2. Migrar los valores únicos a la nueva tabla
INSERT INTO categories (category_name)
SELECT DISTINCT category FROM products
WHERE category IS NOT NULL AND category != '';

-- 3. Agregar columna de relación a productos
ALTER TABLE products
ADD COLUMN category_id INT NULL;

-- 4. Asignar el ID correcto a cada producto
UPDATE products p
JOIN categories c ON p.category = c.category_name
SET p.category_id = c.id;

-- 5. Eliminar la columna de texto obsoleta y establecer FK
ALTER TABLE products DROP COLUMN category;

ALTER TABLE products
ADD CONSTRAINT fk_products_categories
FOREIGN KEY (category_id) REFERENCES categories (id);


### 3. Configurar la cadena de conexión

Edita appsettings.json y reemplaza con los datos de tu entorno:

json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=northwind;User=TU_USUARIO;Password=TU_PASSWORD;"
  }
}


### 4. Ejecutar la aplicación

bash
dotnet run --project NorthwindAPI


La API quedará disponible en https://localhost:7168 (o el puerto definido en tu launchSettings.json).
Swagger UI en: https://localhost:7168/swagger

---

## Pruebas unitarias

Las pruebas viven en el proyecto NorthwindAPI.Tests y usan Microsoft.EntityFrameworkCore.InMemory para correr sin depender de MySQL.

Para ejecutarlas:

bash
dotnet test


Casos cubiertos en ProductsControllerTests:

| Caso | Resultado esperado |
|------|--------------------|
| Producto con nombre vacío | 400 Bad Request |
| Producto con precio igual a 0 | 400 Bad Request |
| Producto con categoría inexistente | 400 Bad Request |
| Producto con datos válidos | 201 Created |
| PUT con ID de URL distinto al del body | 400 Bad Request |
| GET con ID inexistente | 404 Not Found |

---

## Endpoints disponibles

### Categorías

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | /api/categories | Obtiene todas las categorías |
| GET | /api/categories/{id} | Obtiene una categoría por ID |

### Productos

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | /api/products | Obtiene todos los productos (incluye categoría) |
| GET | /api/products/{id} | Obtiene un producto por ID |
| POST | /api/products | Crea un nuevo producto |
| PUT | /api/products/{id} | Actualiza un producto existente |
| DELETE | /api/products/{id} | Elimina un producto |

#### Ejemplo de cuerpo para POST / PUT

json
{
  "productName": "Producto Ejemplo",
  "listPrice": 29.99,
  "categoryId": 1
}


> *Nota:* En el PUT, el id del body debe coincidir con el id de la URL. No se permite modificar el ID de un producto existente.

---

## Decisiones técnicas

*Normalización de la base de datos*
El diseño original de Northwind guarda las categorías como texto dentro de products. Se identificó esto como una falla de diseño y se migró a un esquema relacional normalizado (3FN), creando la tabla categories y estableciendo la llave foránea correspondiente.

*Prevención de ciclos infinitos en JSON*
La relación bidireccional entre Product y Category genera bucles al serializar. Se resolvió con ReferenceHandler.IgnoreCycles en Program.cs y [JsonIgnore] en la propiedad de navegación de Category.

*Configuración del DbContext*
Se eliminó el método OnConfiguring del contexto generado, delegando la cadena de conexión completamente a Program.cs vía inyección de dependencias. Esto permite inyectar una base de datos en memoria en las pruebas sin modificar el código de producción.

---

## Áreas de mejora

- Autenticación y autorización con JWT.
- Paginación en los endpoints GET de listas.
- Implementación de la entidad Suppliers (opcional en los requerimientos).
- Pruebas de integración adicionales.