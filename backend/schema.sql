CREATE DATABASE IF NOT EXISTS tictactoe;
USE tictactoe;

CREATE TABLE IF NOT EXISTS users (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    username      VARCHAR(30)  NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    token         CHAR(64)     NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS games (
    id        INT AUTO_INCREMENT PRIMARY KEY,
    user1_id  INT NOT NULL,
    user2_id  INT NOT NULL,
    status    ENUM('pending', 'accepted', 'in_progress', 'finished') NOT NULL DEFAULT 'pending',
    winner_id INT NULL,
    FOREIGN KEY (user1_id)  REFERENCES users(id),
    FOREIGN KEY (user2_id)  REFERENCES users(id),
    FOREIGN KEY (winner_id) REFERENCES users(id)
);

CREATE TABLE IF NOT EXISTS moves (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    game_id  INT     NOT NULL,
    user_id  INT     NOT NULL,
    move     CHAR(1) NOT NULL,
    position TINYINT NOT NULL,
    UNIQUE (game_id, position),
    FOREIGN KEY (game_id) REFERENCES games(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);
