using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Features;


[Feature(Desc = "Get book by ID")]
public class GetBookById(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromRoute] Guid id)
    {
        var response = await provider.GetBookById(id);
        
        if (response == null)
        {
            return new ApiResponse{ResponseMessage = "Book Not Found"};
        }

        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully retrieved Book",
            Data = response
        };
    }
}