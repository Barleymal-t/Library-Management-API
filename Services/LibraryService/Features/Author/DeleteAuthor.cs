using helpers;
using helpers.Atttibutes;
using helpers.Models;
using LibraryService.Providers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Features;

[Feature(Desc = "Delete Author")]
public class DeleteAuthor(IDataProvider provider) : BaseServiceFeature
{
    [Entry(Method = "POST")]
    public async Task<ApiResponse> Entry([FromRoute] Guid id)
    {
        await provider.DeleteAuthor(id);
        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Book deleted successfully"
        };
    }
}