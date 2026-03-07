CREATE TABLE IF NOT EXISTS agents (
    Id VARCHAR(50) PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Description TEXT,
    Model VARCHAR(100),
    SystemPrompt TEXT,
    Temperature DECIMAL,
    MaxTokens INT,
    CreatedAt TIMESTAMP NOT NULL,
    UpdatedAt TIMESTAMP NOT NULL
);

