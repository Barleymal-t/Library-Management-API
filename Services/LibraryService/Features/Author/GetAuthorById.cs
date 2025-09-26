using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Features;

[Feature(Desc = "Get an author by id")]
public class GetAuthorById(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromRoute] Guid id)
    {
        var response = await provider.GetAuthorById(id);
         
        if (response == null)
        {
            return new ApiResponse{ResponseMessage = "Author Not Found"};
        }

        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully retrieved author",
            Data = response
        };
    }
}