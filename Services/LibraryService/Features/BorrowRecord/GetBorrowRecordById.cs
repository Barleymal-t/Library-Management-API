using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Features;

[Feature(Desc = "Get Borrow Record by Id")]
public class GetBorrowRecordById(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromRoute] Guid id)
    {
        var response = await provider.GetBorrowRecordById(id);
         
        if (response == null)
        {
            return new ApiResponse{ResponseMessage = "Borrow Record Not Found"};
        }

        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully retrieved Borrow Record",
            Data = response
        };
    }
}