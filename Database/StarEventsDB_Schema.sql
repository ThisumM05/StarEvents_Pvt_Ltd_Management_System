-- ========================================
-- StarEvents Pvt Ltd Database Schema
-- Online Event Ticketing System
-- Database: MySQL (XAMPP)
-- ========================================

-- Create Database
CREATE DATABASE IF NOT EXISTS starevents_db;
USE starevents_db;

-- ========================================
-- Drop existing tables (for clean installation)
-- ========================================
DROP TABLE IF EXISTS Payments;
DROP TABLE IF EXISTS Tickets;
DROP TABLE IF EXISTS Discounts;
DROP TABLE IF EXISTS Events;
DROP TABLE IF EXISTS Customers;
DROP TABLE IF EXISTS Organizers;
DROP TABLE IF EXISTS Admins;
DROP TABLE IF EXISTS Users;

-- ========================================
-- Table: Users (Base table for all user types)
-- Demonstrates INHERITANCE concept
-- ========================================
CREATE TABLE Users (
    UserId INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    PhoneNumber VARCHAR(15),
    UserType VARCHAR(20) NOT NULL, -- Admin, Organizer, Customer
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive BOOLEAN DEFAULT TRUE,
    INDEX idx_email (Email),
    INDEX idx_usertype (UserType)
);

