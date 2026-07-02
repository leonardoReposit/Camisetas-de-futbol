USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'futbol_camiseta_db')
    DROP DATABASE futbol_camiseta_db;
GO

CREATE DATABASE futbol_camiseta_db;
GO

USE futbol_camiseta_db;
GO

-- ============================================================
-- TABLA 1: ROLES
-- ============================================================
CREATE TABLE roles (
    id_rol      INT IDENTITY(1,1) PRIMARY KEY,
    nombre_rol  VARCHAR(50) NOT NULL UNIQUE
);
GO

-- ============================================================
-- TABLA 2: USUARIOS
-- ============================================================
CREATE TABLE usuarios (
    id_usuario    INT IDENTITY(1,1) PRIMARY KEY,
    id_rol        INT NOT NULL,
    nombre        VARCHAR(100) NOT NULL,
    email         VARCHAR(150) NOT NULL UNIQUE,
    password      VARCHAR(200) NOT NULL,
    CONSTRAINT fk_usuario_rol FOREIGN KEY (id_rol) REFERENCES roles(id_rol)
);
GO

-- ============================================================
-- TABLA 3: MARCAS
-- ============================================================
CREATE TABLE marcas (
    id_marca     INT IDENTITY(1,1) PRIMARY KEY,
    nombre_marca VARCHAR(100) NOT NULL UNIQUE,
    activo       BIT DEFAULT 1,
    imagen_url   VARCHAR(500) NULL
);
GO

-- ============================================================
-- TABLA 4: TIPOS DE CAMISETA
-- ============================================================
CREATE TABLE tipos_camiseta (
    id_tipo     INT IDENTITY(1,1) PRIMARY KEY,
    nombre_tipo VARCHAR(20) NOT NULL CHECK (nombre_tipo IN ('LOCAL','VISITA','ENTRENAMIENTO'))
);
GO

-- ============================================================
-- TABLA 5: EQUIPOS
-- ============================================================
CREATE TABLE equipos (
    id_equipo     INT IDENTITY(1,1) PRIMARY KEY,
    nombre_equipo VARCHAR(150) NOT NULL UNIQUE,
    imagen_url    VARCHAR(500),
    activo        BIT DEFAULT 1
);
GO

-- ============================================================
-- TABLA 6: CAMISETAS
-- ============================================================
CREATE TABLE camisetas (
    id_camiseta INT IDENTITY(1,1) PRIMARY KEY,
    id_equipo   INT NOT NULL,
    id_marca    INT NOT NULL,
    id_tipo     INT NOT NULL,
    nombre      VARCHAR(150) NOT NULL,
    talla       VARCHAR(5) NOT NULL CHECK (talla IN ('XS','S','M','L','XL','XXL')),
    precio      DECIMAL(10,2) NOT NULL,
    stock       INT NOT NULL DEFAULT 0,
    imagen_url  VARCHAR(500),
    activo      BIT DEFAULT 1,
    CONSTRAINT fk_camiseta_equipo FOREIGN KEY (id_equipo) REFERENCES equipos(id_equipo),
    CONSTRAINT fk_camiseta_marca  FOREIGN KEY (id_marca)  REFERENCES marcas(id_marca),
    CONSTRAINT fk_camiseta_tipo   FOREIGN KEY (id_tipo)   REFERENCES tipos_camiseta(id_tipo)
);
GO

-- ============================================================
-- TABLA 7: BOLETAS
-- ============================================================
CREATE TABLE boletas (
    id_boleta     INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario    INT NOT NULL,
    fecha_venta   DATETIME DEFAULT GETDATE(),
    total         DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT fk_boleta_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);
GO

-- ============================================================
-- TABLA 7: DETALLE_VENTAS
-- ============================================================
CREATE TABLE detalle_ventas (
    id_detalle  INT IDENTITY(1,1) PRIMARY KEY,
    id_boleta   INT NOT NULL,
    id_camiseta INT NOT NULL,
    cantidad    INT NOT NULL DEFAULT 1,
    precio_unit DECIMAL(10,2) NOT NULL,
    subtotal    AS (cantidad * precio_unit) PERSISTED,
    CONSTRAINT fk_detalle_boleta   FOREIGN KEY (id_boleta)   REFERENCES boletas(id_boleta),
    CONSTRAINT fk_detalle_camiseta FOREIGN KEY (id_camiseta) REFERENCES camisetas(id_camiseta)
);
GO

