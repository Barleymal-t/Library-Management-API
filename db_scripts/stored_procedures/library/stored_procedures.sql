DROP FUNCTION IF EXISTS library."GetAllBooks"(JSON);
CREATE OR REPLACE FUNCTION library."GetAllBooks"(
    _filter JSON
)
    RETURNS TABLE
            (
                "Total" BIGINT,
                "Data"  JSONB
            )
    LANGUAGE plpgsql
AS
$$
DECLARE
    _keyword   VARCHAR;
    _limit     SMALLINT;
    _offset    SMALLINT;
    _is_export BOOLEAN := FALSE;
BEGIN
    _keyword := _filter -> 'Query' ->> 'Keyword';

    IF (_filter ->> 'Limit')::SMALLINT >= 0 THEN
        _limit := COALESCE((_filter ->> 'Limit')::SMALLINT, 20);
        _offset := COALESCE((_filter ->> 'Offset')::SMALLINT, 0);
    ELSE
        _is_export := TRUE;
    END IF;

    RETURN QUERY
        WITH _books AS (SELECT b."Id",
                               b."Title",
                               b."Isbn",
                               b."Summary",
                               b."CopiesAvailable",
                               b."PublishedYear"
                        FROM library."Books" b
                        WHERE b."CopiesAvailable" > 0),
             _filtered_books AS (SELECT *
                                 FROM _books
                                 WHERE (
                                           CASE
                                               WHEN _keyword IS NOT NULL AND _keyword <> '' THEN
                                                   LOWER("Title") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                               ELSE TRUE
                                               END
                                           )),
             _paginated_books AS (SELECT *
                                  FROM _filtered_books
                                  LIMIT (CASE WHEN _is_export != TRUE THEN _limit END) OFFSET (CASE WHEN _is_export != TRUE THEN _offset END)),
             _books_with_authors_genres AS (SELECT pb.*,
                                                   json_agg(json_build_object(
                                                           'Id', a."Id",
                                                           'Name', a."Name",
                                                           'Bio', a."Bio"
                                                            )) AS "Authors",
                                                   json_agg(json_build_object(
                                                           'Id', g."Id",
                                                           'Name', g."Name"
                                                            )) AS "Genres"
                                            FROM _paginated_books pb
                                                     JOIN library."BookAuthors" ba ON pb."Id" = ba."BookId"
                                                     JOIN library."Authors" a ON ba."AuthorId" = a."Id"
                                                     JOIN library."BookGenres" bg ON pb."Id" = bg."BookId"
                                                     JOIN library."Genres" g ON bg."GenreId" = g."Id"
                                            GROUP BY pb."Id", pb."Title", pb."Isbn", pb."Summary", pb."CopiesAvailable",
                                                     pb."PublishedYear")

        SELECT (SELECT COUNT(*) FROM _filtered_books),
               (SELECT jsonb_agg(
                               to_jsonb(bwag) ||
                               jsonb_build_object(
                                       'Authors', bwag."Authors",
                                       'Genres', bwag."Genres"
                               )
                       )
                FROM _books_with_authors_genres bwag);

END;
$$;



DROP FUNCTION IF EXISTS library."GetBookById"(UUID);
CREATE OR REPLACE FUNCTION library."GetBookById"(
    _book_id UUID
)
    RETURNS TABLE
            (
                "Id"              UUID,
                "Title"           VARCHAR,
                "Isbn"            VARCHAR,
                "Summary"         TEXT,
                "CopiesAvailable" SMALLINT,
                "PublishedYear"   DATE,
                "Publisher"       JSONB,
                "Authors"         JSONB,
                "Genres"          JSONB,
                "Borrowers"       JSONB
            )
    LANGUAGE plpgsql
