namespace LibraryService.Models;

    public class BorrowRecord:BorrowBookRequest
    {
        public Guid Id { get; set; }
        public DateTime? DateReturned { get; set; }
        public string BookTitle { get; set; }
        public string MemberEmail { get; set; }
        public string MemberName { get; set; }
    }

    public class BorrowBookRequest
    {
        public Guid MemberId { get; set; }
        public Guid BookId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }   
    }

    public class ReturnBookRequest
    {
        public Guid BorrowId { get; set; }
        public DateTime ReturnDate { get; set; }
    }