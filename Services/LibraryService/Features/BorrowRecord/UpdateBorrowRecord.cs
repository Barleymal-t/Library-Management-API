using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;


[Feature(Desc = "Return Book")]
public class UpdateBorrowRecord(IDataProvider provider) : BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] ReturnBookRequest payload)
    {
        var response = await provider.UpdateBorrowRecord(payload);
        if (!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Book returned successfully"
        };
    }
}