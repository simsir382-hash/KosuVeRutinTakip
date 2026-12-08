CREATE DATABASE IF NOT EXISTS KosuVeRutinDB 
CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE KosuVeRutinDB;

-- 1. Kullanıcılar Tablosu (İletişim bilgileri dahil)
CREATE TABLE IF NOT EXISTS Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NULL UNIQUE,
    PhoneNumber VARCHAR(20) NULL UNIQUE
);

-- 2. Aktivite Türleri Tablosu (Koşu, Yürüyüş, Meditasyon vb.)
CREATE TABLE IF NOT EXISTS ActivityTypes (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TypeName VARCHAR(50) NOT NULL,
    Unit VARCHAR(20) NOT NULL -- 'km' veya 'dakika'
);

-- 3. Antrenman Kayıtları Tablosu
CREATE TABLE IF NOT EXISTS Workouts (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    ActivityTypeId INT NOT NULL,
    WorkoutDate DATE NOT NULL,
    DistanceKm DECIMAL(6, 2) DEFAULT 0,
    DurationMinutes INT NOT NULL,
    Notes VARCHAR(255),
    CONSTRAINT fk_workout_user FOREIGN KEY (UserId) 
        REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT fk_workout_activity FOREIGN KEY (ActivityTypeId) 
        REFERENCES ActivityTypes(Id) ON DELETE RESTRICT
);

-- 4. Günlük Uyku ve Rutin Takip Tablosu
CREATE TABLE IF NOT EXISTS DailyRoutines (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    RoutineDate DATE NOT NULL,
    SleepHours DECIMAL(4, 1) NOT NULL,
    ColdShowerDone BOOLEAN DEFAULT FALSE,
    MeditationDone BOOLEAN DEFAULT FALSE,
    ReadingDone BOOLEAN DEFAULT FALSE,
    CONSTRAINT fk_routine_user FOREIGN KEY (UserId) 
        REFERENCES Users(Id) ON DELETE CASCADE
);

-- Test İçin Başlangıç Verileri
INSERT IGNORE INTO Users (Id, Username, PasswordHash, FullName, Email, PhoneNumber) 
VALUES (1, 'metehan', '1234', 'Metehan Şimşir', 'metehan@example.com', '05551234567');

INSERT IGNORE INTO ActivityTypes (Id, TypeName, Unit) VALUES 
(1, 'Açık Hava Koşusu', 'km'),
(2, 'Tempolu Yürüyüş', 'km'),
(3, 'Meditasyon', 'dakika'),
(4, 'Esneme & Mobilite', 'dakika');

INSERT IGNORE INTO Workouts (Id, UserId, ActivityTypeId, WorkoutDate, DistanceKm, DurationMinutes, Notes) VALUES 
(1, 1, 1, CURDATE(), 6.50, 38, 'Sabah sahil parkuru koşusu'),
(2, 1, 2, DATE_SUB(CURDATE(), INTERVAL 1 DAY), 2.50, 25, 'Akşam dinlenme yürüyüşü');

INSERT IGNORE INTO DailyRoutines (Id, UserId, RoutineDate, SleepHours, ColdShowerDone, MeditationDone, ReadingDone) VALUES 
(1, 1, CURDATE(), 7.5, TRUE, TRUE, TRUE);