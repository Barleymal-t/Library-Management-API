using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Update Publisher")]
public class UpdatePublisher(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] Publisher payload)
    {
        var validationResult = AddPublisher.Validate(payload);

        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);
        
        var response = await provider.UpdatePublisher(payload);
        if (!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);
        
        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully updated publisher"
        };
    }
    
}