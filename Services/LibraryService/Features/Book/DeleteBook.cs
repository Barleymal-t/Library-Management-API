using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Features;

[Feature(Desc = "Delete Book")]
public class DeleteBook(IDataProvider provider):BaseServiceFeature
{
    [Entry("POST")]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromRoute] Guid id)
    {
        await provider.DeleteBook(id);
        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Book deleted successfully"
        };
    }
}