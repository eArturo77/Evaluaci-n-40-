-- Crear la base de datos
CREATE DATABASE PortalEstudiantil;
GO

USE PortalEstudiantil
GO

-- Tabla de roles de usuario
CREATE TABLE RolUsuarios (
    idRol INT IDENTITY(1,1) PRIMARY KEY,
    nombreRol VARCHAR(15) NOT NULL UNIQUE
);
GO
 
-- Tabla de usuarios
CREATE TABLE Usuarios (
    idUsuario INT IDENTITY(1,1) PRIMARY KEY,
    id_estudiante INT NULL,
    id_maestro INT NULL,
    id_RolUsuario INT NOT NULL,
    contrasena NVARCHAR(20) NOT NULL,
    FOREIGN KEY (id_RolUsuario) REFERENCES RolUsuarios(idRol)
);
GO
 

 
-- Tabla de especialidades (carreras)
CREATE TABLE Especialidad (
    idEspecialidad INT IDENTITY(1,1) PRIMARY KEY,
    nombreEspecialidad VARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE Notas (
    idNota INT IDENTITY(1,1) PRIMARY KEY,
    idMateria INT NOT NULL,
    Tema VARCHAR(50) NOT NULL,
    Descripcion VARCHAR(150) NOT NULL,
    nota INT NOT NULL,

);
GO
 
CREATE TABLE Materias (
    idMateria INT IDENTITY(1,1) PRIMARY KEY,
	notas int,
    nombreMateria VARCHAR(50) NOT NULL UNIQUE
	FOREIGN KEY (notas) REFERENCES Notas(idNota) ON DELETE CASCADE
);
GO
 

CREATE TABLE Seccion (
    idSeccion INT IDENTITY(1,1) PRIMARY KEY,
    nombreSeccion VARCHAR(10) NOT NULL UNIQUE,
);
GO

CREATE TABLE Grado (
    idGrado INT IDENTITY(1,1) PRIMARY KEY,
    grado NVARCHAR(20) NOT NULL UNIQUE,
    id_seccion INT,
    FOREIGN KEY (id_seccion) REFERENCES Seccion(idSeccion)
);
GO
 
CREATE TABLE Maestros (
    Dui INT IDENTITY(1000001,1) PRIMARY KEY,
    nombre VARCHAR(60) NOT NULL UNIQUE,
    idMateria INT NOT NULL,
	Usuarios int,
	Seccion int,
	Grado int,
    FOREIGN KEY (idMateria) REFERENCES Materias(idMateria) ON DELETE CASCADE,
	FOREIGN KEY (Usuarios) REFERENCES Usuarios(idUsuario),
	FOREIGN KEY (Seccion) REFERENCES Seccion(idSeccion),
	FOREIGN KEY (Grado) REFERENCES Grado(idGrado)

);
GO
 
 
CREATE TABLE Estudiantes (
    carnet INT IDENTITY(20250000,1) PRIMARY KEY,
    nombreCEstudiante VARCHAR(60) NOT NULL UNIQUE,
    id_especialidad INT NOT NULL,
    id_seccion INT NOT NULL,
	usuario int,
	Materias int,
    FOREIGN KEY (id_especialidad) REFERENCES Especialidad(idEspecialidad) ON DELETE CASCADE,
    FOREIGN KEY (id_seccion) REFERENCES Seccion(idSeccion) ON DELETE NO ACTION,
	FOREIGN KEY (usuario) REFERENCES Usuarios(idUsuario) ON DELETE CASCADE,
	FOREIGN KEY (Materias) REFERENCES Materias(idMateria)
);
GO

INSERT INTO RolUsuarios (nombreRol) VALUES
('Administrador'),
('Estudiante'),
('Maestro');


INSERT INTO Especialidad (nombreEspecialidad) VALUES
('Informatica'),
('Contaduría'),
('Electrónica'),
('Salud'),
('Idiomas');

INSERT INTO Seccion (nombreSeccion) VALUES
('A'),
('B'),
('C'),
('D'),
('E');

INSERT INTO Grado (grado, id_seccion) VALUES
('1° Año', 1),
('2° Año', 2),
('3° Año', 3),
('4° Año', 4),
('5° Año', 5);

INSERT INTO Materias (nombreMateria) VALUES
('Matemáticas'),
('Lenguaje'),
('Ciencias'),
('Historia'),
('Inglés');

INSERT INTO Usuarios (id_estudiante, id_maestro, id_RolUsuario, contrasena) VALUES
(NULL, NULL, 1, 'admin123'),      -- Administrador
(NULL, NULL, 2, 'estudiante1'),   -- Estudiante
(NULL, NULL, 3, 'maestro1'),      -- Maestro
(NULL, NULL, 2, 'estudiante2'),   -- Otro estudiante
(NULL, NULL, 3, 'maestro2');      -- Otro maestro

INSERT INTO Notas (idMateria, Tema, Descripcion, nota) VALUES
(1, 'Álgebra', 'Operaciones básicas', 8),
(2, 'Gramática', 'Sujeto y predicado', 9),
(3, 'Biología', 'Células', 7),
(4, 'Historia Moderna', 'Guerras mundiales', 10),
(5, 'Vocabulario', 'Palabras nuevas', 8);

INSERT INTO Maestros (nombre, idMateria, Usuarios, Seccion, Grado) VALUES
('Carlos Mendoza', 1, 3, 1, 1),
('Laura Gómez', 2, 5, 2, 2),
('Pedro Ruiz', 3, 3, 3, 3),
('Sandra López', 4, 5, 4, 4),
('Luis Torres', 5, 3, 5, 5);

INSERT INTO Estudiantes (nombreCEstudiante, id_especialidad, id_seccion, usuario, Materias) VALUES
('Ana Hernández', 1, 1, 2, 1),
('José Martínez', 2, 2, 4, 2),
('María García', 3, 3, 2, 3),
('Carlos Ramírez', 4, 4, 4, 4),
('Lucía Pérez', 5, 5, 2, 5);

ALTER TABLE Estudiantes ADD Grado varchar(30)




 
