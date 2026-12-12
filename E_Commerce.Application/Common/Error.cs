using System.Text.Json.Serialization;

namespace E_Commerce.Application.Common
{
    public sealed record Error(string Code,string Description , ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code = "General.Failure", string desctiption = "General Failure Has Occured")
        => new Error(code, desctiption);
        public static Error Validation(string code = "General.Validation", string desctiption = "Validation Failed")
        => new Error(code, desctiption, ErrorType.NotFound);
        public static Error NotFound(string code = "General.NotFound", string desctiption = "Resourse Not Found")
        => new Error(code, desctiption, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string desctiption = "Conflict Occured")
        => new Error(code, desctiption, ErrorType.Conflict);
        public static Error UnAuthorised(string code = "General.UnAuthorised", string desctiption = "UnAuthorised")
        => new Error(code, desctiption, ErrorType.UnAuthorised);
        public static Error Forbidden(string code = "General.Forbidden", string desctiption = "Forbidden")
        => new Error(code, desctiption, ErrorType.Forbidden);
        public static Error InValidCredintails(string code = "General.InValidCredintails", string desctiption = "InValidCredintails")
        => new Error(code, desctiption, ErrorType.InValidCredintails);

    }
    public enum ErrorType
    {
        Failure = 0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        UnAuthorised = 4,
        Forbidden = 5,
        InValidCredintails = 6
    }
}