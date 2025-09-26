using AuthenticationService.Models;
using helpers.postgres.Interfaces;
using helpers.postgres.Models;
using NpgsqlTypes;
using SharedLibs.Models;

namespace AuthenticationService.Providers;

public class AuthProvider(IDBHelper dbHelper) : IAuthProvider
{
    public async Task<User?> Login(LoginModel loginModel)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new StoreProcedureParameter { Name = "reqEmail", Type = NpgsqlDbType.Varchar, Value = loginModel.Email },
            new StoreProcedureParameter { Name = "reqPassword", Type = NpgsqlDbType.Varchar, Value = loginModel.Password },
        };
        var response = await dbHelper.Fetch<User>("GetUser", parameters);
        return response.FirstOrDefault();
    }

    public async Task<string?> SignUp(SignUpModel user)
    {
        var parameters = new List<StoreProcedureParameter>
        {
            new StoreProcedureParameter
            {
                Name = "_name",
                Type = NpgsqlDbType.Varchar,
                Value = user.Name
            },
            new StoreProcedureParameter
            {
                Name = "_email",
                Type = NpgsqlDbType.Varchar,
                Value = user.Email
            },
            new StoreProcedureParameter
            {
                Name = "_msisdn",
                Type = NpgsqlDbType.Varchar,
                Value = user.Msisdn
            },new StoreProcedureParameter
            {
                Name = "_membership_start",
                Type = NpgsqlDbType.TimestampTz,
                Value = user.MembershipStartDate
            },new StoreProcedureParameter{
                Name = "_membership_expiry",
                Type = NpgsqlDbType.TimestampTz,
                Value = user.MembershipExpiryDate
            },
            new StoreProcedureParameter
            {
                Name = "_ghana_card_number",
                Type = NpgsqlDbType.Varchar,
                Value = user.GhanaCardNumber
            },
            new StoreProcedureParameter { Name = "_password", Type = NpgsqlDbType.Varchar, Value = user.Password },
            new StoreProcedureParameter { Name = "_role_id", Type = NpgsqlDbType.Uuid, Value = Guid.Parse(user.Role) },

        };
        var response = await dbHelper.ExecuteRaw<string>("AddUser", parameters);
        
        return response;
    }
}