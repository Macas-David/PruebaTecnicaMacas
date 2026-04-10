CREATE DATABASE Cine;
USE Cine;
CREATE TABLE Pelicula(
	id_pelicula INT IDENTITY(1,1) PRIMARY KEY,
	nombre varchar(20) not null,
	duracion INT not null,
	estado varchar(10) not null DEFAULT 'activa' 
);

CREATE TABLE sala_cine(
	id_sala INT IDENTITY(1,1) PRIMARY KEY,
	nombre varchar(20),
	estado varchar(20) not null DEFAULT 'activa'
);

CREATE TABLE pelicula_salacine(
	id_pelisala INT IDENTITY(1,1) PRIMARY KEY,
	id_salacine INT not null,
	id_pelicula INT not null,
	fecha_publicacion DATE NOT NULL,
    fecha_fin DATE NULL,

	CONSTRAINT FK_pelicula_salacine_sala
        FOREIGN KEY (id_salacine) REFERENCES sala_cine(id_sala),

    CONSTRAINT FK_pelicula_salacine_pelicula
        FOREIGN KEY (id_pelicula) REFERENCES pelicula(id_pelicula)
);

INSERT INTO Pelicula (nombre, duracion) VALUES
('Inception', 148),
('Titanic', 195),
('Avatar', 162),
('Matrix', 136),
('Gladiator', 155);

INSERT INTO sala_cine (nombre, estado) VALUES
('Sala 1', 'activa'),
('Sala 2', 'activa'),
('Sala 3', 'mantenimiento'),
('Sala 4', 'activa'),
('Sala 5', 'inactiva');

INSERT INTO pelicula_salacine (id_salacine, id_pelicula, fecha_publicacion, fecha_fin) VALUES
(1, 1, '2026-04-01', '2026-04-15'),
(2, 2, '2026-04-02', '2026-04-20'),
(3, 3, '2026-04-03', NULL),
(4, 4, '2026-04-04', '2026-04-18'),
(5, 5, '2026-04-05', NULL);

select * from Pelicula;
select * from sala_cine;
