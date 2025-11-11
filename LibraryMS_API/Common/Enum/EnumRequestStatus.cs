namespace LibraryMS_API.Common.Enum
{
    public class EnumRequestStatus
    {
        public enum RequestStatus
        {
            Success = 200,
            BadRequest = 400,
            Unauthorized = 401,
            Forbidden = 403,
            NotFound = 404,
            Conflict = 409,
            ValidationFailed = 422,
            InternalServerError = 500,
            TokenExpired = 498,        // Custom code: token expired
            TokenInvalid = 499,        // Custom code: token invalid
            ServiceUnavailable = 503
        };
    }
}
