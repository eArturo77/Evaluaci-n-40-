
CREATE DATABASE PortalEstudiantil;
GO

USE PortalEstudiantil;
GO

-- Tablas básicas
CREATE TABLE RolUsuarios (
    idRol INT IDENTITY(1,1) PRIMARY KEY,
    nombreRol VARCHAR(15) NOT NULL UNIQUE
);

CREATE TABLE Usuarios (
    idUsuario INT IDENTITY(1,1) PRIMARY KEY,
    idRolUsuario INT NOT NULL,
    contrasena NVARCHAR(20) NOT NULL,
    email NVARCHAR(100) NOT NULL UNIQUE,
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

-- Tabla de materias genéricas
CREATE TABLE Materias (
    idMateria INT IDENTITY(1,1) PRIMARY KEY,
    nombreMateria VARCHAR(50) NOT NULL UNIQUE
);

-- Nueva tabla que asocia Maestros con Materias y define sus temas
CREATE TABLE MaestroMateria (
    idMaestroMateria INT IDENTITY(1,1) PRIMARY KEY,
    idUsuario INT NOT NULL, -- el profesor
    idMateria INT NOT NULL,
    Tema VARCHAR(50),
    tipo NVARCHAR(25) CHECK (tipo IN ('Examen', 'Tarea Cotidiana', 'Laboratorio')) NOT NULL,
    descripcion VARCHAR(150),
    FOREIGN KEY (idUsuario) REFERENCES Usuarios(idUsuario),
    FOREIGN KEY (idMateria) REFERENCES Materias(idMateria)
);

-- Tabla de notas
CREATE TABLE Notas (
    idNota INT IDENTITY(1,1) PRIMARY KEY,
    nota INT NOT NULL,
    tema NVARCHAR(50),
    descripcion NVARCHAR(150)
);

-- Tabla de maestros (sin materia ahora)
CREATE TABLE Maestros (
    idMaestro INT IDENTITY(1000001,1) PRIMARY KEY,
    nombre VARCHAR(60) NOT NULL,
    idUsuario INT NOT NULL,
    idSeccion INT NOT NULL,
    idGrado INT NOT NULL,
    FOREIGN KEY (idUsuario) REFERENCES Usuarios(idUsuario),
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

-- Insertar roles
INSERT INTO RolUsuarios (nombreRol) VALUES
('Administrador'),
('Estudiante'),
('Maestro');

-- Insertar especialidades
INSERT INTO Especialidad (nombreEspecialidad) VALUES
('Desarrollo de Software'),
('Contaduría'),
('Electrónica'),
('Electromecánica'),
('Diseño Gráfico');

-- Insertar secciones
INSERT INTO Seccion (nombreSeccion) VALUES ('A'), ('B'), ('C');

-- Insertar grados
INSERT INTO Grado (grado, idSeccion) VALUES
('1° Año', 1),
('2° Año', 2),
('3° Año', 3);

-- Insertar materias base
INSERT INTO Materias (nombreMateria) VALUES
('Matemáticas'),
('Lenguaje'),
('Ciencias'),
('Sociales'),
('Inglés'),
('Área Técnica');

-- Insertar usuarios
INSERT INTO Usuarios (idRolUsuario, contrasena, email) VALUES
(1, 'admin123', 'admin@portal.com'),      -- Admin
(2, 'estu1', 'ana@correo.com'),           -- Estudiante 1
(2, 'estu2', 'jose@correo.com'),   
(2, 'estu3', 'maria@correo.com'),      -- Estudiante 3
(2, 'estu4', 'pedro@correo.com'),      -- Estudiante 4
(2, 'estu5', 'lucia@correo.com');      -- Estudiante 5-- Estudiante 2
-- Profesores
(3, 'maestro1', 'carlos@profe.com'),      --Matematica
(3, 'maestro2', 'laura@profe.com'),       -- Lenguaje
(3, 'maestro3', 'maria@profe.com'),   -- Ciencias
(3, 'maestro4', 'jose@profe.com'),    -- Sociales
(3, 'maestro5', 'rosa@profe.com'),    -- Inglés
(3, 'maestro6', 'juan@profe.com');    -- Área Técnica

-- Insertar estudiantes
INSERT INTO Estudiantes (nombreEstudiante, idUsuario, idEspecialidad, idSeccion, idGrado) VALUES
('Ana Hernández', 2, 1, 1, 1),
('José Martínez', 3, 2, 2, 2),
('María Pérez', 10, 3, 3, 3),    
('Pedro Gómez', 11, 4, 1, 2),   
('Lucía Fernández', 12, 5, 2, 1); 

-- Insertar maestros
INSERT INTO Maestros (nombre, idUsuario, idSeccion, idGrado) VALUES
('Carlos Mendoza', 4, 1, 1),
('Laura Gómez', 5, 2, 2),
('María López', 6, 1, 1),  
('José Rivas', 7, 1, 1),   
('Rosa Mejía', 8, 1, 1),   
('Juan Torres', 9, 1, 1);  


INSERT INTO MaestroMateria (idUsuario, idMateria, Tema, tipo, descripcion) VALUES
(4, 1, 'Álgebra', 'Examen', 'Examen de Álgebra para 1° año'),
(4, 1, 'Suma', 'Tarea Cotidiana', 'Tarea sobre sumas básicas'),
(5, 2, 'Gramática', 'Examen', 'Examen de sujeto y predicado'),

(6, 3, 'La célula', 'Examen', 'Examen sobre estructura celular'),
(6, 3, 'Fotosíntesis', 'Tarea Cotidiana', 'Tarea sobre procesos vegetales'),

(7, 4, 'Independencia', 'Examen', 'Examen de la historia de independencia'),
(7, 4, 'Revolución', 'Laboratorio', 'Resumen de revoluciones sociales'),

(8, 5, 'Vocabulario', 'Tarea Cotidiana', 'Tarea de palabras nuevas'),
(8, 5, 'Reading Practice', 'Examen', 'Prueba de lectura'),

(9, 6, 'HTML Básico', 'Examen', 'Evaluación sobre etiquetas HTML'),
(9, 6, 'CSS Inicial', 'Tarea Cotidiana', 'Tarea de estilos en web');


INSERT INTO Notas (nota, tema, descripcion) VALUES
(8, 'Álgebra', 'Operaciones básicas'),
(9, 'Gramática', 'Sujeto y predicado'),
(7, 'Biología', 'Células'),
(10, 'Historia Moderna', 'Guerras mundiales'),
(8, 'Vocabulario', 'Palabras nuevas'),
(9, 'HTML', 'Introducción a páginas web'),
(9, 'La célula', 'Examen de ciencia básica'),
(8, 'Fotosíntesis', 'Actividad práctica sobre plantas'),
(10, 'Independencia', 'Examen patriótico'),
(9, 'Revolución', 'Tarea escrita'),
(9, 'Vocabulario', 'Palabras frecuentes'),
(8, 'Reading Practice', 'Lectura sobre animales'),
(10, 'HTML Básico', 'Buenas prácticas de etiquetas'),
(9, 'CSS Inicial', 'Estilos básicos');


INSERT INTO EstudianteMateriaNota (idEstudiante, idMateria, idNota) VALUES
(20250000, 1, 1),
(20250000, 2, 2),
(20250001, 1, 1),
(20250001, 2, 2),
(20250000, 3, 7),  
(20250000, 4, 9),  
(20250000, 5, 11), 
(20250000, 6, 13),
(20250001, 3, 8),
(20250001, 4, 10),
(20250001, 5, 12),
(20250001, 6, 14);

SELECT * FROM Usuarios
SELECT * FROM EstudianteMateriaNota
SELECT * FROM MaestroMateria
SELECT * FROM Notas
SELECT * FROM EstudianteMateriaNota
SELECT * FROM Maestros
SELECT * FROM Estudiantes
SELECT * FROM Seccion

--AYER