AS
$$
BEGIN
    RETURN QUERY
        SELECT b."Id",
               b."Title",
               b."Isbn",
               b."Summary",
               b."CopiesAvailable",
               b."PublishedYear",
               (SELECT jsonb_build_object(
                               'id', p."Id",
                               'name', p."Name",
                               'address', p."Address",
                               'msisdn', p."Msisdn",
                               'email', p."Email",
                               'establishedDate', p."EstablishedDate"
                       )
                FROM library."Publishers" p
                WHERE p."Id" = b."PublisherId")            AS "Publisher",
               COALESCE((SELECT jsonb_agg(json_build_object(
                       'Id', a."Id",
                       'Name', a."Name",
                       'Bio', a."Bio"
                                          ))
                         FROM library."BookAuthors" ba
                                  JOIN library."Authors" a ON ba."AuthorId" = a."Id"
                         WHERE ba."BookId" = b."Id"))      AS "Authors",
               COALESCE((SELECT jsonb_agg(json_build_object(
                       'Id', g."Id",
                       'Name', g."Name"
                                          ))
                         FROM library."BookGenres" bg
                                  JOIN library."Genres" g ON bg."GenreId" = g."Id"
                         WHERE bg."BookId" = b."Id"))      AS "Genres",
               COALESCE((SELECT jsonb_agg(json_build_object(
                       'Id', br."Id",
                       'Name', br."Name",
                       'Email', br."Email",
                       'Msisdn', br."Msisdn",
                       'MembershipStartDate', br."MembershipStartDate",
                       'MembershipExpiryDate', br."MembershipExpiryDate",
                       'GhanaCardNumber', br."GhanaCardNumber",
                       'BorrowDate', bb."BorrowDate",
                       'DueDate', bb."DueDate"
                                          ))
                         FROM library."BorrowRecord" bb
                                  JOIN library."Users" br ON bb."MemberId" = br."Id"
                         WHERE bb."BookId" = b."Id"
                           AND bb."DateReturned" IS NULL)) AS "Borrowers"
        FROM library."Books" b
        WHERE b."Id" = _book_id;
END;
$$;

DROP FUNCTION IF EXISTS library."AddBook"(
    VARCHAR,
    VARCHAR,
    TEXT,
    UUID,
    DATE,
    SMALLINT,
    UUID[],
    UUID[]
);
CREATE OR REPLACE FUNCTION library."AddBook"(
    _title VARCHAR,
    _isbn VARCHAR,
    _summary TEXT,
    _publisher_id UUID,
    _published_year DATE,
    _copies_available SMALLINT,
    _author_ids UUID[],
    _genre_ids UUID[]
) RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
DECLARE
    _book_id UUID := uuid_generate_v4();
BEGIN
    -- Insert book
    INSERT INTO library."Books"("Id", "Title", "Isbn", "PublisherId", "PublishedYear", "CopiesAvailable", "Summary")
    VALUES (_book_id, _title, _isbn, _publisher_id, _published_year, _copies_available, _summary);

    -- Link authors
    INSERT INTO library."BookAuthors"("BookId", "AuthorId")
    SELECT _book_id, unnest(_author_ids);

    -- Link genres
    INSERT INTO library."BookGenres"("BookId", "GenreId")
    SELECT _book_id, unnest(_genre_ids);

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error adding book: ' || SQLERRM;
END;
$$;


DROP FUNCTION IF EXISTS library."UpdateBook"(
    UUID,
    VARCHAR,
    VARCHAR,
    TEXT,
    UUID,
    DATE,
    SMALLINT,
    UUID[],
    UUID[]
);
CREATE OR REPLACE FUNCTION library."UpdateBook"(
    _book_id UUID,
    _title VARCHAR,
    _isbn VARCHAR,
    _summary TEXT,
    _publisher_id UUID,
    _published_year DATE,
    _copies_available SMALLINT,
    _author_ids UUID[],
    _genre_ids UUID[]
) RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
DECLARE
    _book_exists BOOLEAN;
BEGIN
    -- Check if the book exists
    SELECT EXISTS (SELECT 1
                   FROM library."Books"
                   WHERE "Id" = _book_id)
    INTO _book_exists;

    IF NOT _book_exists THEN
        RETURN 'Book not found with ID: ' || _book_id;
    END IF;

    -- Update book info
    UPDATE library."Books"
    SET "Title"           = _title,
        "Isbn"            = _isbn,
        "Summary"         =_summary,
        "PublisherId"     = _publisher_id,
        "PublishedYear"   = _published_year,
        "CopiesAvailable" = _copies_available
    WHERE "Id" = _book_id;

    -- Reset authors
    DELETE FROM library."BookAuthors" WHERE "BookId" = _book_id;
    INSERT INTO library."BookAuthors"("BookId", "AuthorId")
    SELECT _book_id, unnest(_author_ids);

    -- Reset genres
    DELETE FROM library."BookGenres" WHERE "BookId" = _book_id;
    INSERT INTO library."BookGenres"("BookId", "GenreId")
    SELECT _book_id, unnest(_genre_ids);

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error updating book: ' || SQLERRM;
END;
$$;


