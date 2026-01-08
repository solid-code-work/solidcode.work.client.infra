using System.Windows.Forms;

namespace solidcode.work.client.infra.Helpers;

public static class ValidationHelper
{
    public static bool Required(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            MessageBox.Show($"{fieldName} is required");
            return false;
        }
        return true;
    }
}