-- ============================================================
-- INSERTS
-- ============================================================

INSERT INTO roles (nombre_rol) VALUES
    ('ADMIN'),
    ('USUARIO');
GO

INSERT INTO usuarios (id_rol, nombre, email, password) VALUES
    (1, 'Carlos Ramirez',  'admin@futbol.com',  'usu123'),
    (2, 'Maria Gonzalez',  'maria@email.com',   'usu123'),
    (2, 'Luis Perez',      'luis@futbol.com',   'usu123');
GO

INSERT INTO marcas (nombre_marca, activo) VALUES
    ('Nike',        1),
    ('Adidas',      1),
    ('Puma',        1),
    ('New Balance', 1),
    ('Umbro',       1),
    ('Kappa',       1);
GO

INSERT INTO tipos_camiseta (nombre_tipo) VALUES
    ('LOCAL'),
    ('VISITA'),
    ('ENTRENAMIENTO');
GO

INSERT INTO equipos (nombre_equipo, imagen_url, activo) VALUES
    ('Alianza Lima',      'https://example.com/alianza.png',    1),
    ('Barcelona',         'https://example.com/barcelona.png',  1),
    ('Juventus',          'https://example.com/juventus.png',   1),
    ('Chelsea',           'https://example.com/chelsea.png',    1),
    ('PSG',               'https://example.com/psg.png',        1),
    ('Real Madrid',       'https://example.com/realmadrid.png', 1),
    ('Bayern Munich',     'https://example.com/bayern.png',     1),
    ('Arsenal',           'https://example.com/arsenal.png',    1),
    ('River Plate',       'https://example.com/river.png',      1),
    ('Selección Peruana', 'https://example.com/peru.png',       1),
    ('Borussia Dortmund', 'https://example.com/dortmund.png',   1),
    ('AC Milan',          'https://example.com/acmilan.png',    1),
    ('Valencia',          'https://example.com/valencia.png',   1),
    ('Manchester City',   'https://example.com/mancity.png',    1);
GO

