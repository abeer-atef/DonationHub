namespace Domain.Common.Errors;

public static class FileErrors
{
    public static readonly Error InvalidType =
        new("File.InvalidType", "File type is not allowed.", ErrorType.Validation);

    public static readonly Error TooLarge =
        new("File.TooLarge", "File exceeds the maximum size.", ErrorType.PayloadTooLarge);
}