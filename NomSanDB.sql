IF DB_ID('NomSanDB') IS NULL
    CREATE DATABASE NomSanDB;
GO

USE NomSanDB;
GO

IF OBJECT_ID('Nom') IS NOT NULL DROP TABLE Nom;
IF OBJECT_ID('Hereglegch') IS NOT NULL DROP TABLE Hereglegch;
GO

-- Номын санч (нэвтрэх хэрэглэгч)
CREATE TABLE Hereglegch
(
    Id      INT IDENTITY PRIMARY KEY,
    Ner     NVARCHAR(50) NOT NULL,
    NuutsUg NVARCHAR(50) NOT NULL
);

-- Номнууд
CREATE TABLE Nom
(
    Id         INT IDENTITY PRIMARY KEY,
    Ner        NVARCHAR(100) NOT NULL,
    Zohiolch   NVARCHAR(100) NOT NULL,
    HevlesenOn INT NOT NULL,
    Too        INT NOT NULL
);
GO

INSERT INTO Hereglegch (Ner, NuutsUg) VALUES (N'admin', N'1234');

INSERT INTO Nom (Ner, Zohiolch, HevlesenOn, Too) VALUES
(N'Тунгалаг Тамир',               N'Ч.Лодойдамба',      1962, 3),
(N'Үүлэн чөлөөний цэнхэр тэнгэр', N'Б.Ринчен',          1954, 2),
(N'Миний нутаг',                  N'Д.Нацагдорж',       1933, 5),
(N'Харри Поттер',                 N'Ж.К.Роулинг',       1997, 4),
(N'Бяцхан ханхүү',                N'А.Сент-Экзюпери',   1943, 6);
GO

SELECT * FROM Hereglegch;
SELECT * FROM Nom;