INSERT INTO camisetas (id_equipo, id_marca, id_tipo, nombre, talla, precio, stock, activo) VALUES
    -- Alianza Lima (1)
    (1, 1, 1, 'Alianza Lima',       'L',   150.00, 50, 1),
    (1, 4, 2, 'Alianza Lima',       'S',   140.00, 30, 1),
    (1, 2, 3, 'Alianza Lima',       'M',   135.00,  8, 1),
    (1, 3, 1, 'Alianza Lima',       'XL',  155.00,  0, 1),
    -- Barcelona (2) - Nike
    (2, 1, 1, 'Barcelona',          'L',   160.00, 40, 1),
    (2, 1, 2, 'Barcelona',          'M',   165.00, 35, 1),
    (2, 1, 3, 'Barcelona',          'S',   145.00, 25, 1),
    (2, 1, 1, 'Barcelona',          'XXL', 170.00,  3, 1),
    -- Juventus (3) - Adidas
    (3, 2, 2, 'Juventus',           'M',   200.00, 25, 1),
    (3, 2, 1, 'Juventus',           'L',   195.00, 30, 1),
    (3, 2, 3, 'Juventus',           'S',   180.00, 20, 1),
    (3, 2, 2, 'Juventus',           'XL',  210.00,  0, 1),
    -- Chelsea (4)
    (4, 1, 1, 'Chelsea',            'S',   180.00, 35, 1),
    (4, 5, 3, 'Chelsea',            'L',   170.00,  5, 1),
    (4, 3, 2, 'Chelsea',            'M',   175.00, 25, 1),
    (4, 4, 2, 'Chelsea',            'XXL', 190.00,  0, 1),
    -- PSG (5) - Nike
    (5, 1, 2, 'PSG',                'XL',  210.00,  0, 1),
    (5, 1, 1, 'PSG',                'M',   205.00, 30, 1),
    (5, 1, 3, 'PSG',                'L',   195.00, 15, 1),
    (5, 1, 2, 'PSG',                'S',   200.00,  4, 1),
    -- Real Madrid (6) - Adidas
    (6, 2, 2, 'Real Madrid',        'M',   220.00, 30, 1),
    (6, 2, 1, 'Real Madrid',        'L',   230.00, 25, 1),
    (6, 2, 3, 'Real Madrid',        'XL',  215.00, 20, 1),
    (6, 2, 2, 'Real Madrid',        'S',   225.00,  0, 1),
    -- Bayern Munich (7) - Adidas
    (7, 2, 1, 'Bayern Munich',      'M',   190.00, 30, 1),
    (7, 2, 3, 'Bayern Munich',      'L',   185.00,  7, 1),
    (7, 2, 2, 'Bayern Munich',      'S',   175.00, 25, 1),
    (7, 2, 1, 'Bayern Munich',      'XXL', 195.00, 10, 1),
    -- Arsenal (8)
    (8, 4, 2, 'Arsenal',            'L',   175.00, 45, 1),
    (8, 1, 1, 'Arsenal',            'M',   170.00, 30, 1),
    (8, 6, 3, 'Arsenal',            'XL',  180.00,  0, 1),
    (8, 2, 1, 'Arsenal',            'S',   165.00,  2, 1),
    -- River Plate (9)
    (9, 2, 1, 'River Plate',        'XL',  160.00, 20, 1),
    (9, 5, 2, 'River Plate',        'M',   155.00, 30, 1),
    (9, 3, 3, 'River Plate',        'L',   150.00, 25, 1),
    (9, 6, 2, 'River Plate',        'S',   158.00,  6, 1),
    -- Selección Peruana (10)
    (10, 3, 3, 'Selección Peruana', 'XL',  180.00, 40, 1),
    (10, 4, 1, 'Selección Peruana', 'L',   185.00, 35, 1),
    (10, 2, 2, 'Selección Peruana', 'M',   175.00, 20, 1),
    (10, 5, 1, 'Selección Peruana', 'S',   170.00,  0, 1),
    -- Borussia Dortmund (11) - Puma
    (11, 3, 1, 'Borussia Dortmund', 'M',   185.00, 35, 1),
    (11, 3, 2, 'Borussia Dortmund', 'L',   190.00, 20, 1),
    (11, 3, 3, 'Borussia Dortmund', 'XL',  180.00,  3, 1),
    (11, 3, 2, 'Borussia Dortmund', 'S',   178.00, 22, 1),
    -- AC Milan (12)
    (12, 3, 2, 'AC Milan',          'L',   170.00, 40, 1),
    (12, 4, 1, 'AC Milan',          'M',   175.00, 30, 1),
    (12, 6, 3, 'AC Milan',          'S',   160.00,  9, 1),
    (12, 1, 1, 'AC Milan',          'XXL', 185.00,  0, 1),
    -- Valencia (13)
    (13, 6, 3, 'Valencia',          'S',   120.00, 55, 1),
    (13, 1, 1, 'Valencia',          'M',   125.00, 30, 1),
    (13, 5, 2, 'Valencia',          'L',   130.00,  1, 1),
    (13, 3, 1, 'Valencia',          'XL',  135.00, 15, 1),
    -- Manchester City (14)
    (14, 3, 1, 'Manchester City',   'XXL', 195.00,  0, 1),
    (14, 4, 2, 'Manchester City',   'M',   200.00, 30, 1),
    (14, 2, 3, 'Manchester City',   'L',   190.00, 20, 1),
    (14, 6, 1, 'Manchester City',   'XL',  205.00, 12, 1);
GO

INSERT INTO boletas (id_usuario, total) VALUES
    (2, 370.00),
    (2, 180.00);
GO

INSERT INTO detalle_ventas (id_boleta, id_camiseta, cantidad, precio_unit) VALUES
    (1, 1, 1, 150.00),
    (1, 2, 1, 220.00),
    (2, 3, 1, 180.00);
GO

-- ============================================================
-- STORED PROCEDURES
-- ============================================================

-- ─────────────────────────────────────────
-- ROLES
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_roles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_rol AS IdRol, nombre_rol AS NombreRol FROM roles ORDER BY id_rol;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_rol
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_rol AS IdRol, nombre_rol AS NombreRol FROM roles WHERE id_rol = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_rol
    @nombre VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO roles (nombre_rol) VALUES (@nombre);
    SELECT SCOPE_IDENTITY() AS id_rol_nuevo;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_rol
    @id     INT,
    @nombre VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE roles SET nombre_rol = @nombre WHERE id_rol = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_rol
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM roles WHERE id_rol = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

