using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Add Book")]
public class AddBook(IDataProvider provider) : BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] AddBookRequest payload)
    {
        var validationResult = Validate(payload);

        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);

        var response = await provider.AddBook(payload);
        
        if(!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Book added successfully "
        };
    }

    public static string Validate(AddBookRequest payload)
    {
        if (string.IsNullOrEmpty(payload.Title))
            return "Book Title is required";

        if (string.IsNullOrEmpty(payload.Isbn))
            return "Book Isbn is required";

        return "";
    }
}