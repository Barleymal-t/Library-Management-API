using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Providers;
using SharedLibs.Models;

namespace LibraryService.Features;

// [Feature(Desc = "Add Member")]
public class AddMember(IDataProvider provider) : BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] AddUserRequest payload)
    {
        var validationResult = Validate(payload);
        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);
        
        var response = await provider.AddMember(payload);
        
        if(!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Member added successfully.",
        };
    }

    public static string Validate(AddUserRequest payload)
    {
        if (string.IsNullOrEmpty(payload.Name))
            return "Member Name is required";
        if (!Utility.IsValidEmail(payload.Email))
            return "Member Email is invalid";

        if (!Utility.IsValidMsisdn(payload.Msisdn))
            return "Member phone number is invalid";
        
        return "";
    }
}