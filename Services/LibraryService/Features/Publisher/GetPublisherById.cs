using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Features;

[Feature(Desc = "Get publisher by ID")]
public class GetPublisherById(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromRoute] Guid id)
    {
        var response = await provider.GetPublisherById(id);
        
        if (response == null)
        {
            return new ApiResponse{ResponseMessage = "Publisher Not Found"};
        }

        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully retrieved publisher",
            Data = response
        };
    }
}