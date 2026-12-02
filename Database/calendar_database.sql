-- Personal Calendar with Meeting Coordinator System
-- DB script: creates the five tables from the ER diagram and adds test data.

USE csc340_db;

DROP TABLE IF EXISTS ELI_EAIN_meeting_participants;
DROP TABLE IF EXISTS ELI_EAIN_meetings;
DROP TABLE IF EXISTS ELI_EAIN_events;
DROP TABLE IF EXISTS ELI_EAIN_calendars;
DROP TABLE IF EXISTS ELI_EAIN_users;

CREATE TABLE ELI_EAIN_users (
    user_id         INT AUTO_INCREMENT PRIMARY KEY,
    username        VARCHAR(50)  NOT NULL UNIQUE,
    password_hash   VARCHAR(255) NOT NULL,
    name            VARCHAR(100) NOT NULL,
    email           VARCHAR(100) NOT NULL UNIQUE,
    role            VARCHAR(10)  NOT NULL DEFAULT 'EMPLOYEE',
    department      VARCHAR(100) NULL,
    managed_team_id INT NULL,
    CHECK (role IN ('EMPLOYEE', 'MANAGER'))
) ENGINE=InnoDB;

CREATE TABLE ELI_EAIN_calendars (
    calendar_id  INT AUTO_INCREMENT PRIMARY KEY,
    owner_id     INT NOT NULL UNIQUE,
    last_updated DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (owner_id) REFERENCES ELI_EAIN_users(user_id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE ELI_EAIN_events (
    event_id    INT AUTO_INCREMENT PRIMARY KEY,
    calendar_id INT NOT NULL,
    title       VARCHAR(100) NOT NULL,
    event_date  DATE NOT NULL,
    start_time  TIME NOT NULL,
    end_time    TIME NOT NULL,
    description TEXT NULL,
    FOREIGN KEY (calendar_id) REFERENCES ELI_EAIN_calendars(calendar_id) ON DELETE CASCADE,
    CHECK (end_time > start_time),
    CHECK (MINUTE(start_time) % 15 = 0 AND SECOND(start_time) = 0 AND MINUTE(end_time) % 15 = 0 AND SECOND(end_time) = 0),
    INDEX idx_events_calendar_date (calendar_id, event_date)
) ENGINE=InnoDB;

CREATE TABLE ELI_EAIN_meetings (
    event_id           INT PRIMARY KEY,
    creator_manager_id INT NOT NULL,
    duration           INT NOT NULL,
    FOREIGN KEY (event_id) REFERENCES ELI_EAIN_events(event_id) ON DELETE CASCADE,
    FOREIGN KEY (creator_manager_id) REFERENCES ELI_EAIN_users(user_id) ON DELETE RESTRICT,
    CHECK (duration > 0)
) ENGINE=InnoDB;

CREATE TABLE ELI_EAIN_meeting_participants (
    meeting_id INT NOT NULL,
    user_id    INT NOT NULL,
    PRIMARY KEY (meeting_id, user_id),
    FOREIGN KEY (meeting_id) REFERENCES ELI_EAIN_meetings(event_id) ON DELETE CASCADE,
    FOREIGN KEY (user_id) REFERENCES ELI_EAIN_users(user_id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Test data. Every test user has the password: password123
-- (the program compares SHA2(password, 256) with password_hash)
INSERT INTO ELI_EAIN_users (user_id, username, password_hash, name, email, role, department, managed_team_id) VALUES
(1, 'alice', SHA2('password123', 256), 'Alice Adams', 'alice@example.com', 'EMPLOYEE', 'Marketing', NULL),
(2, 'bob',   SHA2('password123', 256), 'Bob Brown',   'bob@example.com',   'EMPLOYEE', 'Sales',     NULL),
(3, 'carol', SHA2('password123', 256), 'Carol Clark', 'carol@example.com', 'MANAGER',  'Marketing', 1),
(4, 'dave',  SHA2('password123', 256), 'Dave Davis',  'dave@example.com',  'MANAGER',  'Sales',     2);

-- every user owns exactly one calendar
INSERT INTO ELI_EAIN_calendars (calendar_id, owner_id) VALUES (1, 1), (2, 2), (3, 3), (4, 4);

-- personal events (dates are relative to today so they always show in the current month)
INSERT INTO ELI_EAIN_events (event_id, calendar_id, title, event_date, start_time, end_time, description) VALUES
(1, 1, 'Lunch with Bob', CURDATE(), '12:00:00', '13:00:00', 'Casual lunch'),
(2, 2, 'Dentist',        DATE_ADD(CURDATE(), INTERVAL 2 DAY), '15:00:00', '16:00:00', 'Checkup'),
(3, 1, 'Project work',   DATE_ADD(CURDATE(), INTERVAL 3 DAY), '09:00:00', '11:30:00', 'Finish the report');

-- a meeting created by Carol (manager) with Alice, Bob and Dave attending
INSERT INTO ELI_EAIN_events (event_id, calendar_id, title, event_date, start_time, end_time, description) VALUES
(4, 3, 'Team Meeting', DATE_ADD(CURDATE(), INTERVAL 1 DAY), '10:00:00', '11:00:00', 'Weekly team meeting');
INSERT INTO ELI_EAIN_meetings (event_id, creator_manager_id, duration) VALUES
(4, 3, 60);
INSERT INTO ELI_EAIN_meeting_participants (meeting_id, user_id) VALUES (4, 1), (4, 2), (4, 4);
