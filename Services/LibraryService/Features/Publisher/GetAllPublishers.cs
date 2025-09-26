using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;

namespace LibraryService.Features;


[Feature(Desc = "Get all Publishers")]
public class GetAllPublishers(IDataProvider provider) : BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] PaginatableRequestPayload payload)
    {
        var response = await provider.GetAllPublishers(payload);

        if (response.Total == 0)
        {
            return new ApiResponse{ResponseMessage = "No Publishers Found"};
        }

        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully retrieved all Publishers",
            Data = response
        };
    }
}