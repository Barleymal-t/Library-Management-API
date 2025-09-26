namespace LibraryService.Models;

    public class Author:AddAuthorRequest
    {
        public Guid Id { get; set; } 
        
    }

    public class AddAuthorRequest
    {
        public string Name { get; set; }
        public string Bio { get; set; }
        
    }
    