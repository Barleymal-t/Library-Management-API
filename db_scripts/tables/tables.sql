-- DROP DATABASE IF EXISTS "LibraryManagement";
-- CREATE DATABASE "LibraryManagement";

\c "LibraryManagement";

-- ======================
-- SCHEMA & EXTENSIONS
-- ======================
CREATE SCHEMA IF NOT EXISTS library;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS pgcrypto;

SET search_path = library, public;

-- ======================
-- ROLES
-- ======================
DROP TABLE IF EXISTS library."Roles" CASCADE;
CREATE TABLE IF NOT EXISTS library."Roles"
(
    "Id"       UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "RoleName" VARCHAR(20) UNIQUE NOT NULL
);

INSERT INTO library."Roles" ("RoleName")
VALUES ('Member'),
       ('Librarian'),
       ('Admin');

-- ======================
-- USERS
-- ======================
DROP TABLE IF EXISTS library."Users" CASCADE;
CREATE TABLE IF NOT EXISTS library."Users"
(
    "Id"                   UUID                        NOT NULL DEFAULT uuid_generate_v4(),
    "Name"                 VARCHAR(255)                NOT NULL,
    "Email"                VARCHAR(255)                NOT NULL,
    "Password"             VARCHAR(255)                NOT NULL,
    "Msisdn"               VARCHAR(20)                 NOT NULL,
    "GhanaCardNumber"      VARCHAR(15)                 NOT NULL,
    "MembershipStartDate"  TIMESTAMP(0) WITH TIME ZONE NOT NULL DEFAULT NOW(),
    "MembershipExpiryDate" TIMESTAMP(0) WITH TIME ZONE NOT NULL,
    "RoleId"               UUID                        NOT NULL,
    "CreatedAt"            TIMESTAMP(0) WITH TIME ZONE NOT NULL DEFAULT NOW(),
    "UpdatedAt"            TIMESTAMP(0) WITH TIME ZONE NOT NULL DEFAULT NOW(),

    PRIMARY KEY ("Id"),

    CONSTRAINT "users_email_unique" UNIQUE ("Email"),
    CONSTRAINT "users_msisdn_unique" UNIQUE ("Msisdn"),
    CONSTRAINT "users_ghanacard_unique" UNIQUE ("GhanaCardNumber"),
    CONSTRAINT "valid_membership_dates" CHECK ("MembershipExpiryDate" >= "MembershipStartDate"),
    CONSTRAINT "users_roleid_fkey" FOREIGN KEY ("RoleId")
        REFERENCES library."Roles" ("Id")
        ON DELETE RESTRICT
        ON UPDATE CASCADE
);

-- ======================
-- PUBLISHERS
-- ======================
DROP TABLE IF EXISTS library."Publishers" CASCADE;
CREATE TABLE IF NOT EXISTS library."Publishers"
(
    "Id"              UUID                     NOT NULL DEFAULT uuid_generate_v4(),
    "Name"            VARCHAR                  NOT NULL,
    "Address"         VARCHAR UNIQUE,
    "Msisdn"          VARCHAR UNIQUE,
    "Email"           VARCHAR UNIQUE,
    "EstablishedDate" TIMESTAMP WITH TIME ZONE NOT NULL,
    PRIMARY KEY ("Id")
);

-- ======================
-- AUTHORS
-- ======================
DROP TABLE IF EXISTS library."Authors" CASCADE;
CREATE TABLE IF NOT EXISTS library."Authors"
(
    "Id"   UUID         NOT NULL DEFAULT uuid_generate_v4(),
    "Name" VARCHAR(255) NOT NULL,
    "Bio"  TEXT         NOT NULL,
    PRIMARY KEY ("Id")
);

-- ======================
-- GENRES
-- ======================
DROP TABLE IF EXISTS library."Genres" CASCADE;
CREATE TABLE IF NOT EXISTS library."Genres"
(
    "Id"   UUID         NOT NULL DEFAULT uuid_generate_v4(),
    "Name" VARCHAR(100) NOT NULL,
    PRIMARY KEY ("Id"),
    CONSTRAINT "genres_name_unique" UNIQUE ("Name")
);
-- ======================
-- BOOK-GENRE RELATION
-- ======================
DROP TABLE IF EXISTS library."BookGenres";
CREATE TABLE IF NOT EXISTS library."BookGenres"
(
    "BookId"  UUID NOT NULL REFERENCES library."Books" ("Id") ON DELETE CASCADE,
    "GenreId" UUID NOT NULL REFERENCES library."Genres" ("Id") ON DELETE CASCADE,
    PRIMARY KEY ("BookId", "GenreId")
);

