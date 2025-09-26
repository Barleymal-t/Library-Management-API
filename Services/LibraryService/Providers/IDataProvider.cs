using helpers.Models;
using LibraryService.Models;
using SharedLibs.Models;

namespace LibraryService.Providers;

public interface IDataProvider
{
    public Task<PaginatableResponsePayload<Book>?> GetAllBooks(PaginatableRequestPayload payload);
    
    public Task<BookIdDto?> GetBookById(Guid id);
    
    public Task<string> AddBook(AddBookRequest payload);
    public Task<string> UpdateBook(UpdateBookRequest payload);
    
    public Task DeleteBook(Guid id);
    
    public Task<PaginatableResponsePayload<User>?> GetAllMembers(PaginatableRequestPayload payload);
 
    public Task<User?> GetMemberById(Guid id);
    
    public Task<string> AddMember(AddUserRequest payload);
    public Task<string> UpdateMember(UpdateUserRequest payload);
    
    public Task DeleteMember(Guid id);
    
    public Task<string> AddBorrowRecord(BorrowBookRequest payload);
    public Task<string> UpdateBorrowRecord(ReturnBookRequest payload);
    
    public Task<PaginatableResponsePayload<BorrowRecord>?> GetAllBorrowRecords(PaginatableRequestPayload payload);
    
    public Task<BorrowRecord?> GetBorrowRecordById(Guid id);
    
    public Task<string> AddAuthor(AddAuthorRequest payload);
    public Task<string> UpdateAuthor(Author payload);
    public Task DeleteAuthor(Guid id);
    public Task<PaginatableResponsePayload<Author>?> GetAllAuthors(PaginatableRequestPayload payload);
    
    public Task<Author?> GetAuthorById(Guid id);
    
    public Task<string> AddPublisher(AddPublisherRequest payload);
    
    public Task<PaginatableResponsePayload<Publisher>?> GetAllPublishers(PaginatableRequestPayload payload);
    
    public Task<PublisherWithBooks?> GetPublisherById(Guid id);
    
    public Task<string> UpdatePublisher(Publisher payload);
    
    public Task DeletePublisher(Guid id);
    
}
