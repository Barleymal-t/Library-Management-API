using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Get all Members")]
public class GetAllMembers(IDataProvider dataProvider) : BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] PaginatableRequestPayload payload)
    {
        var response = await dataProvider.GetAllMembers(payload);

        if (response.Total == 0)
        {
            return new ApiResponse{ResponseMessage = "No Members Found"};
        }

        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully retrieved all Members",
            Data = response
        };
    }
}