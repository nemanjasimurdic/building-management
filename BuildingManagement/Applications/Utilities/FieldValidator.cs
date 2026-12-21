namespace BuildingManagement.Applications.Utilities;

public static class FieldValidator
{
    private const char ForbiddenCharacter = '|';

    public static bool HasForbiddenCharacter(string value)
    {
        return !string.IsNullOrEmpty(value) && value.Contains(ForbiddenCharacter);
    }
}