DROP FUNCTION IF EXISTS library."DeleteBook"(UUID);
CREATE OR REPLACE FUNCTION library."DeleteBook"(
    _book_id UUID
)
    RETURNS VOID
    LANGUAGE plpgsql
AS
$$
BEGIN
    --Sort of soft delete
--     UPDATE library."Books"
--     SET "CopiesAvailable" = 0
--     WHERE "Id" = _book_id;

    DELETE FROM library."BookAuthors" WHERE "BookId" = _book_id;
    DELETE FROM library."BookGenres" WHERE "BookId" = _book_id;

    -- Delete the book itself
    DELETE FROM library."Books" WHERE "Id" = _book_id;

END;
$$;


DROP FUNCTION IF EXISTS library."GetAllMembers"(JSON);
CREATE OR REPLACE FUNCTION library."GetAllMembers"(
    _filter JSON
)
    RETURNS TABLE
            (
                "Total" BIGINT,
                "Data"  JSONB
            )
    LANGUAGE plpgsql
AS
$$
DECLARE
    _keyword   VARCHAR;
    _limit     SMALLINT;
    _offset    SMALLINT;
    _is_export BOOLEAN := FALSE;
BEGIN
    _keyword := _filter -> 'Query' ->> 'Keyword';

    IF (_filter ->> 'Limit')::SMALLINT >= 0 THEN
        _limit := COALESCE((_filter ->> 'Limit')::SMALLINT, 20);
        _offset := COALESCE((_filter ->> 'Offset')::SMALLINT, 0);
    ELSE
        _is_export := TRUE;
    END IF;

    RETURN QUERY
        WITH _members AS (SELECT u."Id",
                                 u."Name",
                                 u."Email",
                                 u."Msisdn",
                                 u."MembershipStartDate",
                                 u."MembershipExpiryDate",
                                 u."GhanaCardNumber",
                                 u."CreatedAt",
                                 u."UpdatedAt"
                          FROM library."Users" u
                                   JOIN library."Roles" r ON u."RoleId" = r."Id"
                          WHERE r."RoleName" = 'Member'),
             _filtered_members AS (SELECT *
                                   FROM _members
                                   WHERE (
                                             CASE
                                                 WHEN _keyword IS NOT NULL AND _keyword <> '' THEN
                                                     LOWER("Name") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                         OR LOWER("Email") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                 ELSE TRUE
                                                 END
                                             )),
             _paginated_members AS (SELECT *
                                    FROM _filtered_members
                                    LIMIT (CASE WHEN _is_export != TRUE THEN _limit END) OFFSET (CASE WHEN _is_export != TRUE THEN _offset END))

        SELECT (SELECT COUNT(*) FROM _filtered_members),
               (SELECT jsonb_agg(to_jsonb(pm)) FROM _paginated_members pm);
END;
$$;

DROP FUNCTION IF EXISTS library."GetMemberById"(UUID);

CREATE OR REPLACE FUNCTION library."GetMemberById"(_member_id UUID)
    RETURNS TABLE
            (
                "Id"                   UUID,
                "Name"                 VARCHAR,
                "Email"                VARCHAR,
                "Msisdn"               VARCHAR,
                "MembershipStartDate"  TIMESTAMP WITH TIME ZONE,
                "MembershipExpiryDate" TIMESTAMP WITH TIME ZONE,
                "GhanaCardNumber"      VARCHAR,
                "CreatedAt"            TIMESTAMP WITH TIME ZONE,
                "UpdatedAt"            TIMESTAMP WITH TIME ZONE,
                "BookId"               UUID,
                "Title"                VARCHAR,
                "Isbn"                 VARCHAR,
                "BorrowDate"           TIMESTAMP WITH TIME ZONE,
                "DueDate"              TIMESTAMP WITH TIME ZONE
            )
    LANGUAGE plpgsql
AS
$$
BEGIN
    RETURN QUERY
        SELECT u."Id",
               u."Name",
               u."Email",
               u."Msisdn",
               u."MembershipStartDate",
               u."MembershipExpiryDate",
               u."GhanaCardNumber",
               u."CreatedAt",
               u."UpdatedAt",
               b."Id" AS "BookId",
               b."Title",
               b."Isbn",
               br."BorrowDate",
               br."DueDate"
        FROM library."Users" u
                 JOIN library."Roles" r ON u."RoleId" = r."Id"
                 LEFT JOIN library."BorrowRecord" br ON u."Id" = br."MemberId"
                 LEFT JOIN library."Books" b ON br."BookId" = b."Id"
        WHERE u."Id" = _member_id
          AND r."RoleName" = 'Member'
          AND br."DateReturned" IS NULL;
