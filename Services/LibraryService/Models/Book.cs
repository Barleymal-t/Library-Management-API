using SharedLibs.Models;

namespace LibraryService.Models;

public class Book:UpdateBookRequest
{
 
}

public class AddBookRequest
{
   
   public string Title { get; set; }

   public string Isbn { get; set; }
   
   public Guid[] Authors { get; set; }
   public Guid[] Genres { get; set; }

   public Guid PublisherId { get; set; }
   public DateTime PublishedYear { get; set; }
   public int CopiesAvailable { get; set; }
   
   public string Summary { get; set; }

}

public class BookDto
{
   public Guid Id { get; set; }
   public string Title { get; set; }
   public string Isbn { get; set; }
   public DateTime PublishedYear { get; set; }
   public int CopiesAvailable { get; set; }
   public string Summary { get; set; }

}

public class BookIdDto : BookDto
{
   public Publisher Publisher { get; set; }
   public List<BorrowerDto> Borrowers { get; set; }
   public List<Genre> Genres { get; set; }
   public List<Author> Authors { get; set; }
}

public class UpdateBookRequest : AddBookRequest
{
   public Guid Id { get; set; }
}