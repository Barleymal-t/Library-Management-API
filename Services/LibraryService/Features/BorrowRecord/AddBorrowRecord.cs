using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using LibraryService.Models;
using LibraryService.Providers;

namespace LibraryService.Features;

[Feature(Desc = "Borrow Book")]
public class AddBorrowRecord(IDataProvider provider):BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] BorrowBookRequest payload)
    {
        
        var validationResult = Validate(payload);

        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);

        
        var response= await provider.AddBorrowRecord(payload);
        if(!string.IsNullOrWhiteSpace(response))
            throw new ApiRequestStatusException(400, response);


        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "Book borrowed successfully "
        };
    }

    public static string Validate(BorrowBookRequest payload)
    {
        if (payload.DueDate < payload.BorrowDate)
        {
            return "Borrow book due date must be after book borrow date";
        }

        return "";
    }
}