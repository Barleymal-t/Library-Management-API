using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Get all authors")]
public class GetAllAuthors(IDataProvider  provider):BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] PaginatableRequestPayload payload)
    {
        
        var response = await provider.GetAllAuthors(payload);

        if (response.Total == 0)
        {
            return new ApiResponse{ResponseMessage = "No Authors Found"};
        }

        return new ApiResponse
        {
            Success = true,
            Data = response
        };
    }
}