-- ========================================
-- Table: Admins (Inherits from Users)
-- ========================================
CREATE TABLE Admins (
    AdminId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    Department VARCHAR(100),
    LastLoginDate DATETIME,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

-- ========================================
-- Table: Organizers (Inherits from Users)
-- ========================================
CREATE TABLE Organizers (
    OrganizerId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    CompanyName VARCHAR(100),
    Address VARCHAR(200),
    IsVerified BOOLEAN DEFAULT FALSE,
    TotalRevenue DECIMAL(10,2) DEFAULT 0,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

-- ========================================
-- Table: Customers (Inherits from Users)
-- ========================================
CREATE TABLE Customers (
    CustomerId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    LoyaltyPoints INT DEFAULT 0,
    TotalSpent DECIMAL(10,2) DEFAULT 0,
    PreferredCategories VARCHAR(200),
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

-- ========================================
-- Table: Events
-- ========================================
CREATE TABLE Events (
    EventId INT AUTO_INCREMENT PRIMARY KEY,
    EventName VARCHAR(200) NOT NULL,
    Description TEXT NOT NULL,
    Category VARCHAR(50) NOT NULL, -- Music, Sports, Technology, Arts, Comedy, etc.
    EventDate DATE NOT NULL,
    EventTime TIME NOT NULL,
    Location VARCHAR(200) NOT NULL,
    City VARCHAR(100) NOT NULL,
    Venue VARCHAR(200) NOT NULL,
    TotalSeats INT NOT NULL,
    AvailableSeats INT NOT NULL,
    TicketPrice DECIMAL(10,2) NOT NULL,
    ImageUrl VARCHAR(500),
    OrganizerId INT NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (OrganizerId) REFERENCES Users(UserId),
    INDEX idx_category (Category),
    INDEX idx_city (City),
    INDEX idx_eventdate (EventDate),
    INDEX idx_organizer (OrganizerId)
);

-- ========================================
-- Table: Discounts
-- ========================================
CREATE TABLE Discounts (
    DiscountId INT AUTO_INCREMENT PRIMARY KEY,
    DiscountCode VARCHAR(100) NOT NULL UNIQUE,
    Description VARCHAR(200) NOT NULL,
    DiscountType VARCHAR(20) NOT NULL, -- Percentage, Fixed
    DiscountValue DECIMAL(10,2) NOT NULL,
    MinimumPurchase DECIMAL(10,2),
    MaximumDiscount DECIMAL(10,2),
    ValidFrom DATETIME NOT NULL,
    ValidTo DATETIME NOT NULL,
    UsageLimit INT,
    UsedCount INT DEFAULT 0,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_code (DiscountCode),
    INDEX idx_active (IsActive)
);

-- ========================================
-- Table: Tickets
-- ========================================
CREATE TABLE Tickets (
    TicketId INT AUTO_INCREMENT PRIMARY KEY,
    EventId INT NOT NULL,
    CustomerId INT NOT NULL,
    TicketNumber VARCHAR(100) NOT NULL UNIQUE,
    Quantity INT NOT NULL DEFAULT 1,
    UnitPrice DECIMAL(10,2) NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL,
    DiscountId INT,
    DiscountAmount DECIMAL(10,2) DEFAULT 0,
    FinalPrice DECIMAL(10,2) NOT NULL,
    QRCodePath VARCHAR(500),
    BookingDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Status VARCHAR(20) DEFAULT 'Pending', -- Pending, Confirmed, Cancelled
    IsUsed BOOLEAN DEFAULT FALSE,
    UsedDate DATETIME,
    FOREIGN KEY (EventId) REFERENCES Events(EventId),
    FOREIGN KEY (CustomerId) REFERENCES Users(UserId),
    FOREIGN KEY (DiscountId) REFERENCES Discounts(DiscountId),
    INDEX idx_event (EventId),
    INDEX idx_customer (CustomerId),
    INDEX idx_status (Status),
    INDEX idx_ticketnumber (TicketNumber)
);

-- ========================================
-- Table: Payments
-- ========================================
CREATE TABLE Payments (
    PaymentId INT AUTO_INCREMENT PRIMARY KEY,
    TicketId INT NOT NULL,
    CustomerId INT NOT NULL,
    TransactionId VARCHAR(100) NOT NULL UNIQUE,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod VARCHAR(50) NOT NULL, -- CreditCard, DebitCard, PayPal
    Status VARCHAR(20) DEFAULT 'Pending', -- Pending, Completed, Failed, Refunded
    PaymentDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Remarks VARCHAR(500),
    FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId),
    FOREIGN KEY (CustomerId) REFERENCES Users(UserId),
    INDEX idx_ticket (TicketId),
    INDEX idx_customer (CustomerId),
    INDEX idx_transaction (TransactionId),
    INDEX idx_status (Status)
);

-- ========================================
-- Insert Sample Data
-- ========================================

-- Insert Admin User
INSERT INTO Users (FirstName, LastName, Email, Password, PhoneNumber, UserType, CreatedAt) 
VALUES ('Admin', 'User', 'admin@starevents.lk', 'admin123', '0771234567', 'Admin', NOW());

INSERT INTO Admins (UserId, Department, LastLoginDate) 
VALUES (LAST_INSERT_ID(), 'IT Management', NOW());

-- Insert Organizers
INSERT INTO Users (FirstName, LastName, Email, Password, PhoneNumber, UserType, CreatedAt) 
VALUES 
('Nimal', 'Perera', 'nimal@eventpro.lk', 'organizer123', '0772345678', 'Organizer', NOW()),
('Saman', 'Silva', 'saman@showmaster.lk', 'organizer123', '0773456789', 'Organizer', NOW()),
('Kasun', 'Fernando', 'kasun@techevents.lk', 'organizer123', '0774567890', 'Organizer', NOW());

INSERT INTO Organizers (UserId, CompanyName, Address, IsVerified, TotalRevenue) 
VALUES 
(2, 'EventPro Lanka', '123 Galle Road, Colombo 03', TRUE, 0),
(3, 'ShowMaster Entertainment', '456 Kandy Road, Kandy', TRUE, 0),
(4, 'TechEvents Sri Lanka', '789 Peradeniya Road, Kandy', TRUE, 0);

-- Insert Customers
INSERT INTO Users (FirstName, LastName, Email, Password, PhoneNumber, UserType, CreatedAt) 
VALUES 
('Sunil', 'Jayawardena', 'sunil@email.com', 'customer123', '0775678901', 'Customer', NOW()),
('Kamala', 'Dissanayake', 'kamala@email.com', 'customer123', '0776789012', 'Customer', NOW()),
('Ruwan', 'Wijesinghe', 'ruwan@email.com', 'customer123', '0777890123', 'Customer', NOW()),
('Nisha', 'Rajapaksa', 'nisha@email.com', 'customer123', '0778901234', 'Customer', NOW()),
('Dinesh', 'Mendis', 'dinesh@email.com', 'customer123', '0779012345', 'Customer', NOW());

INSERT INTO Customers (UserId, LoyaltyPoints, TotalSpent, PreferredCategories) 
VALUES 
(5, 100, 5000.00, 'Music,Sports'),
(6, 50, 2500.00, 'Music,Arts'),
(7, 75, 3500.00, 'Technology,Sports'),
(8, 120, 6000.00, 'Music,Comedy'),
(9, 30, 1500.00, 'Sports,Technology');

-- Insert Events
INSERT INTO Events (EventName, Description, Category, EventDate, EventTime, Location, City, Venue, TotalSeats, AvailableSeats, TicketPrice, ImageUrl, OrganizerId, CreatedAt, IsActive) 
VALUES 
('Colombo Music Festival 2025', 'Sri Lanka\'s biggest music festival featuring top local and international artists', 'Music', '2025-02-15', '18:00:00', 'Galle Face Green', 'Colombo', 'Galle Face Green Arena', 5000, 4500, 2500.00, '/images/events/music-festival.jpg', 2, NOW(), TRUE),

('Tech Summit Sri Lanka', 'Annual technology conference with industry leaders and innovators', 'Technology', '2025-02-20', '09:00:00', 'BMICH', 'Colombo', 'Bandaranaike Memorial International Conference Hall', 1000, 850, 3500.00, '/images/events/tech-summit.jpg', 4, NOW(), TRUE),

('Kandy Cricket Match - SL vs India', 'International cricket match at the historic Pallekele Stadium', 'Sports', '2025-02-25', '14:30:00', 'Pallekele', 'Kandy', 'Pallekele International Cricket Stadium', 35000, 28000, 1500.00, '/images/events/cricket-match.jpg', 2, NOW(), TRUE),

('Art Exhibition Galle', 'Contemporary art exhibition featuring local and international artists', 'Arts', '2025-03-01', '10:00:00', 'Galle Fort', 'Galle', 'National Art Gallery Galle', 500, 450, 800.00, '/images/events/art-exhibition.jpg', 3, NOW(), TRUE),

('Stand-up Comedy Night', 'Hilarious stand-up comedy show with popular Sri Lankan comedians', 'Comedy', '2025-03-05', '19:30:00', 'Colombo City Center', 'Colombo', 'Stein Studios', 300, 250, 1200.00, '/images/events/comedy-night.jpg', 3, NOW(), TRUE),

('Negombo Beach Music Concert', 'Beachside music concert featuring reggae and pop artists', 'Music', '2025-03-10', '17:00:00', 'Negombo Beach', 'Negombo', 'Negombo Beach Arena', 2000, 1800, 2000.00, '/images/events/beach-concert.jpg', 2, NOW(), TRUE),

('Startup Pitch Competition', 'Entrepreneurs pitch their innovative business ideas to investors', 'Technology', '2025-03-15', '10:00:00', 'Trace Expert City', 'Colombo', 'Trace Expert City Convention Center', 800, 700, 1000.00, '/images/events/startup-pitch.jpg', 4, NOW(), TRUE),

('Colombo Marathon 2025', 'Annual marathon event through the streets of Colombo', 'Sports', '2025-03-20', '06:00:00', 'Galle Face Green', 'Colombo', 'Colombo City Streets', 10000, 8500, 500.00, '/images/events/marathon.jpg', 2, NOW(), TRUE),

('Traditional Dance Festival', 'Showcase of Sri Lankan traditional dance forms', 'Arts', '2025-03-25', '18:00:00', 'Nelum Pokuna', 'Colombo', 'Nelum Pokuna Theatre', 1200, 1000, 1500.00, '/images/events/dance-festival.jpg', 3, NOW(), TRUE),

('Food & Music Festival', 'Culinary delights combined with live music performances', 'Music', '2025-04-01', '16:00:00', 'Viharamahadevi Park', 'Colombo', 'Viharamahadevi Park Grounds', 3000, 2700, 1800.00, '/images/events/food-music.jpg', 2, NOW(), TRUE);

-- Insert Discounts
INSERT INTO Discounts (DiscountCode, Description, DiscountType, DiscountValue, MinimumPurchase, MaximumDiscount, ValidFrom, ValidTo, UsageLimit, UsedCount, IsActive, CreatedAt) 
VALUES 
('WELCOME10', 'Welcome discount - 10% off for new customers', 'Percentage', 10.00, 1000.00, 500.00, '2025-01-01 00:00:00', '2025-12-31 23:59:59', NULL, 0, TRUE, NOW()),

('NEWYEAR2025', 'New Year special - 15% off all events', 'Percentage', 15.00, 2000.00, 1000.00, '2025-01-01 00:00:00', '2025-01-31 23:59:59', 100, 0, TRUE, NOW()),

('EARLYBIRD', 'Early bird discount - 500 LKR off', 'Fixed', 500.00, 1500.00, NULL, '2025-01-01 00:00:00', '2025-06-30 23:59:59', NULL, 0, TRUE, NOW()),

('LOYALTY20', 'Loyalty reward - 20% off for returning customers', 'Percentage', 20.00, 3000.00, 1500.00, '2025-01-01 00:00:00', '2025-12-31 23:59:59', NULL, 0, TRUE, NOW()),

('FLASH1000', 'Flash sale - 1000 LKR instant discount', 'Fixed', 1000.00, 2500.00, NULL, '2025-02-01 00:00:00', '2025-02-15 23:59:59', 50, 0, TRUE, NOW());

-- Insert Sample Tickets (Bookings)
INSERT INTO Tickets (EventId, CustomerId, TicketNumber, Quantity, UnitPrice, TotalPrice, DiscountId, DiscountAmount, FinalPrice, QRCodePath, BookingDate, Status, IsUsed) 
VALUES 
(1, 5, 'STAR20250101120001', 2, 2500.00, 5000.00, 1, 500.00, 4500.00, '/qrcodes/ticket_1.png', '2025-01-10 12:00:00', 'Confirmed', FALSE),
(2, 6, 'STAR20250105140001', 1, 3500.00, 3500.00, NULL, 0, 3500.00, '/qrcodes/ticket_2.png', '2025-01-15 14:00:00', 'Confirmed', FALSE),
(3, 7, 'STAR20250108100001', 4, 1500.00, 6000.00, 3, 500.00, 5500.00, '/qrcodes/ticket_3.png', '2025-01-18 10:00:00', 'Confirmed', FALSE),
(4, 8, 'STAR20250112160001', 2, 800.00, 1600.00, NULL, 0, 1600.00, '/qrcodes/ticket_4.png', '2025-01-22 16:00:00', 'Confirmed', FALSE),
(5, 9, 'STAR20250115110001', 3, 1200.00, 3600.00, 1, 360.00, 3240.00, '/qrcodes/ticket_5.png', '2025-01-25 11:00:00', 'Confirmed', FALSE);

-- Insert Sample Payments
INSERT INTO Payments (TicketId, CustomerId, TransactionId, Amount, PaymentMethod, Status, PaymentDate, Remarks) 
VALUES 
(1, 5, 'TXN202501101200012345', 4500.00, 'CreditCard', 'Completed', '2025-01-10 12:05:00', 'Payment successful'),
(2, 6, 'TXN202501151400023456', 3500.00, 'CreditCard', 'Completed', '2025-01-15 14:03:00', 'Payment successful'),
(3, 7, 'TXN202501181000034567', 5500.00, 'PayPal', 'Completed', '2025-01-18 10:08:00', 'Payment successful'),
(4, 8, 'TXN202501221600045678', 1600.00, 'CreditCard', 'Completed', '2025-01-22 16:02:00', 'Payment successful'),
(5, 9, 'TXN202501251100056789', 3240.00, 'CreditCard', 'Completed', '2025-01-25 11:06:00', 'Payment successful');

-- Update available seats for booked events
UPDATE Events SET AvailableSeats = AvailableSeats - 2 WHERE EventId = 1;
UPDATE Events SET AvailableSeats = AvailableSeats - 1 WHERE EventId = 2;
UPDATE Events SET AvailableSeats = AvailableSeats - 4 WHERE EventId = 3;
UPDATE Events SET AvailableSeats = AvailableSeats - 2 WHERE EventId = 4;
UPDATE Events SET AvailableSeats = AvailableSeats - 3 WHERE EventId = 5;

-- ========================================
-- Verification Queries
-- ========================================

-- View all users
SELECT * FROM Users;

-- View all events with organizer details
SELECT e.*, CONCAT(u.FirstName, ' ', u.LastName) as OrganizerName
FROM Events e
INNER JOIN Users u ON e.OrganizerId = u.UserId;

-- View all bookings with details
SELECT t.*, e.EventName, CONCAT(u.FirstName, ' ', u.LastName) as CustomerName
FROM Tickets t
INNER JOIN Events e ON t.EventId = e.EventId
INNER JOIN Users u ON t.CustomerId = u.UserId;

-- View revenue statistics
SELECT 
    COUNT(*) as TotalBookings,
    SUM(FinalPrice) as TotalRevenue,
    AVG(FinalPrice) as AverageBookingValue
FROM Tickets
WHERE Status = 'Confirmed';

-- ========================================
-- End of Database Schema
-- ========================================
