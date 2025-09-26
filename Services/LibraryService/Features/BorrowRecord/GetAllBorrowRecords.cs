using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Get All Borrow Records")]
public class GetAllBorrowRecords(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] PaginatableRequestPayload payload)
    {
        var response = await provider.GetAllBorrowRecords(payload);
        
        if (response.Total == 0)
        {
            return new ApiResponse{ResponseMessage = "No Borrow Records Found"};
        }

        return new ApiResponse
        {
            Success = true,
            Data = response
        };
    }

}