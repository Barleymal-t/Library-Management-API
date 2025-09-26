using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Features;

[Feature(Desc = "Get member by ID")]
public class GetMemberById(IDataProvider dataProvider):BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromRoute] Guid id)
    {
        var response = await dataProvider.GetMemberById(id);
        
        if (response == null)
        {
            return new ApiResponse{ResponseMessage = "Member Not Found"};
        }

        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully retrieved Member",
            Data = response
        };
    }
}