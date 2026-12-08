# CrudPractica - Agenda de Contactos (ASP.NET Core MVC)

Aplicación web CRUD (Crear, Leer, Actualizar y Eliminar) desarrollada con **ASP.NET Core MVC (.NET 9)** y **SQL Server** utilizando ADO.NET (`Microsoft.Data.SqlClient`) y Procedimientos Almacenados.

## Tecnologías utilizadas

* **Backend:** C# / ASP.NET Core MVC (.NET 9)
* **Base de datos:** SQL Server (ADO.NET + Stored Procedures)
* **Frontend:** HTML5, Razor Views (`.cshtml`), Bootstrap 5

## Estructura del proyecto

* `Controllers/MantenedorController.cs`: Controlador principal que gestiona las vistas y peticiones HTTP (`listar`, `guardar`, `actualizar`, `eliminar`).
* `Datos/Conexion.cs`: Clase encargada de obtener la cadena de conexión desde `appsettings.json`.
* `Datos/contactoDatos.cs`: Capa de acceso a datos que ejecuta los procedimientos almacenados en SQL Server.
* `Models/contactoModel.cs`: Modelo de datos del contacto (`id`, `nombre`, `telefono`, `correo`).
* `Views/Mantenedor/`: Vistas Razor para cada operación del CRUD.

## Configuración de la Base de Datos

1. Crea una base de datos llamada `CrudPractica` en SQL Server.
2. Ejecuta el siguiente script para crear la tabla y los procedimientos almacenados necesarios:

```sql
CREATE DATABASE CrudPractica;
GO

USE CrudPractica;
GO

CREATE TABLE contacto (
    con_id INT IDENTITY(1,1) PRIMARY KEY,
    con_nombre VARCHAR(100),
    con_telefono VARCHAR(20),
    con_correo VARCHAR(100)
);
GO

CREATE PROCEDURE ps_listar
AS
BEGIN
    SELECT con_id, con_nombre, con_telefono, con_correo FROM contacto;
END
GO

CREATE PROCEDURE ps_guardar
    @nombre VARCHAR(100),
    @telefono VARCHAR(20),
    @correo VARCHAR(100)
AS
BEGIN
    INSERT INTO contacto (con_nombre, con_telefono, con_correo)
    VALUES (@nombre, @telefono, @correo);
END
GO

CREATE PROCEDURE ps_actualizar
    @id INT,
    @nombre VARCHAR(100),
    @telefono VARCHAR(20),
    @correo VARCHAR(100)
AS
BEGIN
    UPDATE contacto
    SET con_nombre = @nombre,
        con_telefono = @telefono,
        con_correo = @correo
    WHERE con_id = @id;
END
GO

CREATE PROCEDURE ps_eliminar
    @id INT
AS
BEGIN
    DELETE FROM contacto WHERE con_id = @id;
END
GO