-- ─────────────────────────────────────────
-- USUARIOS
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_usuarios
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.id_usuario AS IdUsuario, u.nombre AS Nombre, u.email AS Email, u.id_rol AS IdRol, r.nombre_rol AS NombreRol
    FROM   usuarios u
    JOIN   roles r ON u.id_rol = r.id_rol
    ORDER  BY u.id_usuario;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_usuario
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.id_usuario AS IdUsuario, u.nombre AS Nombre, u.email AS Email, u.id_rol AS IdRol, r.nombre_rol AS NombreRol
    FROM   usuarios u JOIN roles r ON u.id_rol = r.id_rol
    WHERE  u.id_usuario = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_usuario
    @id_rol  INT,
    @nombre  VARCHAR(100),
    @email   VARCHAR(150),
    @password VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO usuarios (id_rol, nombre, email, password)
    VALUES (@id_rol, @nombre, @email, @password);
    SELECT SCOPE_IDENTITY() AS id_usuario_nuevo;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_usuario
    @id      INT,
    @id_rol  INT,
    @nombre  VARCHAR(100),
    @email   VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE usuarios
    SET    id_rol = @id_rol, nombre = @nombre, email = @email
    WHERE  id_usuario = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_usuario_password
    @id       INT,
    @password VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE usuarios SET password = @password WHERE id_usuario = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_usuario
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM usuarios WHERE id_usuario = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_usuario_por_email
    @email VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.id_usuario AS IdUsuario, u.nombre AS Nombre, u.email AS Email, u.password AS Password, u.id_rol AS IdRol, r.nombre_rol AS NombreRol
    FROM   usuarios u
    JOIN   roles r ON u.id_rol = r.id_rol
    WHERE  u.email = @email;
END;
GO

-- ─────────────────────────────────────────
-- MARCAS
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_marcas
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_marca AS IdMarca, nombre_marca AS NombreMarca, activo AS Activo, imagen_url AS ImagenUrl FROM marcas WHERE activo = 1 ORDER BY id_marca;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_marca
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_marca AS IdMarca, nombre_marca AS NombreMarca, activo AS Activo, imagen_url AS ImagenUrl FROM marcas WHERE id_marca = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_marca
    @nombre VARCHAR(100),
    @imagen VARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO marcas (nombre_marca, imagen_url) VALUES (@nombre, @imagen);
    SELECT SCOPE_IDENTITY() AS id_marca_nuevo;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_marca
    @id     INT,
    @nombre VARCHAR(100),
    @activo BIT,
    @imagen VARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE marcas SET nombre_marca = @nombre, activo = @activo, imagen_url = @imagen WHERE id_marca = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_marca
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE marcas SET activo = 0 WHERE id_marca = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

-- ─────────────────────────────────────────
-- TIPOS DE CAMISETA
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_tipos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_tipo AS IdTipo, nombre_tipo AS NombreTipo FROM tipos_camiseta ORDER BY id_tipo;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_tipo
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_tipo AS IdTipo, nombre_tipo AS NombreTipo FROM tipos_camiseta WHERE id_tipo = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_tipo
    @nombre VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO tipos_camiseta (nombre_tipo) VALUES (@nombre);
    SELECT SCOPE_IDENTITY() AS id_tipo_nuevo;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_tipo
    @id     INT,
    @nombre VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tipos_camiseta SET nombre_tipo = @nombre WHERE id_tipo = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_tipo
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM tipos_camiseta WHERE id_tipo = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

-- ─────────────────────────────────────────
-- EQUIPOS
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_equipos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_equipo AS IdEquipo, nombre_equipo AS NombreEquipo, imagen_url AS ImagenUrl, activo AS Activo
    FROM   equipos
    ORDER  BY nombre_equipo;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_equipo
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM equipos WHERE id_equipo = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_equipo
    @nombre_equipo VARCHAR(150),
    @imagen_url    VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO equipos (nombre_equipo, imagen_url)
    VALUES (@nombre_equipo, @imagen_url);
    SELECT SCOPE_IDENTITY() AS id_equipo_nuevo;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_equipo
    @id            INT,
    @nombre_equipo VARCHAR(150),
    @imagen_url    VARCHAR(500),
    @activo        BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE equipos
    SET    nombre_equipo = @nombre_equipo, imagen_url = @imagen_url, activo = @activo
    WHERE  id_equipo = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_equipo
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE equipos SET activo = 0 WHERE id_equipo = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

