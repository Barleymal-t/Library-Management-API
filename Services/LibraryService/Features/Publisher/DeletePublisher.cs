using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Delete publisher")]
public class DeletePublisher(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry(Guid id)
    {
        await provider.DeletePublisher(id);
        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Publisher deleted successfully"
        };
    }
    
}