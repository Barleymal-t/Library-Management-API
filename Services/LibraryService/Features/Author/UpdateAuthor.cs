using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Update an author")]
public class UpdateAuthor(IDataProvider provider) : BaseServiceFeature
{
    [Entry(Method = "POST")]
    public async Task<ApiResponse> Entry([FromJsonBody] Author payload)
    {
        var validationResult = AddAuthor.Validate(payload);

        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);

        var response = await provider.UpdateAuthor(payload);

        if (!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Author updated successfully "
        };
    }
}