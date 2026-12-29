--Developer: Jatin Kumar Sharma, Created Date:17-Dec-2026

CREATE TABLE IF NOT EXISTS db_version (
  version INT NOT NULL
);


INSERT INTO db_version (version) SELECT 3 WHERE to_regclass('users') IS NULL 
    AND NOT EXISTS (SELECT 1 FROM db_version); 

--TABLE-users: All users list
CREATE TABLE IF NOT EXISTS users (
  id BIGSERIAL PRIMARY KEY,
  name VARCHAR(256) NOT NULL,
  email VARCHAR(256) UNIQUE NOT NULL,
  password VARCHAR(256) NOT NULL,
  user_type SMALLINT NOT NULL DEFAULT 2,
  token_version BIGINT  NOT NULL DEFAULT 0,
  created_date TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
  updated_date TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
  created_by BIGINT , 
  updated_by BIGINT 
);

INSERT INTO users (name, email, password,user_type , created_date , updated_date)
VALUES ('Administrator', 'admin@gmail.com', '$2a$11$VUvgaUo8FKtXQEvsSr16muAYMfH.ylirS/yTVGXLxzGjLePRHu1Xu',0 , current_timestamp , current_timestamp) ON CONFLICT (email) DO NOTHING;

CREATE TABLE IF NOT EXISTS todos (
  id BIGSERIAL PRIMARY KEY,
  user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  title VARCHAR(256) DEFAULT '',
  description VARCHAR(256) DEFAULT '',
  created_date TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
  updated_date TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_todos_user_id ON todos(user_id);
