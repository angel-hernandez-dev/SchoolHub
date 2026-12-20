CREATE DATABASE sistema_escolar_pro;
GO
USE sistema_escolar_pro;
GO

-- ===============================
-- PERSONAS
-- ===============================
CREATE TABLE personas (
    id_persona INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    fecha_nacimiento DATE,
    sexo CHAR(1) CHECK (sexo IN ('M','F')),
    direccion VARCHAR(255),
    telefono VARCHAR(20),
    correo VARCHAR(100) UNIQUE
);

-- ===============================
-- ROLES Y USUARIOS
-- ===============================
CREATE TABLE roles (
    id_rol INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    id_persona INT NOT NULL,
    usuario VARCHAR(50) UNIQUE NOT NULL,
    contraseña VARCHAR(255) NOT NULL,
    id_rol INT NOT NULL,
    estado BIT DEFAULT 1,
    FOREIGN KEY (id_persona) REFERENCES personas(id_persona),
    FOREIGN KEY (id_rol) REFERENCES roles(id_rol)
);

-- ===============================
-- PERMISOS
-- ===============================
CREATE TABLE permisos (
    id_permiso INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE roles_permisos (
    id_rol INT,
    id_permiso INT,
    PRIMARY KEY (id_rol, id_permiso),
    FOREIGN KEY (id_rol) REFERENCES roles(id_rol) ON DELETE CASCADE,
    FOREIGN KEY (id_permiso) REFERENCES permisos(id_permiso) ON DELETE CASCADE
);

-- ===============================
-- PROFESORES Y ESTUDIANTES
-- ===============================
CREATE TABLE profesores (
    id_profesor INT IDENTITY(1,1) PRIMARY KEY,
    id_persona INT NOT NULL,
    especialidad VARCHAR(100),
    estado BIT DEFAULT 1,
    FOREIGN KEY (id_persona) REFERENCES personas(id_persona)
);

CREATE TABLE estudiantes (
    id_estudiante INT IDENTITY(1,1) PRIMARY KEY,
    id_persona INT NOT NULL,
    matricula VARCHAR(20) UNIQUE NOT NULL,
    estado BIT DEFAULT 1,
    FOREIGN KEY (id_persona) REFERENCES personas(id_persona)
);

-- ===============================
-- ESTRUCTURA ACADÉMICA
-- ===============================
CREATE TABLE grados (
    id_grado INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL
);

CREATE TABLE años_escolares (
    id_año INT IDENTITY(1,1) PRIMARY KEY,
    año VARCHAR(9) UNIQUE,
    activo BIT DEFAULT 0
);

-- ===============================
-- MATERIAS
-- ===============================
CREATE TABLE materias (
    id_materia INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL
);

-- ===============================
-- INSCRIPCIONES
-- ===============================
CREATE TABLE inscripciones (
    id_inscripcion INT IDENTITY(1,1) PRIMARY KEY,
    id_estudiante INT NOT NULL,
    id_grado INT NOT NULL,
    id_año INT NOT NULL,
    fecha DATE,
    UNIQUE (id_estudiante, id_año),
    FOREIGN KEY (id_estudiante) REFERENCES estudiantes(id_estudiante),
    FOREIGN KEY (id_grado) REFERENCES grados(id_grado),
    FOREIGN KEY (id_año) REFERENCES años_escolares(id_año)
);

-- ===============================
-- ASIGNACIONES DOCENTES
-- ===============================
CREATE TABLE asignaciones_docentes (
    id_asignacion INT IDENTITY(1,1) PRIMARY KEY,
    id_profesor INT NOT NULL,
    id_materia INT NOT NULL,
    id_grado INT NOT NULL,
    id_año INT NOT NULL,
    UNIQUE (id_profesor, id_materia, id_grado, id_año),
    FOREIGN KEY (id_profesor) REFERENCES profesores(id_profesor),
    FOREIGN KEY (id_materia) REFERENCES materias(id_materia),
    FOREIGN KEY (id_grado) REFERENCES grados(id_grado),
    FOREIGN KEY (id_año) REFERENCES años_escolares(id_año)
);

-- ===============================
-- CALIFICACIONES
-- ===============================
CREATE TABLE calificaciones (
    id_calificacion INT IDENTITY(1,1) PRIMARY KEY,
    id_inscripcion INT NOT NULL,
    id_asignacion INT NOT NULL,
    periodo VARCHAR(20),
    nota DECIMAL(5,2) CHECK (nota BETWEEN 0 AND 100),
    FOREIGN KEY (id_inscripcion) REFERENCES inscripciones(id_inscripcion),
    FOREIGN KEY (id_asignacion) REFERENCES asignaciones_docentes(id_asignacion)
);

-- ===============================
-- ASISTENCIAS
-- ===============================
CREATE TABLE asistencias (
    id_asistencia INT IDENTITY(1,1) PRIMARY KEY,
    id_inscripcion INT NOT NULL,
    id_asignacion INT NOT NULL,
    fecha DATE,
    estado VARCHAR(10) CHECK (estado IN ('Presente','Ausente','Tarde')),
    FOREIGN KEY (id_inscripcion) REFERENCES inscripciones(id_inscripcion),
    FOREIGN KEY (id_asignacion) REFERENCES asignaciones_docentes(id_asignacion)
);

-- ===============================
-- DATOS INICIALES
-- ===============================

INSERT INTO roles(nombre) VALUES
('Admin'),
('Profesor'),
('Estudiante'),
('Coordinador'),
('Secretaria');

INSERT INTO permisos(nombre) VALUES
('Ver Dashboard'),
('Gestionar Estudiantes'),
('Gestionar Profesores'),
('Gestionar Materias'),
('Gestionar Usuarios');

INSERT INTO roles_permisos VALUES
(1,1),(1,2),(1,3),(1,4),(1,5),
(2,1),(2,2),(2,3);

INSERT INTO grados(nombre) VALUES
('4to Informática'),('5to Informática'),('6to Informática'),
('4to Mercadeo'),('5to Mercadeo'),('6to Mercadeo'),
('4to Contabilidad'),('5to Contabilidad'),('6to Contabilidad'),
('4to Turismo'),('5to Turismo'),('6to Turismo'),
('4to Refrigeración'),('5to Refrigeración'),('6to Refrigeración'),
('4to Enfermería'),('5to Enfermería'),('6to Enfermería');

INSERT INTO años_escolares(año,activo) VALUES
('2025-2026',1);

INSERT INTO materias(nombre) VALUES
('Matemáticas'),
('Física'),
('Química'),
('Historia'),
('Biología');


