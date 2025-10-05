CREATE DATABASE PortalEstudiantil;

GO

USE PortalEstudiantil

GO

CREATE TABLE RolUsuarios (
    idRol INT IDENTITY(1,1) PRIMARY KEY,
    nombreRol VARCHAR(15) NOT NULL UNIQUE
);

CREATE TABLE Usuarios (
    idUsuario INT IDENTITY(1,1) PRIMARY KEY,
    idRolUsuario INT NOT NULL,
    contrasena NVARCHAR(20) NOT NULL,
    FOREIGN KEY (idRolUsuario) REFERENCES RolUsuarios(idRol)
);

CREATE TABLE Especialidad (
    idEspecialidad INT IDENTITY(1,1) PRIMARY KEY,
    nombreEspecialidad VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Seccion (
    idSeccion INT IDENTITY(1,1) PRIMARY KEY,
    nombreSeccion VARCHAR(10) NOT NULL UNIQUE
);

CREATE TABLE Grado (
    idGrado INT IDENTITY(1,1) PRIMARY KEY,
    grado NVARCHAR(20) NOT NULL UNIQUE,
    idSeccion INT,
    FOREIGN KEY (idSeccion) REFERENCES Seccion(idSeccion)
);


CREATE TABLE Materias (
    idMateria INT IDENTITY(1,1) PRIMARY KEY,
    nombreMateria VARCHAR(50) NOT NULL UNIQUE
);


CREATE TABLE Notas (
    idNota INT IDENTITY(1,1) PRIMARY KEY,
    nota INT NOT NULL,
    tema NVARCHAR(50),
    descripcion NVARCHAR(150)
);


CREATE TABLE Maestros (
    idMaestro INT IDENTITY(1000001,1) PRIMARY KEY,
    nombre VARCHAR(60) NOT NULL,
    idUsuario INT NOT NULL,
    idMateria INT NOT NULL,
    idSeccion INT NOT NULL,
    idGrado INT NOT NULL,
    FOREIGN KEY (idUsuario) REFERENCES Usuarios(idUsuario),
    FOREIGN KEY (idMateria) REFERENCES Materias(idMateria),
    FOREIGN KEY (idSeccion) REFERENCES Seccion(idSeccion),
    FOREIGN KEY (idGrado) REFERENCES Grado(idGrado)
);

CREATE TABLE Estudiantes (
    idEstudiante INT IDENTITY(20250000,1) PRIMARY KEY,
    nombreEstudiante VARCHAR(60) NOT NULL,
    idUsuario INT NOT NULL,
    idEspecialidad INT NOT NULL,
    idSeccion INT NOT NULL,
    idGrado INT NOT NULL,
    FOREIGN KEY (idUsuario) REFERENCES Usuarios(idUsuario),
    FOREIGN KEY (idEspecialidad) REFERENCES Especialidad(idEspecialidad),
    FOREIGN KEY (idSeccion) REFERENCES Seccion(idSeccion),
    FOREIGN KEY (idGrado) REFERENCES Grado(idGrado)
);


CREATE TABLE EstudianteMateriaNota (
    id INT IDENTITY(1,1) PRIMARY KEY,
    idEstudiante INT NOT NULL,
    idMateria INT NOT NULL,
    idNota INT NOT NULL,
    FOREIGN KEY (idEstudiante) REFERENCES Estudiantes(idEstudiante),
    FOREIGN KEY (idMateria) REFERENCES Materias(idMateria),
    FOREIGN KEY (idNota) REFERENCES Notas(idNota)
);


INSERT INTO RolUsuarios (nombreRol) VALUES
('Administrador'),
('Estudiante'),
('Maestro');


INSERT INTO Especialidad (nombreEspecialidad) VALUES
('Dessarrollo de Software'),
('Contaduría'),
('Electrónica'),
('Electromecanica'),
('Diseño Grafico');


INSERT INTO Seccion (nombreSeccion) VALUES
('A'),
('B'),
('C');



INSERT INTO Grado (grado, idSeccion) VALUES
('1° Año', 1),
('2° Año', 2),
('3° Año', 3);


INSERT INTO Materias (nombreMateria) VALUES
('Matemáticas'),
('Lenguaje'),
('Ciencias'),
('Sociales'),
('Inglés'),
('Area Tecnica');

INSERT INTO Notas (nota, tema, descripcion) VALUES
(8, 'Álgebra', 'Operaciones básicas'),
(9, 'Gramática', 'Sujeto y predicado'),
(7, 'Biología', 'Células'),
(10, 'Historia Moderna', 'Guerras mundiales'),
(8, 'Vocabulario', 'Palabras nuevas'),
(9, 'HTML', 'Introduccion a Paginas Web');


INSERT INTO Usuarios (idRolUsuario, contrasena) VALUES
(1, 'admin123');

-- Estudiantes
INSERT INTO Usuarios (idRolUsuario, contrasena) VALUES
(2, 'estu1'); -- ID 2

INSERT INTO Usuarios (idRolUsuario, contrasena) VALUES
(2, 'estu2'); -- ID 3

INSERT INTO Usuarios (idRolUsuario, contrasena) VALUES
(3, 'maestro1'); 

INSERT INTO Usuarios (idRolUsuario, contrasena) VALUES
(3, 'maestro2'); 

INSERT INTO Maestros (nombre, idUsuario, idMateria, idSeccion, idGrado) VALUES
('Carlos Mendoza', 4, 1, 1, 1), -- Matemáticas, Sección A, 1° Año
('Laura Gómez', 5, 2, 2, 2);    -- Lenguaje, Sección B, 2° Año

INSERT INTO Estudiantes (nombreEstudiante, idUsuario, idEspecialidad, idSeccion, idGrado) VALUES
('Ana Hernández', 2, 1, 1, 1), -- Informática, Sección A, 1° Año
('José Martínez', 3, 2, 2, 2); -- Contaduría, Sección B, 2° Año

--Estudiantes con notas
INSERT INTO EstudianteMateriaNota (idEstudiante, idMateria, idNota) VALUES
(20250000, 1, 1),
(20250000, 2, 2),
(20250000, 3, 3),
(20250000, 4, 4),
(20250000, 5, 5),
(20250000, 6, 1);
--
INSERT INTO EstudianteMateriaNota (idEstudiante, idMateria, idNota) VALUES
(20250001, 2, 2);


SELECT * FROM RolUsuarios;
SELECT * FROM Usuarios;
SELECT * FROM Especialidad;
SELECT * FROM Seccion;
SELECT * FROM Grado;
SELECT * FROM Materias;
SELECT * FROM Notas;
SELECT * FROM Maestros;
SELECT * FROM Estudiantes;
SELECT * FROM EstudianteMateriaNota;



ALTER TABLE Usuarios
ADD email NVARCHAR(100) NULL;

UPDATE Usuarios SET email = 'admin@portal.com' WHERE idUsuario = 1;
UPDATE Usuarios SET email = 'ana@correo.com'   WHERE idUsuario = 2;
UPDATE Usuarios SET email = 'jose@correo.com'  WHERE idUsuario = 3;
UPDATE Usuarios SET email = 'carlos@profe.com' WHERE idUsuario = 4;
UPDATE Usuarios SET email = 'laura@profe.com'  WHERE idUsuario = 5;

ALTER TABLE Usuarios
ALTER COLUMN email NVARCHAR(100) NOT NULL;

ALTER TABLE Usuarios
ADD CONSTRAINT UQ_Usuarios_Email UNIQUE (email);














 
