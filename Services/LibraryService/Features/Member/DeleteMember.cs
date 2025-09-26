using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Delete member")]
public class DeleteMember(IDataProvider provider):BaseServiceFeature
{
    [Entry(Method = "POST")]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry(Guid id)
    {
        await provider.DeleteMember(id);
        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Member deleted successfully"
        };
    }
    
}