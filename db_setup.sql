-- MySQL Database Setup Script for ARSKON AUTOMATION Reporting System
-- Database: raporlama_db

CREATE DATABASE IF NOT EXISTS raporlama_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE raporlama_db;

-- Table: hammadde_uretim (Records for detailed reports)
CREATE TABLE IF NOT EXISTS hammadde_uretim (
    id INT AUTO_INCREMENT PRIMARY KEY,
    tarih DATETIME NOT NULL,
    mamul_kodu VARCHAR(50) NOT NULL,
    mamul_adi VARCHAR(100) NOT NULL,
    istenen_parti INT NOT NULL,
    verilen_parti INT NOT NULL,
    hammadde_kodu VARCHAR(50) NOT NULL,
    hammadde_adi VARCHAR(100) NOT NULL,
    istenen_kg DECIMAL(10,2) NOT NULL,
    verilen_kg DECIMAL(10,2) NOT NULL,
    hata_kg DECIMAL(10,2) NOT NULL DEFAULT 0,
    dozaj_suresi TIME,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table: mamul_uretim (Summary records for mamul reports)
CREATE TABLE IF NOT EXISTS mamul_uretim (
    id INT AUTO_INCREMENT PRIMARY KEY,
    tarih DATETIME NOT NULL,
    mamul_kodu VARCHAR(50) NOT NULL,
    mamul_adi VARCHAR(100) NOT NULL,
    istenen_parti INT NOT NULL,
    verilen_parti INT NOT NULL,
    istenen_kg DECIMAL(10,2) NOT NULL,
    verilen_kg DECIMAL(10,2) NOT NULL,
    hata_kg DECIMAL(10,2) NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table: hammadde_ozet (Summary records for hammadde reports)
CREATE TABLE IF NOT EXISTS hammadde_ozet (
    id INT AUTO_INCREMENT PRIMARY KEY,
    hammadde_kodu VARCHAR(50) NOT NULL,
    hammadde_adi VARCHAR(100) NOT NULL,
    istenen_kg DECIMAL(10,2) NOT NULL,
    verilen_kg DECIMAL(10,2) NOT NULL,
    hata_kg DECIMAL(10,2) NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table: mamul_ozet (Summary records for mamul reports)
CREATE TABLE IF NOT EXISTS mamul_ozet (
    id INT AUTO_INCREMENT PRIMARY KEY,
    mamul_kodu VARCHAR(50) NOT NULL,
    mamul_adi VARCHAR(100) NOT NULL,
    istenen_kg DECIMAL(10,2) NOT NULL,
    verilen_kg DECIMAL(10,2) NOT NULL,
    hata_kg DECIMAL(10,2) NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Insert test data for detailed hammadde report
INSERT INTO hammadde_uretim (tarih, mamul_kodu, mamul_adi, istenen_parti, verilen_parti, hammadde_kodu, hammadde_adi, istenen_kg, verilen_kg, hata_kg, dozaj_suresi) VALUES
('2025-12-01 08:30:00', 'M001', 'Buyutme Yemi', 1, 1, 'H001', 'Bugday', 500.00, 499.50, 0.50, '00:02:15'),
('2025-12-01 08:35:00', 'M001', 'Buyutme Yemi', 1, 1, 'H002', 'Misir', 300.00, 300.20, -0.20, '00:01:45'),
('2025-12-01 09:15:00', 'M002', 'Baslangic Yemi', 1, 1, 'H001', 'Bugday', 400.00, 401.00, -1.00, '00:01:55');

-- Insert test data for detailed mamul report
INSERT INTO mamul_uretim (tarih, mamul_kodu, mamul_adi, istenen_parti, verilen_parti, istenen_kg, verilen_kg, hata_kg) VALUES
('2025-12-01 08:30:00', 'M001', 'Buyutme Yemi', 10, 10, 5000.00, 4995.00, 5.00),
('2025-12-01 10:45:00', 'M002', 'Baslangic Yemi', 5, 5, 2500.00, 2502.00, -2.00);

-- Insert test data for summary hammadde report
INSERT INTO hammadde_ozet (hammadde_kodu, hammadde_adi, istenen_kg, verilen_kg, hata_kg) VALUES
('H001', 'Bugday', 5000.00, 4995.50, 4.50),
('H002', 'Misir', 3000.00, 3002.00, -2.00),
('H003', 'Arpa', 2000.00, 1990.00, 10.00);

-- Insert test data for summary mamul report
INSERT INTO mamul_ozet (mamul_kodu, mamul_adi, istenen_kg, verilen_kg, hata_kg) VALUES
('M001', 'Buyutme Yemi', 10000.00, 9990.00, 10.00),
('M002', 'Baslangic Yemi', 5000.00, 5005.00, -5.00);

-- Create indexes
CREATE INDEX idx_hu_tarih ON hammadde_uretim(tarih);
CREATE INDEX idx_mu_tarih ON mamul_uretim(tarih);