-- ======================
-- BOOK-AUTHOR RELATION
-- ======================
DROP TABLE IF EXISTS library."BookAuthors";
CREATE TABLE IF NOT EXISTS library."BookAuthors"
(
    "BookId"   UUID NOT NULL REFERENCES library."Books" ("Id") ON DELETE CASCADE,
    "AuthorId" UUID NOT NULL REFERENCES library."Authors" ("Id") ON DELETE CASCADE,
    PRIMARY KEY ("BookId", "AuthorId")
);

-- ======================
-- BOOKS
-- ======================
DROP TABLE IF EXISTS library."Books" CASCADE;
CREATE TABLE IF NOT EXISTS library."Books"
(
    "Id"              UUID         NOT NULL DEFAULT uuid_generate_v4(),
    "Title"           VARCHAR(255) NOT NULL,
    "Isbn"            VARCHAR(20)  NOT NULL UNIQUE,
    "PublishedYear"   DATE         NOT NULL,
    "CopiesAvailable" SMALLINT     NOT NULL,
    "Summary"         TEXT         NOT NULL,
    "PublisherId"     UUID         NOT NULL,
    PRIMARY KEY ("Id"),
    FOREIGN KEY ("PublisherId") REFERENCES library."Publishers" ("Id")
);


-- ======================
-- BORROW RECORDS
-- ======================
DROP TABLE IF EXISTS library."BorrowRecord";
CREATE TABLE IF NOT EXISTS library."BorrowRecord"
(
    "Id"           UUID                     NOT NULL DEFAULT uuid_generate_v4(),
    "MemberId"     UUID                     NOT NULL,
    "BookId"       UUID                     NOT NULL,
    "BorrowDate"   TIMESTAMP WITH TIME ZONE NOT NULL,
    "DueDate"      TIMESTAMP WITH TIME ZONE NOT NULL,
    "DateReturned" TIMESTAMP WITH TIME ZONE NULL,
    PRIMARY KEY ("Id"),
    CONSTRAINT "borrowrecord_bookid_foreign" FOREIGN KEY ("BookId") REFERENCES library."Books" ("Id"),
    CONSTRAINT "borrowrecord_memberid_foreign" FOREIGN KEY ("MemberId") REFERENCES library."Users" ("Id")
);

-- ======================
-- INSERT SEED DATA
-- ======================

INSERT INTO library."Genres" ("Name")
VALUES ('Fiction'),
       ('Drama'),
       ('History');

INSERT INTO library."Authors" ("Name", "Bio")
VALUES ('Chinua Achebe', 'Nigerian novelist, poet, professor, and critic.'),
       ('Ama Ata Aidoo', 'Ghanaian author, poet, playwright, and academic.'),
       ('Ngugi wa Thiong''o', 'Kenyan writer and academic.');

-- Insert Publishers first so Books can reference them
INSERT INTO library."Publishers" ("Name", "Address", "Msisdn", "Email", "EstablishedDate")
VALUES ('Ghana Publishing Company Ltd.', 'Opposite Accra City Hotel, Barnes Road, Accra', '+233 30 266 4338',
        'info@ghanapublishing.com', '2025-09-23 08:55:00+00:00'),
       ('Aki-Ola Publications Co. Ltd.', 'Nmai Dzorn Near Police Station, Accra', '+233 30 251 9031',
        'info@akiolapublications.com', '2025-09-23 08:55:00+00:00'),
       ('Winmat Publishers Ltd.', 'Accra, Ghana', '+233 30 222 1234', 'contact@winmatpublishers.com',
        '2025-09-23 08:55:00+00:00'),
       ('Adwinsa Publications (Gh) Ltd.', 'Sun City, Agbogba, Accra', '+233 24 236 6537',
        'info@adwinsapublications.com', '2025-09-23 08:55:00+00:00'),
       ('Sub-Saharan Publishers', 'P.O. Box 3580, Accra, Ghana', '+233 30 277 6490', 'subsaharan@africaonline.com.gh',
        '2025-09-23 08:55:00+00:00'),
       ('Hetura Books Company Ltd.', '18 Spintex Road, Accra', '+233 30 700 1724', 'info@heturabooks.com',
        '2025-09-23 08:55:00+00:00'),
       ('Buabeng Communications', '6th Busia Link, Odorkor, Accra', '+233 30 290 7201', 'support@buabengbooks.com',
        '2025-09-23 08:55:00+00:00'),
       ('Adaex Educational Publications Ltd.', 'Off Accra-Winneba Road, Abossey Okai, Accra', '+233 20 774 2184',
        'info.adaexpub@gmail.com', '2025-09-23 08:55:00+00:00'),
       ('Methodist Book Depot Ltd.', 'Opp. Adehyeman Gardens, Kumasi', '+233 32 202 9604', 'sales@methodistbooks.org',
        '2025-09-23 08:55:00+00:00'),
       ('AkooBooks Audio', '33 Modjabeng Dowuona Link, Accra', '+233 24 123 4567', 'info@akoobooks.com',
        '2025-09-23 08:55:00+00:00');

