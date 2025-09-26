using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Add a publisher")]
public class AddPublisher(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    [Authentication(Schema = AuthenticationType.InternalBearerToken, Roles = "ADMIN,LIBRARIAN")]
    public async Task<ApiResponse> Entry([FromJsonBody] AddPublisherRequest payload)
    {
        var validationResult = Validate(payload);
        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);
        
        var response = await provider.AddPublisher(payload);
        
        if(!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Publisher added successfully.",
        };
    }

    public static string Validate(AddPublisherRequest payload)
    {
        if (string.IsNullOrWhiteSpace(payload.Name))
            return "Invalid publisher name";
        
        if (!Utility.IsValidEmail(payload.Email))
            return "Publisher Email is invalid";

        if (!Utility.IsValidMsisdn(payload.Msisdn))
            return "Publisher phone number is invalid";
        
        return "";
    }
}