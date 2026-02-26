-- Cursos 
CREATE TABLE Cursos (
    idCurso INT PRIMARY KEY IDENTITY(1,1),
    nomCurso VARCHAR(100) NOT NULL,
    desCurso VARCHAR(255) NOT NULL
);

-- Insertar curso
CREATE PROCEDURE spInsertarCurso
    @nomCurso VARCHAR(100),
    @desCurso VARCHAR(255)
AS
BEGIN
    INSERT INTO Cursos (nomCurso, desCurso)
    VALUES (@nomCurso, @desCurso);
END;

-- Actualizar curso
CREATE PROCEDURE spActualizarCurso
    @idCurso INT,
    @nomCurso VARCHAR(100),
    @desCurso VARCHAR(255)
AS
BEGIN
    UPDATE Cursos
    SET nomCurso = @nomCurso,
        desCurso = @desCurso
    WHERE idCurso = @idCurso;
END;

-- Eliminar curso
CREATE PROCEDURE spEliminarCurso
    @idCurso INT
AS
BEGIN
    DELETE FROM Cursos WHERE idCurso = @idCurso;
END;

-- Seleccionar todos los cursos
CREATE PROCEDURE spSeleccionarCursos
AS
BEGIN
    SELECT * FROM Cursos;
END;

-- Modulos 
CREATE TABLE Modulos (
    idModulo INT PRIMARY KEY IDENTITY(1,1),
    idCurso INT NOT NULL,
    nomModulo VARCHAR(100) NOT NULL,
    durModulo INT NOT NULL, -- duración en horas
    CONSTRAINT fkCursoModulo FOREIGN KEY (idCurso) REFERENCES Cursos(idCurso) ON DELETE CASCADE
);

-- Insertar módulo
CREATE PROCEDURE spInsertarModulo
    @idCurso INT,
    @nomModulo VARCHAR(100),
    @durModulo INT
AS
BEGIN
    INSERT INTO Modulos (idCurso, nomModulo, durModulo)
    VALUES (@idCurso, @nomModulo, @durModulo);
END;

-- Actualizar módulo
CREATE PROCEDURE spActualizarModulo
    @idModulo INT,
    @idCurso INT,
    @nomModulo VARCHAR(100),
    @durModulo INT
AS
BEGIN
    UPDATE Modulos
    SET idCurso = @idCurso,
        nomModulo = @nomModulo,
        durModulo = @durModulo
    WHERE idModulo = @idModulo;
END;

-- Eliminar módulo
CREATE PROCEDURE spEliminarModulo
    @idModulo INT
AS
BEGIN
    DELETE FROM Modulos WHERE idModulo = @idModulo;
END;

-- Seleccionar todos los módulos por curso
CREATE PROCEDURE spSeleccionarModulosPorCurso
    @idCurso INT
AS
BEGIN
    SELECT 
        idModulo,
        nomModulo,
        durModulo
    FROM 
        Modulos
    WHERE 
        idCurso = @idCurso;
END;

-- Seleccionar todos los módulos
CREATE PROCEDURE spSeleccionarModulos
AS
BEGIN
    SELECT 
        idModulo,
        nomModulo,
        durModulo,
        idCurso
    FROM 
        Modulos;
END;


ALTER PROCEDURE spActualizarModulo
    @idModulo INT,
    @nomModulo NVARCHAR(100),
    @durModulo INT
AS
BEGIN
    UPDATE Modulo
    SET 
        nomModulo = @nomModulo,
        durModulo = @durModulo
    WHERE idModulo = @idModulo;
END

ALTER PROCEDURE spActualizarModulo
    @idModulo INT,
    @nomModulo NVARCHAR(100),
    @durModulo INT
AS
BEGIN
    UPDATE Modulos 
    SET 
        nomModulo = @nomModulo,
        durModulo = @durModulo
    WHERE idModulo = @idModulo;
END
