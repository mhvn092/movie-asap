namespace MovieAsap.Application.Common;

public enum ErrorType
{
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5,
    InternalServerError = 6,
    Failure = 7
}
