-- LOGIMA Database Schema for MySQL
-- Logistics Management System Database

-- Create Database
CREATE DATABASE IF NOT EXISTS logima_db;
USE logima_db;

-- Users Table
CREATE TABLE IF NOT EXISTS users (
	user_id INT PRIMARY KEY AUTO_INCREMENT,
	full_name VARCHAR(255) NOT NULL,
	email VARCHAR(255) UNIQUE NOT NULL,
	username VARCHAR(100) UNIQUE NOT NULL,
	password_hash VARCHAR(255) NOT NULL,
	status ENUM('Active', 'Inactive', 'Pending') DEFAULT 'Active',
	created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	last_login TIMESTAMP NULL,
	INDEX idx_email (email),
	INDEX idx_username (username)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Organizations Table
CREATE TABLE IF NOT EXISTS organizations (
	organization_id INT PRIMARY KEY AUTO_INCREMENT,
	organization_name VARCHAR(255) NOT NULL,
	description TEXT,
	team_code VARCHAR(20) UNIQUE NOT NULL,
	created_by INT NOT NULL,
	created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	status ENUM('Active', 'Inactive') DEFAULT 'Active',
	FOREIGN KEY (created_by) REFERENCES users(user_id) ON DELETE RESTRICT,
	INDEX idx_team_code (team_code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Team Members Table
CREATE TABLE IF NOT EXISTS team_members (
	team_member_id INT PRIMARY KEY AUTO_INCREMENT,
	organization_id INT NOT NULL,
	user_id INT NOT NULL,
	role ENUM('Administrator', 'Logistics Officer', 'Warehouse Staff', 'Personnel', 'Viewer') NOT NULL,
	status ENUM('Active', 'Inactive', 'Pending Approval') DEFAULT 'Pending Approval',
	joined_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (organization_id) REFERENCES organizations(organization_id) ON DELETE CASCADE,
	FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
	UNIQUE KEY unique_org_user (organization_id, user_id),
	INDEX idx_org_id (organization_id),
	INDEX idx_user_id (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Categories Table
CREATE TABLE IF NOT EXISTS categories (
	category_id INT PRIMARY KEY AUTO_INCREMENT,
	organization_id INT NOT NULL,
	category_name VARCHAR(255) NOT NULL,
	description TEXT,
	status ENUM('Active', 'Inactive') DEFAULT 'Active',
	created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (organization_id) REFERENCES organizations(organization_id) ON DELETE CASCADE,
	INDEX idx_org_id (organization_id),
	UNIQUE KEY unique_category (organization_id, category_name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Inventory Table
CREATE TABLE IF NOT EXISTS inventory (
	item_id INT PRIMARY KEY AUTO_INCREMENT,
	organization_id INT NOT NULL,
	category_id INT NOT NULL,
	item_name VARCHAR(255) NOT NULL,
	quantity INT DEFAULT 0,
	unit VARCHAR(50),
	unit_price DECIMAL(10, 2),
	minimum_stock INT DEFAULT 0,
	location VARCHAR(255),
	assigned_person INT,
	description TEXT,
	status ENUM('Available', 'Low Stock', 'Out of Stock') DEFAULT 'Available',
	created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	last_updated TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	FOREIGN KEY (organization_id) REFERENCES organizations(organization_id) ON DELETE CASCADE,
	FOREIGN KEY (category_id) REFERENCES categories(category_id) ON DELETE RESTRICT,
	FOREIGN KEY (assigned_person) REFERENCES users(user_id) ON DELETE SET NULL,
	INDEX idx_org_id (organization_id),
	INDEX idx_category_id (category_id),
	INDEX idx_status (status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Inventory Transactions Table
CREATE TABLE IF NOT EXISTS inventory_transactions (
	transaction_id INT PRIMARY KEY AUTO_INCREMENT,
	item_id INT NOT NULL,
	user_id INT NOT NULL,
	transaction_type ENUM('Stock In', 'Stock Out', 'Adjustment', 'Transfer') NOT NULL,
	quantity_change INT NOT NULL,
	transaction_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	notes TEXT,
	FOREIGN KEY (item_id) REFERENCES inventory(item_id) ON DELETE RESTRICT,
	FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE RESTRICT,
	INDEX idx_item_id (item_id),
	INDEX idx_date (transaction_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tasks Table
CREATE TABLE IF NOT EXISTS tasks (
	task_id INT PRIMARY KEY AUTO_INCREMENT,
	organization_id INT NOT NULL,
	category_id INT,
	task_name VARCHAR(255) NOT NULL,
	assigned_to INT NOT NULL,
	priority ENUM('LOW', 'MEDIUM', 'HIGH') DEFAULT 'MEDIUM',
	deadline DATETIME,
	status ENUM('Pending', 'In Progress', 'Completed', 'Overdue') DEFAULT 'Pending',
	location VARCHAR(255),
	description TEXT,
	created_by INT NOT NULL,
	created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	last_updated TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	FOREIGN KEY (organization_id) REFERENCES organizations(organization_id) ON DELETE CASCADE,
	FOREIGN KEY (category_id) REFERENCES categories(category_id) ON DELETE SET NULL,
	FOREIGN KEY (assigned_to) REFERENCES users(user_id) ON DELETE RESTRICT,
	FOREIGN KEY (created_by) REFERENCES users(user_id) ON DELETE RESTRICT,
	INDEX idx_org_id (organization_id),
	INDEX idx_assigned_to (assigned_to),
	INDEX idx_status (status),
	INDEX idx_deadline (deadline)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Notifications Table
CREATE TABLE IF NOT EXISTS notifications (
	notification_id INT PRIMARY KEY AUTO_INCREMENT,
	user_id INT NOT NULL,
	notification_type ENUM('Stock Alert', 'Task Deadline', 'Member Request', 'System') NOT NULL,
	message TEXT NOT NULL,
	related_item_id INT,
	is_read BOOLEAN DEFAULT FALSE,
	created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
	INDEX idx_user_id (user_id),
	INDEX idx_is_read (is_read)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Activity Log Table
CREATE TABLE IF NOT EXISTS activity_log (
	activity_id INT PRIMARY KEY AUTO_INCREMENT,
	organization_id INT NOT NULL,
	user_id INT NOT NULL,
	action VARCHAR(255) NOT NULL,
	description TEXT,
	related_entity_type VARCHAR(50),
	related_entity_id INT,
	activity_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (organization_id) REFERENCES organizations(organization_id) ON DELETE CASCADE,
	FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE RESTRICT,
	INDEX idx_org_id (organization_id),
	INDEX idx_date (activity_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Sample Data
-- Insert sample user
INSERT INTO users (full_name, email, username, password_hash, status) VALUES
('NJ Castañarez', 'nj@logima.com', 'nj_castanarez', '$2a$11$mZvHkVoJZV7R8v8M8pL7..1QvJ7m8p7m8p7m8p7m8p7m', 'Active'),
('Ana Santos', 'ana@logima.com', 'ana_santos', '$2a$11$mZvHkVoJZV7R8v8M8pL7..1QvJ7m8p7m8p7m8p7m8p7m', 'Active'),
('Mark Johnson', 'mark@logima.com', 'mark_johnson', '$2a$11$mZvHkVoJZV7R8v8M8pL7..1QvJ7m8p7m8p7m8p7m8p7m', 'Active');

-- Insert sample organization
INSERT INTO organizations (organization_name, description, team_code, created_by) VALUES
('ICPEP-SE UM Davao', 'Information and Communications Professional Education Program', 'LGM-7X42K', 1);

-- Insert team members
INSERT INTO team_members (organization_id, user_id, role, status) VALUES
(1, 1, 'Administrator', 'Active'),
(1, 2, 'Logistics Officer', 'Active'),
(1, 3, 'Warehouse Staff', 'Active');

-- Insert categories
INSERT INTO categories (organization_id, category_name, description) VALUES
(1, 'Equipment', 'Office and logistics equipment'),
(1, 'Supplies', 'Consumable supplies and materials'),
(1, 'Documents', 'Important documents and records'),
(1, 'Transportation', 'Vehicles and transport equipment');

-- Insert sample inventory items
INSERT INTO inventory (organization_id, category_id, item_name, quantity, unit, unit_price, minimum_stock, location, assigned_person, description, status) VALUES
(1, 2, 'Bond Paper A4', 250, 'Pack', 5.00, 100, 'Storage Room A', 1, 'A4 bond paper for printing', 'Available'),
(1, 1, 'USB Cable', 12, 'Piece', 80.00, 20, 'Equipment Cabinet', 3, 'USB Type-C cables', 'Low Stock'),
(1, 1, 'Mouse', 0, 'Piece', 450.00, 10, 'Equipment Cabinet', 1, 'Wireless mouse', 'Out of Stock'),
(1, 2, 'Printer Ink', 8, 'Bottle', 200.00, 20, 'Storage Room B', 2, 'Black ink cartridge', 'Low Stock'),
(1, 1, 'Monitor Stand', 45, 'Piece', 1200.00, 5, 'Storage Room A', 1, 'Adjustable monitor stand', 'Available');

-- Insert sample tasks
INSERT INTO tasks (organization_id, category_id, task_name, assigned_to, priority, deadline, status, location, description, created_by) VALUES
(1, 1, 'Booth Setup', 1, 'HIGH', DATE_ADD(NOW(), INTERVAL 5 DAY), 'Pending', 'Engineering Building', 'Prepare booth materials and equipment', 1),
(1, 1, 'Equipment Delivery', 3, 'MEDIUM', DATE_ADD(NOW(), INTERVAL 6 DAY), 'In Progress', 'Main Campus', 'Deliver equipment to designated locations', 1),
(1, 1, 'Inventory Audit', 1, 'HIGH', DATE_ADD(NOW(), INTERVAL 10 DAY), 'Pending', 'Storage Room A', 'Complete quarterly inventory audit', 1);
