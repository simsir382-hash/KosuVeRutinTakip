-- ============================================================================
-- Koşu ve Rutin Takip Sistemi - Veritabanı Kurulum ve Örnek Veri Betiği (MySQL)
-- C# Katmanlı Mimari (Repositories & Models) Sütun İsimleriyle Tam Uyumludur
-- ============================================================================

-- Veritabanını Türkçe karakter desteğiyle oluşturur ve aktif hale getirir
CREATE DATABASE IF NOT EXISTS KosuVeRutinDB CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE KosuVeRutinDB;

-- 1. Kullanıcılar Tablosu (Users)
CREATE TABLE IF NOT EXISTS Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL
);

-- 2. Aktivite Türleri Tablosu (ActivityTypes)
CREATE TABLE IF NOT EXISTS ActivityTypes (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TypeName VARCHAR(50) NOT NULL UNIQUE,
    Unit VARCHAR(20) NOT NULL
);

-- 3. Antrenman Kayıtları Tablosu (Workouts - Users ve ActivityTypes ile ilişkili)
CREATE TABLE IF NOT EXISTS Workouts (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    ActivityTypeId INT NOT NULL,
    WorkoutDate DATE NOT NULL,
    DistanceKm DECIMAL(6,2) DEFAULT 0,
    DurationMinutes INT NOT NULL,
    Notes VARCHAR(255),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (ActivityTypeId) REFERENCES ActivityTypes(Id)
);

-- 4. Günlük Uyku ve Rutin Takip Tablosu (DailyRoutines - Users ile ilişkili)
CREATE TABLE IF NOT EXISTS DailyRoutines (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    RoutineDate DATE NOT NULL,
    SleepHours DECIMAL(4,2) NOT NULL,
    ColdShowerDone TINYINT(1) DEFAULT 0,
    MeditationDone TINYINT(1) DEFAULT 0,
    ReadingDone TINYINT(1) DEFAULT 0,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

-- Varsayılan Başlangıç Aktivite Türleri
INSERT IGNORE INTO ActivityTypes (Id, TypeName, Unit) VALUES
(1, 'Açık Hava Koşusu', 'km'),
(2, 'Tempolu Yürüyüş', 'km'),
(3, 'Kuvvet / Vücut Ağırlığı', 'dk');

-- Test ve Sunum İçin Örnek Kullanıcı Kaydı
INSERT IGNORE INTO Users (Id, Username, PasswordHash, FullName) VALUES
(1, 'metehan', '1234', 'Metehan Şimşir');