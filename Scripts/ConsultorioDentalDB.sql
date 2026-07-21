CREATE DATABASE ConsultorioDentalDB;
GO

USE ConsultorioDentalDB;
GO

CREATE TABLE Especialidades
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250)
);

CREATE TABLE Pacientes
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Cedula NVARCHAR(20) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Correo NVARCHAR(100),
    Direccion NVARCHAR(200) NOT NULL
);

CREATE TABLE Servicios
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250),
    Precio DECIMAL(10,2) NOT NULL
);

CREATE TABLE Motivos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(300)
);

CREATE TABLE Consultorios
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Ubicacion NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(250)
);

CREATE TABLE Dentistas
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Correo NVARCHAR(100),
    EspecialidadId INT NOT NULL,

    CONSTRAINT FK_Dentistas_Especialidades
        FOREIGN KEY (EspecialidadId)
        REFERENCES Especialidades(Id)
);

CREATE TABLE HorariosDentistas
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DentistaId INT NOT NULL,
    Dia INT NOT NULL,
    HoraInicio TIME NOT NULL,
    HoraFin TIME NOT NULL,

    CONSTRAINT FK_Horarios_Dentistas
        FOREIGN KEY (DentistaId)
        REFERENCES Dentistas(Id)
);

CREATE TABLE Usuarios
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    NombreCompleto NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(20) NOT NULL
);

CREATE TABLE Citas
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    PacienteId INT NOT NULL,
    DentistaId INT NOT NULL,
    ServicioId INT NOT NULL,
    MotivoId INT NOT NULL,
    ConsultorioId INT NOT NULL,

    FechaCita DATE NOT NULL,
    HoraCita TIME NOT NULL,

    CONSTRAINT FK_Citas_Pacientes
        FOREIGN KEY (PacienteId)
        REFERENCES Pacientes(Id),

    CONSTRAINT FK_Citas_Dentistas
        FOREIGN KEY (DentistaId)
        REFERENCES Dentistas(Id),

    CONSTRAINT FK_Citas_Servicios
        FOREIGN KEY (ServicioId)
        REFERENCES Servicios(Id),

    CONSTRAINT FK_Citas_Motivos
        FOREIGN KEY (MotivoId)
        REFERENCES Motivos(Id),

    CONSTRAINT FK_Citas_Consultorios
        FOREIGN KEY (ConsultorioId)
        REFERENCES Consultorios(Id)
);

INSERT INTO Especialidades (Nombre, Descripcion)
VALUES
('Ortodoncia','Corrección dental'),
('Endodoncia','Tratamiento de conductos'),
('Odontología General','Consultas generales');

INSERT INTO Servicios (Nombre, Descripcion, Precio)
VALUES
('Limpieza Dental','Limpieza profesional',1500),
('Extracción','Extracción dental',3500),
('Blanqueamiento','Blanqueamiento dental',8000);

INSERT INTO Motivos (Nombre, Descripcion)
VALUES
('Dolor Dental','Dolor intenso'),
('Limpieza','Limpieza preventiva'),
('Revisión','Chequeo general');

INSERT INTO Consultorios (Nombre, Ubicacion, Descripcion)
VALUES
('Consultorio 1','Primer Piso','Odontología General'),
('Consultorio 2','Segundo Piso','Ortodoncia');

INSERT INTO Usuarios
(
    Username,
    Password,
    NombreCompleto,
    Correo,
    Rol
)
VALUES
(
    'admin',
    '123456',
    'Lorenzo David',
    'admin@consultorio.com',
    'Administrador'
);