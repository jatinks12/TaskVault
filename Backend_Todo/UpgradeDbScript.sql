--Developer: Jatin Kumar Sharma , Updated Date : 10-Dec-2026
--UpgradeScript always run if any update in database 

DO $$ 
BEGIN 
IF NOT EXISTS (SELECT * FROM information_schema.tables WHERE table_name = 'db_version')
THEN 
    CREATE TABLE db_version(version INT);
    INSERT INTO db_version VALUES(1);
END IF;
END $$;

DO $$ 
BEGIN 
IF (SELECT COUNT(*) FROM db_version WHERE version = 1 )>0
THEN 
    UPDATE db_version SET version = 2; 

    ALTER TABLE users ADD COLUMN IF NOT EXISTS "created_by" BIGINT;

    ALTER TABLE users ADD COLUMN IF NOT EXISTS "updated_by" BIGINT;
END IF; 

END $$;

Do $$
BEGIN 
IF (SELECT COUNT(*) FROM db_version WHERE version = 2) >0
THEN 
    UPDATE db_version SET VERSION = 3;
    ALTER TABLE users ADD COLUMN IF NOT EXISTS "token_version" BIGINT NOT NULL DEFAULT 0;
END IF;
END $$;