END;
$$;


DROP FUNCTION IF EXISTS library."AddUser"(
    VARCHAR, VARCHAR, VARCHAR, TIMESTAMP, TIMESTAMP, VARCHAR, UUID, VARCHAR
);

CREATE OR REPLACE FUNCTION library."AddUser"(
    _name VARCHAR,
    _email VARCHAR,
    _msisdn VARCHAR,
    _membership_start TIMESTAMP WITH TIME ZONE,
    _membership_expiry TIMESTAMP WITH TIME ZONE,
    _ghana_card_number VARCHAR,
    _password VARCHAR,
    _role_id UUID DEFAULT NULL
)
    RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
DECLARE
    new_member_id    UUID := uuid_generate_v4();
    resolved_role_id UUID;
    existing_count   INT;
BEGIN
    -- Check for existing email or msisdn
    SELECT COUNT(*)
    INTO existing_count
    FROM library."Users"
    WHERE LOWER("Email") = LOWER(_email)
       OR "Msisdn" = _msisdn;

    IF existing_count > 0 THEN
        RETURN 'Error: A user with this email or phone number already exists.';
    END IF;

    -- Resolve role
    IF _role_id IS NOT NULL THEN
        resolved_role_id := _role_id;
    ELSE
        SELECT "Id"
        INTO resolved_role_id
        FROM library."Roles"
        WHERE "RoleName" = 'Member'
        LIMIT 1;

        IF resolved_role_id IS NULL THEN
            RETURN 'Error: Default Member role not found.';
        END IF;
    END IF;

    -- Insert new user with hashed password
    INSERT INTO library."Users" ("Id", "Name", "Email", "Msisdn",
                                 "MembershipStartDate", "MembershipExpiryDate", "GhanaCardNumber",
                                 "RoleId", "Password", "CreatedAt", "UpdatedAt")
    VALUES (new_member_id, _name, _email, _msisdn,
            _membership_start, _membership_expiry, _ghana_card_number,
            resolved_role_id, crypt(_password, gen_salt('bf')),
            CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error during signup: ' || SQLERRM;
END;
$$;

DROP FUNCTION IF EXISTS library."UpdateMember"(
    UUID, VARCHAR, VARCHAR, VARCHAR, TIMESTAMP, TIMESTAMP, VARCHAR, UUID
);

CREATE OR REPLACE FUNCTION library."UpdateMember"(
    _id UUID,
    _name VARCHAR,
    _email VARCHAR,
    _msisdn VARCHAR,
    _membership_start TIMESTAMP WITH TIME ZONE,
    _membership_expiry TIMESTAMP WITH TIME ZONE,
    _ghana_card_number VARCHAR,
    _role_id UUID DEFAULT NULL
)
    RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
BEGIN
    UPDATE library."Users"
    SET "Name"                 = _name,
        "Email"                = _email,
        "Msisdn"               = _msisdn,
        "MembershipStartDate"  = _membership_start,
        "MembershipExpiryDate" = _membership_expiry,
        "GhanaCardNumber"      = _ghana_card_number,
        "UpdatedAt"            = CURRENT_TIMESTAMP,
        "RoleId"               = COALESCE(_role_id, "RoleId") -- Only update if provided
    WHERE "Id" = _id;

    IF NOT FOUND THEN
        RETURN 'No member found with the given ID.';
    END IF;

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error updating member: ' || SQLERRM;
END;
$$;

DROP FUNCTION IF EXISTS library."GetUser"(VARCHAR, VARCHAR);
CREATE OR REPLACE FUNCTION library."GetUser"(
    reqEmail VARCHAR,
    reqPassword VARCHAR
)
    RETURNS TABLE
            (
                "Id"                   UUID,
                "Name"                 VARCHAR,
                "Email"                VARCHAR,
                "Msisdn"               VARCHAR,
                "GhanaCardNumber"      VARCHAR,
                "MembershipStartDate"  TIMESTAMP WITH TIME ZONE,
                "MembershipExpiryDate" TIMESTAMP WITH TIME ZONE,
                "Role"                 VARCHAR,
                "CreatedAt"            TIMESTAMP WITH TIME ZONE,
                "UpdatedAt"            TIMESTAMP WITH TIME ZONE
            )
AS
$$
BEGIN
    RETURN QUERY
        SELECT u."Id",
               u."Name",
               u."Email",
               u."Msisdn",
               u."GhanaCardNumber",
               u."MembershipStartDate",
               u."MembershipExpiryDate",
               r."RoleName",
               u."CreatedAt",
               u."UpdatedAt"
        FROM library."Users" u
                 JOIN library."Roles" r ON u."RoleId" = r."Id"
        WHERE u."Email" = reqEmail
          AND u."Password" = crypt(reqPassword, u."Password");
END;
$$ LANGUAGE plpgsql;



DROP FUNCTION IF EXISTS library."DeleteMember"(UUID);
CREATE OR REPLACE FUNCTION library."DeleteMember"(
    _member_id UUID
)
    RETURNS VOID
    LANGUAGE plpgsql
AS
$$
BEGIN

    DELETE FROM library."BorrowRecord" WHERE "MemberId" = _member_id;

    DELETE FROM library."Users" WHERE "Id" = _member_id;

END;
$$;

DROP FUNCTION IF EXISTS library."AddBorrowRecord"(UUID,
                                                  UUID,
                                                  TIMESTAMP WITH TIME ZONE,
                                                  TIMESTAMP WITH TIME ZONE
);
CREATE OR REPLACE FUNCTION library."AddBorrowRecord"(
    _member_id UUID,
    _book_id UUID,
    _borrow_date TIMESTAMP WITH TIME ZONE,
    _due_date TIMESTAMP WITH TIME ZONE
) RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
DECLARE
    _copies_available  SMALLINT;
    _membership_expiry TIMESTAMP WITH TIME ZONE;
    _already_borrowed  BOOLEAN;
BEGIN
    -- Check if the book exists and has available copies
    SELECT "CopiesAvailable"
    INTO _copies_available
    FROM library."Books"
    WHERE "Id" = _book_id;

    IF NOT FOUND THEN
        RETURN 'Book not found';
    END IF;

    IF _copies_available <= 0 THEN
        RETURN 'No copies available for borrowing';
    END IF;

    -- Check if the member exists and has a valid membership
    SELECT "MembershipExpiryDate"
    INTO _membership_expiry
    FROM library."Users"
    WHERE "Id" = _member_id;

    IF NOT FOUND THEN
        RETURN 'Member not found';
    END IF;

    IF _membership_expiry < CURRENT_TIMESTAMP THEN
        RETURN 'Membership has expired';
    END IF;

    -- Check if the member has already borrowed the book and not yet returned it
    SELECT EXISTS (SELECT 1
                   FROM library."BorrowRecord"
                   WHERE "MemberId" = _member_id
                     AND "BookId" = _book_id
                     AND "DateReturned" IS NULL)
    INTO _already_borrowed;

    IF _already_borrowed THEN
        RETURN 'Member has already borrowed this book';
    END IF;

    -- Insert borrow record
    INSERT INTO library."BorrowRecord" ("MemberId", "BookId", "BorrowDate", "DueDate")
    VALUES (_member_id, _book_id, _borrow_date, _due_date);

    -- Update book copies
    UPDATE library."Books"
    SET "CopiesAvailable" = "CopiesAvailable" - 1
    WHERE "Id" = _book_id;

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error borrowing book: ' || SQLERRM;
END;
$$;


DROP FUNCTION IF EXISTS library."UpdateBorrowRequest"(UUID, TIMESTAMP WITH TIME ZONE);
CREATE OR REPLACE FUNCTION library."UpdateBorrowRequest"(
    _borrow_id UUID,
    _return_date TIMESTAMP WITH TIME ZONE
) RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
DECLARE
    _book_id       UUID;
    _date_returned TIMESTAMP WITH TIME ZONE;
BEGIN
    -- Check if the borrow record exists
    SELECT "BookId", "DateReturned"
    INTO _book_id, _date_returned
    FROM library."BorrowRecord"
    WHERE "Id" = _borrow_id;

    IF NOT FOUND THEN
        RETURN 'Borrow record not found';
    END IF;

    -- Check if the book has already been returned
    IF _date_returned IS NOT NULL THEN
        RETURN 'Book has already been returned';
    END IF;

    -- Update the borrow record with the return date
    UPDATE library."BorrowRecord"
    SET "DateReturned" = _return_date
    WHERE "Id" = _borrow_id;

    -- Increment the available copies of the book
    UPDATE library."Books"
    SET "CopiesAvailable" = "CopiesAvailable" + 1
    WHERE "Id" = _book_id;

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error updating borrow record: ' || SQLERRM;
END;
$$;

DROP FUNCTION IF EXISTS library."GetAllBorrowRecords"(JSON);
CREATE OR REPLACE FUNCTION library."GetAllBorrowRecords"(
    _filter JSON
)
    RETURNS TABLE
            (
                "Total" BIGINT,
                "Data"  JSONB
            )
    LANGUAGE plpgsql
AS
$$
DECLARE
    _keyword   VARCHAR;
    _limit     SMALLINT;
    _offset    SMALLINT;
    _is_export BOOLEAN := FALSE;
BEGIN
    _keyword := _filter -> 'Query' ->> 'Keyword';

    IF (_filter ->> 'Limit')::SMALLINT >= 0 THEN
        _limit := COALESCE((_filter ->> 'Limit')::SMALLINT, 20);
        _offset := COALESCE((_filter ->> 'Offset')::SMALLINT, 0);
    ELSE
        _is_export := TRUE;
    END IF;

    RETURN QUERY
        WITH _records AS (SELECT br."Id",
                                 br."MemberId",
                                 m."Name"  AS "MemberName",
                                 m."Email" AS "MemberEmail",
                                 br."BookId",
                                 b."Title" AS "BookTitle",
                                 br."BorrowDate",
                                 br."DueDate",
                                 br."DateReturned"
                          FROM library."BorrowRecord" br
                                   JOIN library."Users" m ON br."MemberId" = m."Id"
                                   JOIN library."Books" b ON br."BookId" = b."Id"),
             _filtered_records AS (SELECT *
                                   FROM _records
                                   WHERE (
                                             CASE
                                                 WHEN _keyword IS NOT NULL AND _keyword <> '' THEN
                                                     LOWER("MemberName") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                         OR LOWER("BookTitle") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                 ELSE TRUE
                                                 END
                                             )),
             _paginated_records AS (SELECT *
                                    FROM _filtered_records
                                    LIMIT (CASE WHEN _is_export != TRUE THEN _limit END) OFFSET (CASE WHEN _is_export != TRUE THEN _offset END))

        SELECT (SELECT COUNT(*) FROM _filtered_records),
               (SELECT jsonb_agg(to_jsonb(pr)) FROM _paginated_records pr);
END;
$$;


DROP FUNCTION IF EXISTS library."GetBorrowRecordById"(UUID);
CREATE OR REPLACE FUNCTION library."GetBorrowRecordById"(
    _record_id UUID
)
    RETURNS TABLE
            (
                "Id"           UUID,
                "MemberId"     UUID,
                "MemberName"   VARCHAR,
                "MemberEmail"  VARCHAR,
                "BookId"       UUID,
                "BookTitle"    VARCHAR,
                "BorrowDate"   TIMESTAMP with time zone,
                "DueDate"      TIMESTAMP with time zone,
                "DateReturned" TIMESTAMP WITH TIME ZONE
            )
    LANGUAGE plpgsql
AS
$$
BEGIN
    RETURN QUERY
        SELECT br."Id",
               br."MemberId",
               m."Name"  AS "MemberName",
               m."Email" AS "MemberEmail",
               br."BookId",
               b."Title" AS "BookTitle",
               br."BorrowDate",
               br."DueDate",
               br."DateReturned"
        FROM library."BorrowRecord" br
                 INNER JOIN library."Users" m ON br."MemberId" = m."Id"
                 INNER JOIN library."Books" b ON br."BookId" = b."Id"
        WHERE br."Id" = _record_id;

END;
$$;


DROP FUNCTION IF EXISTS library."GetAllAuthors"(JSON);

CREATE OR REPLACE FUNCTION library."GetAllAuthors"(
    _filter JSON
)
    RETURNS TABLE
            (
                "Total" BIGINT,
                "Data"  JSONB
            )
    LANGUAGE plpgsql
AS
$$
DECLARE
    _keyword   VARCHAR;
    _limit     SMALLINT;
    _offset    SMALLINT;
    _is_export BOOLEAN := FALSE;
BEGIN
    _keyword := _filter -> 'Query' ->> 'Keyword';

    IF (_filter ->> 'Limit')::SMALLINT >= 0 THEN
        _limit := COALESCE((_filter ->> 'Limit')::SMALLINT, 20);
        _offset := COALESCE((_filter ->> 'Offset')::SMALLINT, 0);
    ELSE
        _is_export := TRUE;
    END IF;

    RETURN QUERY
        WITH _authors AS (SELECT a."Id", a."Name", a."Bio"
                          FROM library."Authors" a),
             _filtered_authors AS (SELECT *
                                   FROM _authors
                                   WHERE (
                                             CASE
                                                 WHEN _keyword IS NOT NULL AND _keyword <> '' THEN
                                                     LOWER("Name") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                 ELSE TRUE
                                                 END
                                             )),
             _paginated_authors AS (SELECT *
                                    FROM _filtered_authors
                                    LIMIT (CASE WHEN _is_export != TRUE THEN _limit END) OFFSET (CASE WHEN _is_export != TRUE THEN _offset END))
        SELECT (SELECT COUNT(*) FROM _filtered_authors),
               (SELECT jsonb_agg(to_jsonb(pa)) FROM _paginated_authors pa);
END;
$$;

DROP FUNCTION IF EXISTS library."GetAuthorById"(UUID);

CREATE OR REPLACE FUNCTION library."GetAuthorById"(_author_id UUID)
    RETURNS TABLE
            (
                "Id"   UUID,
                "Name" VARCHAR,
                "Bio"  TEXT
            )
    LANGUAGE plpgsql
AS
$$
BEGIN
    RETURN QUERY
        SELECT a."Id", a."Name", a."Bio"
        FROM library."Authors" a
        WHERE a."Id" = _author_id;
END;
$$;

DROP FUNCTION IF EXISTS library."DeleteAuthor"(UUID);

CREATE OR REPLACE FUNCTION library."DeleteAuthor"(
    _author_id UUID
)
    RETURNS VOID
    LANGUAGE plpgsql
AS
$$
BEGIN
    DELETE FROM library."Authors" WHERE "Id" = _author_id;
END;
$$;

DROP FUNCTION IF EXISTS library."UpdateAuthor"(UUID, VARCHAR, TEXT);

CREATE OR REPLACE FUNCTION library."UpdateAuthor"(
    _id UUID,
    _name VARCHAR,
    _bio TEXT
)
    RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
BEGIN
    UPDATE library."Authors"
    SET "Name" = _name,
        "Bio"  = _bio
    WHERE "Id" = _id;

    IF NOT FOUND THEN
        RETURN 'No author found with the given ID.';
    END IF;

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error updating author: ' || SQLERRM;
END;
$$;

DROP FUNCTION IF EXISTS library."AddAuthor"(VARCHAR, TEXT);

CREATE OR REPLACE FUNCTION library."AddAuthor"(
    _name VARCHAR,
    _bio TEXT
)
    RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
BEGIN
    INSERT INTO library."Authors" ("Name", "Bio")
    VALUES (_name, _bio);

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error adding author: ' || SQLERRM;
END;
$$;

DROP FUNCTION IF EXISTS library."GetRoles"();
CREATE OR REPLACE FUNCTION library."GetRoles"()
    RETURNS TABLE
            (
                "Id"       UUID,
                "RoleName" VARCHAR
            )
    LANGUAGE plpgsql
AS
$$
BEGIN
    RETURN QUERY
        SELECT "Id", "RoleName"
        FROM library."Roles"
        ORDER BY "RoleName";
END;
$$;



DROP FUNCTION IF EXISTS library."AddPublisher"(
    VARCHAR,
    VARCHAR,
    VARCHAR,
    VARCHAR,
    TIMESTAMP
);
CREATE OR REPLACE FUNCTION library."AddPublisher"(
    _name VARCHAR,
    _address VARCHAR,
    _msisdn VARCHAR,
    _email VARCHAR,
    _established_date TIMESTAMP WITH TIME ZONE
)
    RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
BEGIN
    INSERT INTO library."Publishers" ("Name", "Address", "Msisdn", "Email", "EstablishedDate")
    VALUES (_name, _address, _msisdn, _email, _established_date);
    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error adding publisher: ' || SQLERRM;
END;
$$;

DROP FUNCTION IF EXISTS library."GetAllPublishers"(JSON);
CREATE OR REPLACE FUNCTION library."GetAllPublishers"(
    _filter JSON
)
    RETURNS TABLE
            (
                "Total" BIGINT,
                "Data"  JSONB
            )
    LANGUAGE plpgsql
AS
$$
DECLARE
    _keyword   VARCHAR;
    _limit     SMALLINT;
    _offset    SMALLINT;
    _is_export BOOLEAN := FALSE;
BEGIN
    _keyword := _filter -> 'Query' ->> 'Keyword';

    IF (_filter ->> 'Limit')::SMALLINT >= 0 THEN
        _limit := COALESCE((_filter ->> 'Limit')::SMALLINT, 20);
        _offset := COALESCE((_filter ->> 'Offset')::SMALLINT, 0);
    ELSE
        _is_export := TRUE;
    END IF;

    RETURN QUERY
        WITH _publishers AS (SELECT p."Id", p."Name", p."Address", p."Msisdn", p."Email", p."EstablishedDate"
                             FROM library."Publishers" p),
             _filtered_publishers AS (SELECT *
                                      FROM _publishers
                                      WHERE (
                                                CASE
                                                    WHEN _keyword IS NOT NULL AND _keyword <> '' THEN
                                                        LOWER("Name") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                            OR "Msisdn" ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                            OR LOWER("Address") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                            OR LOWER("Email") ILIKE CONCAT('%', LOWER(_keyword), '%')
                                                    ELSE TRUE
                                                    END
                                                )),
             _paginated_publishers AS (SELECT *
                                       FROM _filtered_publishers
                                       LIMIT (CASE WHEN _is_export != TRUE THEN _limit END) OFFSET (CASE WHEN _is_export != TRUE THEN _offset END))
        SELECT (SELECT COUNT(*) FROM _filtered_publishers),
               (SELECT jsonb_agg(to_jsonb(pp)) FROM _paginated_publishers pp);
END;
$$;

DROP FUNCTION IF EXISTS library."GetPublisherById"(UUID);
CREATE OR REPLACE FUNCTION library."GetPublisherById"(
    _publisher_id UUID
)
    RETURNS TABLE
            (
                "Id"              UUID,
                "Name"            VARCHAR,
                "Address"         VARCHAR,
                "Msisdn"          VARCHAR,
                "Email"           VARCHAR,
                "EstablishedDate" TIMESTAMP WITH TIME ZONE,
                "Books"           JSONB
            )
    LANGUAGE plpgsql
AS
$$
BEGIN
    RETURN QUERY
        SELECT p."Id",
               p."Name",
               p."Address",
               p."Msisdn",
               p."Email",
               P."EstablishedDate",
               COALESCE(
                               jsonb_agg(
                               jsonb_build_object(
                                       'Id', b."Id",
                                       'Title', b."Title",
                                       'Isbn', b."Isbn",
                                       'PublishedYear', b."PublishedYear",
                                       'CopiesAvailable', b."CopiesAvailable",
                                       'Summary', b."Summary"
                               ) ORDER BY b."Title"
                                        ) FILTER (WHERE b."Id" IS NOT NULL),
                               '[]'::jsonb
               ) AS "Books"
        FROM library."Publishers" p
                 LEFT JOIN library."Books" b
                           ON b."PublisherId" = p."Id"
        WHERE p."Id" = _publisher_id
        GROUP BY p."Id", p."Name", p."Address", p."Msisdn", p."Email";
END;
$$;


DROP FUNCTION IF EXISTS library."UpdatePublisher"(
    UUID,
    VARCHAR,
    VARCHAR,
    VARCHAR,
    VARCHAR,
    TIMESTAMP WITH TIME ZONE
);

CREATE OR REPLACE FUNCTION library."UpdatePublisher"(
    _publisher_id UUID,
    _name VARCHAR,
    _address VARCHAR,
    _msisdn VARCHAR,
    _email VARCHAR,
    _established_date TIMESTAMP WITH TIME ZONE
)
    RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
BEGIN
    UPDATE library."Publishers"
    SET "Name"            = _name,
        "Address"         = _address,
        "Msisdn"          = _msisdn,
        "Email"           = _email,
        "EstablishedDate" = _established_date
    WHERE "Id" = _publisher_id;

    IF NOT FOUND THEN
        RETURN 'Publisher not found.';
    END IF;

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error updating publisher: ' || SQLERRM;
END;
$$;


DROP FUNCTION IF EXISTS library."DeletePublisher"(UUID);

CREATE OR REPLACE FUNCTION library."DeletePublisher"(
    _publisher_id UUID
)
    RETURNS TEXT
    LANGUAGE plpgsql
AS
$$
BEGIN
    DELETE
    FROM library."Publishers"
    WHERE "Id" = _publisher_id;

    IF NOT FOUND THEN
        RETURN 'Publisher not found.';
    END IF;

    RETURN '';
EXCEPTION
    WHEN OTHERS THEN
        RETURN 'Error deleting publisher: ' || SQLERRM;
END;
$$;