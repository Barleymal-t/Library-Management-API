using System.Text.RegularExpressions;
using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Add a new author to the library.")]
public class AddAuthor(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] AddAuthorRequest payload)
    {
        var validationResult = Validate(payload);

        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);

        var response = await provider.AddAuthor(payload);
        
        if(!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Author added successfully "
        };
    }

    public static string Validate(AddAuthorRequest payload)
    {
        if (Regex.IsMatch(payload.Name, @"^[A-Za-z]+$"))
            return "Author's name is invalid";
        return "";
    }
    
}