-- ─────────────────────────────────────────
-- CAMISETAS
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_camisetas
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.id_camiseta AS IdCamiseta, e.nombre_equipo AS NombreEquipo, m.nombre_marca AS NombreMarca, t.nombre_tipo AS NombreTipo,
           c.nombre AS Nombre, c.talla AS Talla, c.precio AS Precio, c.stock AS Stock,
           COALESCE(c.imagen_url, e.imagen_url) AS ImagenUrl,
           c.activo AS Activo,
           c.id_equipo AS IdEquipo, c.id_marca AS IdMarca, c.id_tipo AS IdTipo
    FROM   camisetas c
    JOIN   equipos        e ON c.id_equipo = e.id_equipo
    JOIN   marcas         m ON c.id_marca  = m.id_marca
    JOIN   tipos_camiseta t ON c.id_tipo   = t.id_tipo
    ORDER  BY c.id_camiseta;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_camiseta
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.id_camiseta AS IdCamiseta, c.nombre AS Nombre, c.talla AS Talla, c.precio AS Precio, c.stock AS Stock,
           COALESCE(c.imagen_url, e.imagen_url) AS ImagenUrl,
           c.activo AS Activo,
           c.id_equipo AS IdEquipo, c.id_marca AS IdMarca, c.id_tipo AS IdTipo,
           e.nombre_equipo AS NombreEquipo, m.nombre_marca AS NombreMarca, t.nombre_tipo AS NombreTipo
    FROM   camisetas c
    JOIN   equipos        e ON c.id_equipo = e.id_equipo
    JOIN   marcas         m ON c.id_marca  = m.id_marca
    JOIN   tipos_camiseta t ON c.id_tipo   = t.id_tipo
    WHERE  c.id_camiseta = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_camiseta
    @id_equipo INT,
    @id_marca  INT,
    @id_tipo   INT,
    @nombre    VARCHAR(150),
    @talla     VARCHAR(5),
    @precio    DECIMAL(10,2),
    @stock     INT,
    @imagen    VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO camisetas (id_equipo, id_marca, id_tipo, nombre, talla, precio, stock, imagen_url)
    VALUES (@id_equipo, @id_marca, @id_tipo, @nombre, @talla, @precio, @stock, @imagen);
    SELECT SCOPE_IDENTITY() AS id_camiseta_nueva;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_camiseta
    @id        INT,
    @id_equipo INT,
    @id_marca  INT,
    @id_tipo   INT,
    @nombre    VARCHAR(150),
    @talla     VARCHAR(5),
    @precio    DECIMAL(10,2),
    @stock     INT,
    @imagen    VARCHAR(500),
    @activo    BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE camisetas
    SET    id_equipo = @id_equipo, id_marca = @id_marca, id_tipo = @id_tipo,
           nombre = @nombre, talla = @talla, precio = @precio,
           stock = @stock, imagen_url = @imagen, activo = @activo
    WHERE  id_camiseta = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_descontar_stock
    @id INT,
    @cantidad INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE camisetas SET stock = stock - @cantidad WHERE id_camiseta = @id AND stock >= @cantidad;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_camiseta
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE camisetas SET activo = 0 WHERE id_camiseta = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

-- ─────────────────────────────────────────
-- BOLETAS
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_boletas
    @id_usuario INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT b.id_boleta AS IdBoleta, u.nombre AS NombreUsuario, u.email AS EmailUsuario,
           b.fecha_venta AS FechaVenta, b.total AS Total
    FROM   boletas b
    JOIN   usuarios u ON b.id_usuario = u.id_usuario
    WHERE  @id_usuario IS NULL OR b.id_usuario = @id_usuario
    ORDER  BY b.fecha_venta DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_boleta
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT b.id_boleta AS IdBoleta, b.id_usuario AS IdUsuario, b.fecha_venta AS FechaVenta, b.total AS Total,
           u.nombre AS NombreUsuario, u.email AS EmailUsuario
    FROM   boletas b JOIN usuarios u ON b.id_usuario = u.id_usuario
    WHERE  b.id_boleta = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_boleta
    @id_usuario    INT,
    @total         DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO boletas (id_usuario, total)
    VALUES (@id_usuario, @total);
    SELECT SCOPE_IDENTITY() AS id_boleta_nueva;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_boleta
    @id            INT,
    @total         DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE boletas
    SET    total = @total
    WHERE  id_boleta = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_boleta
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM boletas WHERE id_boleta = @id;
    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

