-- Otel Rezervasiya Sistemi - Veritabanı Sxemi
-- SQL Server üçün

CREATE DATABASE OtelRezervasyaDB;
GO

USE OtelRezervasyaDB;
GO

CREATE TABLE Oteller (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(150) NOT NULL,
    Sehir NVARCHAR(100) NOT NULL,
    Adres NVARCHAR(300) NOT NULL,
    UlduzSayi INT CHECK (UlduzSayi BETWEEN 1 AND 5),
    Aciklama NVARCHAR(MAX),
    ShəkilUrl NVARCHAR(500),
    YaradilmaTarixi DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE Otaqlar (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OtelId INT FOREIGN KEY REFERENCES Oteller(Id) ON DELETE CASCADE,
    OtaqNomresi NVARCHAR(20) NOT NULL,
    Tipi NVARCHAR(50) NOT NULL, -- Standart, Lüks, Suite
    QiymetPerGece DECIMAL(10,2) NOT NULL,
    NeferSayi INT NOT NULL,
    MovcudMu BIT DEFAULT 1,
    Aciklama NVARCHAR(500)
);

CREATE TABLE Musteriler (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(100) NOT NULL,
    Soyad NVARCHAR(100) NOT NULL,
    Email NVARCHAR(200) UNIQUE NOT NULL,
    SifreHash NVARCHAR(500) NOT NULL,
    Telefon NVARCHAR(20),
    QeydiyyatTarixi DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE Rezervasiyalar (
    Id INT PRIMARY KEY IDENTITY(1,1),
    MusteriId INT FOREIGN KEY REFERENCES Musteriler(Id) ON DELETE CASCADE,
    OtaqId INT FOREIGN KEY REFERENCES Otaqlar(Id),
    GirisTarixi DATETIME2 NOT NULL,
    CixisTarixi DATETIME2 NOT NULL,
    UmumliQiymet DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(50) DEFAULT 'Gözlənilir',
    Qeyd NVARCHAR(500),
    YaradilmaTarixi DATETIME2 DEFAULT GETUTCDATE()
);
GO

-- Sample data
INSERT INTO Oteller (Ad, Sehir, Adres, UlduzSayi, Aciklama) VALUES
('Grand Baku Hotel', 'Bakı', 'Nizami küçəsi 12', 5, 'Bakının mərkəzində lüks otel'),
('Caspian View', 'Bakı', 'Bulvar, Neftçilər pr. 5', 4, 'Xəzər dənizinə baxan otel'),
('Ganja Palace', 'Gəncə', 'Azadlıq meydanı 3', 4, 'Gəncənin ən yaxşı oteli');

INSERT INTO Otaqlar (OtelId, OtaqNomresi, Tipi, QiymetPerGece, NeferSayi) VALUES
(1, '101', 'Standart', 120.00, 2),
(1, '201', 'Lüks', 250.00, 2),
(1, '301', 'Suite', 450.00, 4),
(2, '101', 'Standart', 100.00, 2),
(2, '202', 'Lüks', 200.00, 2);
GO
