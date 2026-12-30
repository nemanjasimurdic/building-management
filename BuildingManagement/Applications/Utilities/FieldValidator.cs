namespace BuildingManagement.Applications.Utilities;

public static class FieldValidator
{
    private const char ForbiddenCharacter = '|';

    public static bool HasForbiddenCharacter(string value)
    {
        return !string.IsNullOrEmpty(value) && value.Contains(ForbiddenCharacter);
    }

    public static bool AnyEmpty(params string[] values)
    {
        return values.Any(string.IsNullOrWhiteSpace);
    }

    public static bool AnyHasForbiddenCharacter(params string[] values)
    {
        return values.Any(HasForbiddenCharacter);
    }
}