-- ─────────────────────────────────────────
-- DETALLE_VENTAS
-- ─────────────────────────────────────────
CREATE OR ALTER PROCEDURE sp_listar_detalles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dv.id_detalle AS IdDetalle, dv.id_boleta AS IdBoleta, c.nombre AS NombreCamiseta,
           m.nombre_marca AS NombreMarca, t.nombre_tipo AS NombreTipo,
           dv.cantidad AS Cantidad, dv.precio_unit AS PrecioUnit, dv.subtotal AS Subtotal
    FROM   detalle_ventas dv
    JOIN   camisetas      c ON dv.id_camiseta = c.id_camiseta
    JOIN   marcas         m ON c.id_marca     = m.id_marca
    JOIN   tipos_camiseta t ON c.id_tipo      = t.id_tipo
    ORDER  BY dv.id_boleta, dv.id_detalle;
END;
GO

CREATE OR ALTER PROCEDURE sp_listar_detalles_por_boleta
    @id_boleta INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dv.id_detalle AS IdDetalle, c.nombre AS NombreCamiseta, m.nombre_marca AS NombreMarca,
           t.nombre_tipo AS NombreTipo, dv.cantidad AS Cantidad, dv.precio_unit AS PrecioUnit, dv.subtotal AS Subtotal
    FROM   detalle_ventas dv
    JOIN   camisetas      c ON dv.id_camiseta = c.id_camiseta
    JOIN   marcas         m ON c.id_marca     = m.id_marca
    JOIN   tipos_camiseta t ON c.id_tipo      = t.id_tipo
    WHERE  dv.id_boleta = @id_boleta;
END;
GO

CREATE OR ALTER PROCEDURE sp_obtener_detalle
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dv.id_detalle AS IdDetalle, dv.id_boleta AS IdBoleta, dv.id_camiseta AS IdCamiseta, dv.cantidad AS Cantidad, dv.precio_unit AS PrecioUnit, dv.subtotal AS Subtotal,
           c.nombre AS NombreCamiseta
    FROM   detalle_ventas dv
    JOIN   camisetas c ON dv.id_camiseta = c.id_camiseta
    WHERE  dv.id_detalle = @id;
END;
GO

CREATE OR ALTER PROCEDURE sp_insertar_detalle
    @id_boleta   INT,
    @id_camiseta INT,
    @cantidad    INT,
    @precio_unit DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO detalle_ventas (id_boleta, id_camiseta, cantidad, precio_unit)
    VALUES (@id_boleta, @id_camiseta, @cantidad, @precio_unit);

    UPDATE boletas
    SET    total = (SELECT SUM(subtotal) FROM detalle_ventas WHERE id_boleta = @id_boleta)
    WHERE  id_boleta = @id_boleta;

    SELECT SCOPE_IDENTITY() AS id_detalle_nuevo;
END;
GO

CREATE OR ALTER PROCEDURE sp_actualizar_detalle
    @id          INT,
    @cantidad    INT,
    @precio_unit DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @v_boleta INT;
    SELECT @v_boleta = id_boleta FROM detalle_ventas WHERE id_detalle = @id;

    UPDATE detalle_ventas
    SET    cantidad = @cantidad, precio_unit = @precio_unit
    WHERE  id_detalle = @id;

    UPDATE boletas
    SET    total = (SELECT SUM(subtotal) FROM detalle_ventas WHERE id_boleta = @v_boleta)
    WHERE  id_boleta = @v_boleta;

    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO

CREATE OR ALTER PROCEDURE sp_eliminar_detalle
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @v_boleta INT;
    SELECT @v_boleta = id_boleta FROM detalle_ventas WHERE id_detalle = @id;

    DELETE FROM detalle_ventas WHERE id_detalle = @id;

    UPDATE boletas
    SET    total = ISNULL((SELECT SUM(subtotal) FROM detalle_ventas WHERE id_boleta = @v_boleta), 0)
    WHERE  id_boleta = @v_boleta;

    SELECT @@ROWCOUNT AS filas_afectadas;
END;
GO
