using helpers;
using helpers.Models;
using helpers.postgres.Interfaces;
using helpers.postgres.Models;
using LibraryService.Models;
using MongoDB.Bson;
using NpgsqlTypes;
using SharedLibs.Models;

namespace LibraryService.Providers;

public class DataProvider(IDBHelper dbHelper) : IDataProvider
{
    public async Task<PaginatableResponsePayload<Book>?> GetAllBooks(PaginatableRequestPayload payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_filter", Type = NpgsqlDbType.Json, Value = payload.Stringify() },
        };
        var response = await dbHelper.Fetch<PaginatableResponsePayload<Book>>("GetAllBooks", parameters);
        return response.FirstOrDefault() ?? new PaginatableResponsePayload<Book>();
    }

    public async Task<BookIdDto?> GetBookById(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_book_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        var response = await dbHelper.Fetch<BookIdDto>("GetBookById", parameters);
        return response.FirstOrDefault();
    }

    public async Task<string> AddBook(AddBookRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_title", Type = NpgsqlDbType.Varchar, Value = payload.Title },
            new() { Name = "_isbn", Type = NpgsqlDbType.Varchar, Value = payload.Isbn },
            new() { Name = "_summary", Type = NpgsqlDbType.Text, Value = payload.Summary },
            new() { Name = "_publisher_id", Type = NpgsqlDbType.Uuid, Value = payload.PublisherId },
            new() { Name = "_published_year", Type = NpgsqlDbType.Date, Value = payload.PublishedYear },
            new() { Name = "_copies_available", Type = NpgsqlDbType.Smallint, Value = payload.CopiesAvailable },
            new()
            {
                Name = "_author_ids",
                Type = NpgsqlDbType.Array | NpgsqlDbType.Uuid,
                Value = payload.Authors
            },
            new()
            {
                Name = "_genre_ids", Type = NpgsqlDbType.Array | NpgsqlDbType.Uuid,
                Value = payload.Genres
            }
        };
        return await dbHelper.ExecuteRaw<string>("AddBook", parameters);
    }

    public async Task<string> UpdateBook(UpdateBookRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_book_id", Type = NpgsqlDbType.Uuid, Value = payload.Id },
            new() { Name = "_title", Type = NpgsqlDbType.Varchar, Value = payload.Title },
            new() { Name = "_isbn", Type = NpgsqlDbType.Varchar, Value = payload.Isbn },
            new() { Name = "_summary", Type = NpgsqlDbType.Text, Value = payload.Summary },
            new() { Name = "_published_year", Type = NpgsqlDbType.Date, Value = payload.PublishedYear },
            new() { Name = "_copies_available", Type = NpgsqlDbType.Smallint, Value = payload.CopiesAvailable },
            new()
            {
                Name = "_author_ids",
                Type = NpgsqlDbType.Array | NpgsqlDbType.Uuid,
                Value = payload.Authors
            },
            new()
            {
                Name = "_genre_ids", Type = NpgsqlDbType.Array | NpgsqlDbType.Uuid,
                Value = payload.Genres
            }
        };
        return await dbHelper.ExecuteRaw<string>("UpdateBook", parameters);
    }

    public async Task DeleteBook(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_book_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        await dbHelper.ExecuteRaw<string>("DeleteBook", parameters);
    }

    public async Task<PaginatableResponsePayload<User>?> GetAllMembers(PaginatableRequestPayload payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_filter", Type = NpgsqlDbType.Json, Value = payload.Stringify() },
        };
        var response = await dbHelper.Fetch<PaginatableResponsePayload<User>>("GetAllMembers", parameters);
        return response.FirstOrDefault();
    }

    public async Task<User?> GetMemberById(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_member_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        var response = await dbHelper.Fetch<User>("GetMemberById", parameters);
        return response.FirstOrDefault();
    }

    public async Task<string> AddMember(AddUserRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new()
            {
                Name = "_name",
                Type = NpgsqlDbType.Varchar,
                Value = payload.Name
            },
            new()
            {
                Name = "_email",
                Type = NpgsqlDbType.Varchar,
                Value = payload.Email
            },
            new()
            {
                Name = "_msisdn",
                Type = NpgsqlDbType.Varchar,
                Value = payload.Msisdn
            },
            new()
            {
                Name = "_membership_start",
                Type = NpgsqlDbType.TimestampTz,
                Value = payload.MembershipStartDate
            },
            new()
            {
                Name = "_membership_expiry",
                Type = NpgsqlDbType.TimestampTz,
                Value = payload.MembershipExpiryDate
            },
            new()
            {
                Name = "_ghana_card_number",
                Type = NpgsqlDbType.Varchar,
                Value = payload.GhanaCardNumber
            }
        };

        var response = await dbHelper.ExecuteRaw<string>("AddMember", parameters);
        return response;
    }


    public async Task<string> UpdateMember(UpdateUserRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new()
            {
                Name = "_id",
                Type = NpgsqlDbType.Uuid,
                Value = payload.Id
            },
            new()
            {
                Name = "_name",
                Type = NpgsqlDbType.Varchar,
                Value = payload.Name
            },
            new()
            {
                Name = "_email",
                Type = NpgsqlDbType.Varchar,
                Value = payload.Email
            },
            new()
            {
                Name = "_msisdn",
                Type = NpgsqlDbType.Varchar,
                Value = Utility.FormatNumber12Digits(payload.Msisdn)
            },
            new()
            {
                Name = "_membership_start",
                Type = NpgsqlDbType.TimestampTz,
                Value = payload.MembershipStartDate
            },
            new()
            {
                Name = "_membership_expiry",
                Type = NpgsqlDbType.TimestampTz,
                Value = payload.MembershipExpiryDate
            },
            new()
            {
                Name = "_ghana_card_number",
                Type = NpgsqlDbType.Varchar,
                Value = payload.GhanaCardNumber
            }
        };

        var response = await dbHelper.ExecuteRaw<string>("UpdateMember", parameters);
        return response;
    }


    public async Task DeleteMember(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_member_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        await dbHelper.ExecuteRaw<string>("DeleteMember", parameters);
    }

    public async Task<string> AddBorrowRecord(BorrowBookRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_member_id", Type = NpgsqlDbType.Uuid, Value = payload.MemberId },
            new() { Name = "_book_id", Type = NpgsqlDbType.Uuid, Value = payload.BookId },
            new() { Name = "_borrow_date", Type = NpgsqlDbType.TimestampTz, Value = payload.BorrowDate },
            new() { Name = "_due_date", Type = NpgsqlDbType.TimestampTz, Value = payload.DueDate }
        };

        var response = await dbHelper.ExecuteRaw<string>("AddBorrowRecord", parameters);
        return response;
    }

    public async Task<string> UpdateBorrowRecord(ReturnBookRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_borrow_id", Type = NpgsqlDbType.Uuid, Value = payload.BorrowId },
            new() { Name = "_return_date", Type = NpgsqlDbType.TimestampTz, Value = payload.ReturnDate }
        };
        var response = await dbHelper.ExecuteRaw<string>("UpdateBorrowRequest", parameters);
        return response;
    }

    public async Task<PaginatableResponsePayload<BorrowRecord>?> GetAllBorrowRecords(PaginatableRequestPayload payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_filter", Type = NpgsqlDbType.Json, Value = payload.Stringify() },
        };
        var response =
            await dbHelper.Fetch<PaginatableResponsePayload<BorrowRecord>>("GetAllBorrowRecords", parameters);
        return response.FirstOrDefault();
    }

    public async Task<BorrowRecord?> GetBorrowRecordById(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_record_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        var response = await dbHelper.Fetch<BorrowRecord>("GetBorrowRecordById", parameters);
        return response.FirstOrDefault();
    }

    public async Task<string> AddAuthor(AddAuthorRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_name", Type = NpgsqlDbType.Varchar, Value = payload.Name },
            new() { Name = "_bio", Type = NpgsqlDbType.Text, Value = payload.Bio }
        };

        var response = await dbHelper.ExecuteRaw<string>("AddAuthor", parameters);
        return response;
    }

    public async Task<string> UpdateAuthor(Author payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_id", Type = NpgsqlDbType.Uuid, Value = payload.Id },
            new() { Name = "_name", Type = NpgsqlDbType.Varchar, Value = payload.Name },
            new() { Name = "_bio", Type = NpgsqlDbType.Text, Value = payload.Bio }
        };

        var response = await dbHelper.ExecuteRaw<string>("UpdateAuthor", parameters);
        return response;
    }

    public async Task DeleteAuthor(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_author_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        await dbHelper.ExecuteRaw<string>("DeleteAuthor", parameters);
    }

    public async Task<PaginatableResponsePayload<Author>?> GetAllAuthors(PaginatableRequestPayload payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_filter", Type = NpgsqlDbType.Json, Value = payload.Stringify() },
        };
        var response = await dbHelper.Fetch<PaginatableResponsePayload<Author>>("GetAllAuthors", parameters);
        return response.FirstOrDefault();
    }

    public async Task<Author?> GetAuthorById(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_author_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        var response = await dbHelper.Fetch<Author>("GetAuthorById", parameters);
        return response.FirstOrDefault();
    }

    public async Task<string> AddPublisher(AddPublisherRequest payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_name", Type = NpgsqlDbType.Varchar, Value = payload.Name },
            new() { Name = "_address", Type = NpgsqlDbType.Varchar, Value = payload.Address },
            new() { Name = "_msisdn", Type = NpgsqlDbType.Varchar, Value = payload.Msisdn },
            new() { Name = "_email", Type = NpgsqlDbType.Varchar, Value = payload.Email },
            new()
            {
                Name = "_established_date", Type = NpgsqlDbType.TimestampTz,
                Value = payload.EstablishedDate.ToUniversalTime()
            }
        };

        var response = await dbHelper.ExecuteRaw<string>("AddPublisher", parameters);
        return response;
    }

    public async Task<PaginatableResponsePayload<Publisher>?> GetAllPublishers(PaginatableRequestPayload payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_filter", Type = NpgsqlDbType.Json, Value = payload.Stringify() },
        };
        var response = await dbHelper.Fetch<PaginatableResponsePayload<Publisher>>("GetAllPublishers", parameters);
        return response.FirstOrDefault();
    }

    public async Task<PublisherWithBooks?> GetPublisherById(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_publisher_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        var response = await dbHelper.Fetch<PublisherWithBooks>("GetPublisherById", parameters);
        return response.FirstOrDefault();
    }

    public async Task<string> UpdatePublisher(Publisher payload)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_publisher_id", Type = NpgsqlDbType.Uuid, Value = payload.Id },
            new() { Name = "_name", Type = NpgsqlDbType.Varchar, Value = payload.Name },
            new() { Name = "_address", Type = NpgsqlDbType.Varchar, Value = payload.Address },
            new() { Name = "_msisdn", Type = NpgsqlDbType.Varchar, Value = payload.Msisdn },
            new() { Name = "_email", Type = NpgsqlDbType.Varchar, Value = payload.Email },
            new() { Name = "_established_date", Type = NpgsqlDbType.TimestampTz, Value = payload.EstablishedDate }
        };
        var response = await dbHelper.ExecuteRaw<string>("UpdatePublisher", parameters);
        return response;
    }

    public async Task DeletePublisher(Guid id)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new() { Name = "_publisher_id", Type = NpgsqlDbType.Uuid, Value = id },
        };
        await dbHelper.ExecuteRaw<string>("DeletePublisher", parameters);
    }
}