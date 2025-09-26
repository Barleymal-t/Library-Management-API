using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;


[Feature(Desc = "Update Book")]
public class UpdateBook(IDataProvider provider) : BaseServiceFeature
{
    [Entry(Method = "POST")]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] UpdateBookRequest payload)
    {
        var validationResult = AddBook.Validate(payload);

        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);

        var response = await provider.UpdateBook(payload);

        if (!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Book updated successfully "
        };
    }
}
