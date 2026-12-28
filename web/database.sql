-- Grand Order Airline database (MySQL / MariaDB).
-- The app runs this automatically the first time, when the tables do not exist yet.
-- You can also import it by hand in phpMyAdmin.
CREATE DATABASE IF NOT EXISTS airline CHARACTER SET utf8mb4;
USE airline;

CREATE TABLE IF NOT EXISTS users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Gender VARCHAR(10),
    CountryCode VARCHAR(6),
    ContactNumber VARCHAR(30),
    PasswordHash VARCHAR(255) COLLATE utf8mb4_bin NOT NULL,
    ConfirmPasswordHash VARCHAR(255),
    Email VARCHAR(150) NOT NULL UNIQUE,
    Role VARCHAR(10) NOT NULL DEFAULT 'USER'
);

CREATE TABLE IF NOT EXISTS aircraft (
    AircraftTypeID VARCHAR(10) PRIMARY KEY,
    AirlineName VARCHAR(100) NOT NULL,
    FirstClassSeats INT NOT NULL DEFAULT 0,
    BusinessClassSeats INT NOT NULL DEFAULT 0,
    EconomyClassSeats INT NOT NULL DEFAULT 0,
    PremiumClassSeats INT NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS sector (
    SectorID VARCHAR(10) PRIMARY KEY,
    Source VARCHAR(50) NOT NULL,
    Destination VARCHAR(50) NOT NULL,
    Weekday VARCHAR(100) NOT NULL,
    FirstClassFare DECIMAL(10,2) NOT NULL,
    BusinessClassFare DECIMAL(10,2) NOT NULL,
    EconomyClassFare DECIMAL(10,2) NOT NULL,
    PremiumClassFare DECIMAL(10,2) NOT NULL
);

CREATE TABLE IF NOT EXISTS promos (
    promo_name VARCHAR(100) PRIMARY KEY,
    discount INT NOT NULL
);

CREATE TABLE IF NOT EXISTS reservation (
    PNR VARCHAR(10) PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Gender VARCHAR(10),
    `From` VARCHAR(50) NOT NULL,
    `To` VARCHAR(50) NOT NULL,
    TravelDate DATE NOT NULL,
    ReturnDate DATE NULL,
    Class VARCHAR(20) NOT NULL,
    Fare DECIMAL(10,2) NOT NULL,
    Promo VARCHAR(100),
    Message TEXT,
    MealPreference VARCHAR(50),
    Passenger INT NOT NULL DEFAULT 1,
    Seat VARCHAR(100),
    TripType VARCHAR(20),
    Contact VARCHAR(30),
    BookingStatus VARCHAR(20) NOT NULL DEFAULT 'Pending',
    UserEmail VARCHAR(150) NULL
);

-- Sample data so booking works right away. Change it from the admin screens.
INSERT IGNORE INTO aircraft VALUES
    ('A320', 'Cebu Pacific Air', 16, 21, 18, 18),
    ('DH8D', 'Philippine Airlines', 16, 21, 18, 18);

INSERT IGNORE INTO sector VALUES
    ('S001', 'Manila', 'Cebu', 'Monday, Wednesday, Friday', 8500, 6000, 2500, 3800),
    ('S002', 'Cebu', 'Manila', 'Tuesday, Thursday, Saturday', 8500, 6000, 2500, 3800),
    ('S003', 'Manila', 'Davao', 'Monday, Thursday, Sunday', 9800, 7200, 3200, 4500),
    ('S004', 'Davao', 'Manila', 'Tuesday, Friday, Sunday', 9800, 7200, 3200, 4500),
    ('S005', 'Manila', 'Boracay', 'Friday, Saturday, Sunday', 9000, 6500, 2800, 4000),
    ('S006', 'Boracay', 'Manila', 'Friday, Saturday, Sunday', 9000, 6500, 2800, 4000),
    ('S007', 'Cebu', 'Davao', 'Monday, Wednesday, Friday', 8000, 5800, 2400, 3600),
    ('S008', 'Davao', 'Cebu', 'Tuesday, Thursday, Saturday', 8000, 5800, 2400, 3600),
    ('S009', 'Cebu', 'Boracay', 'Monday, Friday, Sunday', 7500, 5400, 2200, 3300),
    ('S010', 'Boracay', 'Cebu', 'Monday, Friday, Sunday', 7500, 5400, 2200, 3300),
    ('S011', 'Davao', 'Boracay', 'Wednesday, Saturday, Sunday', 9500, 6900, 3000, 4300),
    ('S012', 'Boracay', 'Davao', 'Wednesday, Saturday, Sunday', 9500, 6900, 3000, 4300);

INSERT IGNORE INTO promos VALUES ('Summer Sale', 10), ('Student Promo', 15);
