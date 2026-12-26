namespace CourseLibrary.Services;

/// <summary>
/// Prosty wynik operacji serwisu: sukces albo lista błędów biznesowych.
/// </summary>
public class ServiceResult
{
    private ServiceResult(bool success, List<string> errors)
    {
        IsSuccess = success;
        Errors = errors;
    }

    public bool IsSuccess { get; }
    public IReadOnlyList<string> Errors { get; }

    public static ServiceResult Ok() => new(true, []);

    public static ServiceResult Fail(params string[] errors) => new(false, [.. errors]);
}
