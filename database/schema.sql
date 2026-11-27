-- Esquema de prueba. La app también lo crea al arrancar, en la base de la cadena de conexión.
-- Para correrlo a mano contra la base ya creada:
--   mysql -u root -p pruebamvc < database/schema.sql

CREATE DATABASE IF NOT EXISTS pruebamvc
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE pruebamvc;

CREATE TABLE IF NOT EXISTS productos (
  id INT NOT NULL AUTO_INCREMENT,
  nombre VARCHAR(120) NOT NULL,
  descripcion VARCHAR(500) NULL,
  precio DECIMAL(12,2) NOT NULL,
  stock INT NOT NULL DEFAULT 0,
  activo TINYINT(1) NOT NULL DEFAULT 1,
  fecha_creacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  fecha_modificacion DATETIME NULL,
  fecha_eliminacion DATETIME NULL,
  PRIMARY KEY (id),
  KEY idx_productos_activo (activo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

DROP PROCEDURE IF EXISTS sp_producto_listar;
DROP PROCEDURE IF EXISTS sp_producto_listar_eliminados;
DROP PROCEDURE IF EXISTS sp_producto_obtener;
DROP PROCEDURE IF EXISTS sp_producto_crear;
DROP PROCEDURE IF EXISTS sp_producto_editar;
DROP PROCEDURE IF EXISTS sp_producto_eliminar;

DELIMITER $$

CREATE PROCEDURE sp_producto_listar()
BEGIN
  SELECT
    id AS Id,
    nombre AS Nombre,
    descripcion AS Descripcion,
    precio AS Precio,
    stock AS Stock,
    activo AS Activo,
    fecha_creacion AS FechaCreacion,
    fecha_modificacion AS FechaModificacion,
    fecha_eliminacion AS FechaEliminacion
  FROM productos
  WHERE activo = 1
  ORDER BY id DESC;
END$$

CREATE PROCEDURE sp_producto_listar_eliminados()
BEGIN
  SELECT
    id AS Id,
    nombre AS Nombre,
    descripcion AS Descripcion,
    precio AS Precio,
    stock AS Stock,
    activo AS Activo,
    fecha_creacion AS FechaCreacion,
    fecha_modificacion AS FechaModificacion,
    fecha_eliminacion AS FechaEliminacion
  FROM productos
  WHERE activo = 0
  ORDER BY fecha_eliminacion DESC, id DESC;
END$$

CREATE PROCEDURE sp_producto_obtener(IN p_id INT)
BEGIN
  SELECT
    id AS Id,
    nombre AS Nombre,
    descripcion AS Descripcion,
    precio AS Precio,
    stock AS Stock,
    activo AS Activo,
    fecha_creacion AS FechaCreacion,
    fecha_modificacion AS FechaModificacion,
    fecha_eliminacion AS FechaEliminacion
  FROM productos
  WHERE id = p_id;
END$$

CREATE PROCEDURE sp_producto_crear(
  IN p_nombre VARCHAR(120),
  IN p_descripcion VARCHAR(500),
  IN p_precio DECIMAL(12,2),
  IN p_stock INT
)
BEGIN
  INSERT INTO productos (nombre, descripcion, precio, stock, activo, fecha_creacion)
  VALUES (p_nombre, p_descripcion, p_precio, p_stock, 1, NOW());

  SELECT
    id AS Id,
    nombre AS Nombre,
    descripcion AS Descripcion,
    precio AS Precio,
    stock AS Stock,
    activo AS Activo,
    fecha_creacion AS FechaCreacion,
    fecha_modificacion AS FechaModificacion,
    fecha_eliminacion AS FechaEliminacion
  FROM productos
  WHERE id = LAST_INSERT_ID();
END$$

CREATE PROCEDURE sp_producto_editar(
  IN p_id INT,
  IN p_nombre VARCHAR(120),
  IN p_descripcion VARCHAR(500),
  IN p_precio DECIMAL(12,2),
  IN p_stock INT
)
BEGIN
  UPDATE productos
  SET
    nombre = p_nombre,
    descripcion = p_descripcion,
    precio = p_precio,
    stock = p_stock,
    fecha_modificacion = NOW()
  WHERE id = p_id AND activo = 1;

  SELECT
    id AS Id,
    nombre AS Nombre,
    descripcion AS Descripcion,
    precio AS Precio,
    stock AS Stock,
    activo AS Activo,
    fecha_creacion AS FechaCreacion,
    fecha_modificacion AS FechaModificacion,
    fecha_eliminacion AS FechaEliminacion
  FROM productos
  WHERE id = p_id AND activo = 1;
END$$

CREATE PROCEDURE sp_producto_eliminar(IN p_id INT)
BEGIN
  UPDATE productos
  SET
    activo = 0,
    fecha_eliminacion = NOW(),
    fecha_modificacion = NOW()
  WHERE id = p_id AND activo = 1;

  SELECT ROW_COUNT() AS Filas;
END$$

DELIMITER ;

INSERT INTO productos (nombre, descripcion, precio, stock, activo)
SELECT semilla.nombre, semilla.descripcion, semilla.precio, semilla.stock, semilla.activo
FROM (
  SELECT 'Cuaderno A4' AS nombre, 'Tapa dura, 80 hojas' AS descripcion, CAST(1890.50 AS DECIMAL(12,2)) AS precio, 25 AS stock, 1 AS activo
  UNION ALL
  SELECT 'Lapicera azul', 'Trazo fino', CAST(450.00 AS DECIMAL(12,2)), 120, 1
  UNION ALL
  SELECT 'Resaltador amarillo', 'Punta biselada', CAST(890.00 AS DECIMAL(12,2)), 60, 1
) AS semilla
WHERE NOT EXISTS (SELECT 1 FROM productos);
