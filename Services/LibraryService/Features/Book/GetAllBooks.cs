using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "GetAllBooks")]

public class GetAllBooks(IDataProvider dataProvider) : BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] PaginatableRequestPayload payload)
    {
        var response = await dataProvider.GetAllBooks(payload);

        if (response.Total == 0)
        {
            return new ApiResponse{ResponseMessage = "No Books Found"};
        }

        return new ApiResponse
        {
            Success = true,
            Data = response
        };
    }
}