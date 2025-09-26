using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using SharedLibs.Utils;

namespace LibraryService.Models;

public class AddPublisherRequest
{
    public string Name { get; set; }

    public string Address { get; set; }
    
    [Phone]
    public string Msisdn { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    private DateTime _establishedDate;

    public DateTime EstablishedDate {
        get => _establishedDate;
        set => _establishedDate = DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
}

public class Publisher : AddPublisherRequest
{
    public Guid Id { get; set; }
}

public class PublisherWithBooks : Publisher
{
    public List<BookDto> Books { get; set; }
}
