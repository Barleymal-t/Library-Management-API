using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Providers;
using SharedLibs.Models;

namespace LibraryService.Features;

[Feature(Desc = "Update Member")]
public class UpdateMember(IDataProvider provider):BaseServiceFeature
{
    [Entry(Method = "POST")]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] UpdateUserRequest payload)
    {
        var validationResult = AddMember.Validate(payload);

        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);
        
        var response = await provider.UpdateMember(payload);
        if (!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);
        
        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Successfully updated member"
        };
    }
    
}