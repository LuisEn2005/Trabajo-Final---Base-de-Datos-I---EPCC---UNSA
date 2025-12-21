DROP DATABASE IF EXISTS tienda_zapatos;
CREATE DATABASE tienda_zapatos;
USE tienda_zapatos;

DROP TABLE IF EXISTS `Usuario`;
CREATE TABLE `Usuario` (
    `idUsuario` INT AUTO_INCREMENT,
    `nombresUsuario` VARCHAR(45),
    `apellidosUsuario` VARCHAR(45),
    `tipoDoc` VARCHAR(3),
    `numDoc` VARCHAR(15),
    `userName` VARCHAR(20),
    `password` VARCHAR(45),
    `status` VARCHAR(3),
    `genero` VARCHAR(1),
    `fechaultimoLogin` DATE,
    `fechaCreacion` DATE,
    `perfil` VARCHAR(20),
    `foto` VARCHAR(45),
    PRIMARY KEY (`idUsuario`)
) ENGINE=InnoDB;

DROP TABLE IF EXISTS `Cliente`;
CREATE TABLE `Cliente` (
    `idCliente` INT AUTO_INCREMENT,
    `nombresCliente` VARCHAR(45) NOT NULL,
    `apellidosCliente` VARCHAR(45) NOT NULL,
    `tipoDoc` VARCHAR(3),
    `numDoc` VARCHAR(20),
    `genero` VARCHAR(1),
    `fechaNacimiento` DATE,
    `telefono` VARCHAR(45),
    `correo` VARCHAR(45),
    `direccion` VARCHAR(200),
    `compras` INT,
    `ultimaCompra` DATE,
    PRIMARY KEY (`idCliente`)
) ENGINE=InnoDB;

DROP TABLE IF EXISTS `Categoria`;
CREATE TABLE `Categoria` (
    `idCategoria` INT AUTO_INCREMENT,
    `nombreCategoria` VARCHAR(45),
    `descripcion` VARCHAR(45),
    `fechaRegistro` TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    `fechaLog` TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (`idCategoria`)
) ENGINE=InnoDB;

DROP TABLE IF EXISTS `Producto`;
CREATE TABLE `Producto` (
    `idProducto` INT AUTO_INCREMENT,
    `codigo` VARCHAR(45),
    `talla` VARCHAR(2),
    `color` VARCHAR(45),
    `material` VARCHAR(45),
    `taco` VARCHAR(2),
    `stock` INT DEFAULT 0,
    `ventas` INT DEFAULT 0,
    `imagen` VARCHAR(45),
    `descripcion` VARCHAR(45),
    `fechaLog` TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    `idUsuario` INT NOT NULL,
    `precioCompra` FLOAT,
    `precioVenta` FLOAT,
    `ubicacion` VARCHAR(45),
    `fechaRegistro` TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    `idCategoria` INT NOT NULL,
    PRIMARY KEY (`idProducto`)
) ENGINE=InnoDB;

DROP TABLE IF EXISTS `Venta`;
CREATE TABLE `Venta` (
    `idVenta` INT AUTO_INCREMENT,
    `codigo` INT,
    `fecha` TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    `idCliente` INT NOT NULL,
    `idUsuario` INT NOT NULL,
    `impuesto` FLOAT,
    `metodoPago` VARCHAR(45),
    `descuento` FLOAT,
    `subTotal` FLOAT,
    `adicional` FLOAT,
    `total` FLOAT,
    `productos` VARCHAR(5000),
    PRIMARY KEY (`idVenta`)
) ENGINE=InnoDB;

DROP TABLE IF EXISTS `Insumo`;
CREATE TABLE `Insumo` (
    `idInsumo` INT AUTO_INCREMENT,
    `nombreInsumo` VARCHAR(45),
    `precio` INT,
    `cantidad` INT,
    `descripcion` VARCHAR(45),
    `idUsuario` INT NOT NULL,
    `fechaLog` TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    `fechaRegistro` TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (`idInsumo`)
) ENGINE=InnoDB;

ALTER TABLE `Producto`
ADD FOREIGN KEY (`idUsuario`) REFERENCES `Usuario` (`idUsuario`);

ALTER TABLE `Producto`
ADD FOREIGN KEY (`idCategoria`) REFERENCES `Categoria` (`idCategoria`);

ALTER TABLE `Venta`
ADD FOREIGN KEY (`idCliente`) REFERENCES `Cliente` (`idCliente`);

ALTER TABLE `Venta`
ADD FOREIGN KEY (`idUsuario`) REFERENCES `Usuario` (`idUsuario`);

ALTER TABLE `Insumo`
ADD FOREIGN KEY (`idUsuario`) REFERENCES `Usuario` (`idUsuario`);

SELECT * FROM Categoria;