-- Example Books
INSERT INTO library."Books"
("Title", "Isbn", "PublishedYear", "CopiesAvailable", "PublisherId", "Summary")
VALUES ('Things Fall Apart', '9780385474542', '1958-01-01', 5,
        (SELECT "Id" FROM library."Publishers" LIMIT 1),
        'A powerful novel by Chinua Achebe...'),

       ('Changes: A Love Story', '9780435913604', '1991-01-01', 3,
        (SELECT "Id" FROM library."Publishers" LIMIT 1),
        'Ama Ata Aidoo’s novel centers on Esi Sekyi...'),

       ('Petals of Blood', '9780141187020', '1977-01-01', 4,
        (SELECT "Id" FROM library."Publishers" LIMIT 1),
        'Ngũgĩ wa Thiong’o’s postcolonial critique...');

-- Book-Author linking
INSERT INTO library."BookAuthors" ("BookId", "AuthorId")
SELECT b."Id", a."Id"
FROM library."Books" b,
     library."Authors" a
WHERE b."Title" = 'Things Fall Apart'
  AND a."Name" = 'Chinua Achebe'
UNION ALL
SELECT b."Id", a."Id"
FROM library."Books" b,
     library."Authors" a
WHERE b."Title" = 'Changes: A Love Story'
  AND a."Name" = 'Ama Ata Aidoo'
UNION ALL
SELECT b."Id", a."Id"
FROM library."Books" b,
     library."Authors" a
WHERE b."Title" = 'Petals of Blood'
  AND a."Name" = 'Ngugi wa Thiong''o';

-- Book-Genre linking
INSERT INTO library."BookGenres" ("BookId", "GenreId")
SELECT b."Id", g."Id"
FROM library."Books" b,
     library."Genres" g
WHERE b."Title" = 'Things Fall Apart'
  AND g."Name" IN ('Fiction', 'History')
UNION ALL
SELECT b."Id", g."Id"
FROM library."Books" b,
     library."Genres" g
WHERE b."Title" = 'Changes: A Love Story'
  AND g."Name" = 'Drama'
UNION ALL
SELECT b."Id", g."Id"
FROM library."Books" b,
     library."Genres" g
WHERE b."Title" = 'Petals of Blood'
  AND g."Name" IN ('Fiction', 'History');

-- Users
INSERT INTO library."Users" ("Name", "Email", "Password", "Msisdn", "GhanaCardNumber",
                             "MembershipStartDate", "MembershipExpiryDate", "RoleId", "CreatedAt", "UpdatedAt")
VALUES ('Ama Mensah',
        'ama.mensah@example.com',
        crypt('amaSecure!2025', gen_salt('bf')),
        '233501111111',
        'GHA-9876543210',
        NOW(), NOW() + INTERVAL '1 year',
        (SELECT "Id" FROM library."Roles" WHERE "RoleName" = 'Member'),
        NOW(), NOW()),
       ('Admin',
        'admin@library.com',
        crypt('password@1234', gen_salt('bf')),
        '233501234567',
        'GHA-123456789-0',
        NOW(), NOW() + INTERVAL '1 year',
        (SELECT "Id" FROM library."Roles" WHERE "RoleName" = 'Admin'),
        NOW(), NOW()),
       ('Kwame Boateng',
        'kwame.boateng@example.com',
        crypt('kwamePass#2025', gen_salt('bf')),
        '233502222222',
        'GHA-1122334455',
        NOW(),
        NOW() + INTERVAL '1 year',
        (SELECT "Id" FROM library."Roles" WHERE "RoleName" = 'Member'),
        NOW(),
        NOW()),
       ('Efua Owusu',
        'efua.owusu@example.com',
        crypt('efuaStrong$2025', gen_salt('bf')),
        '233503333333',
        'GHA-5566778899',
        NOW(),
        NOW() + INTERVAL '1 year',
        (SELECT "Id" FROM library."Roles" WHERE "RoleName" = 'Member'),
        NOW(),
        NOW());
