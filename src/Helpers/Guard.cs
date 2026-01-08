#nullable enable          // Nullable context enabled for this file

using System;             

namespace SolidCode.Work.Client.Infra.Helpers
{
    public static class Guard
    {
        public static void NotNull(object? value, string paramName)
        {
            if (value is null)
                throw new ArgumentNullException(paramName);
        }

        public static void NotNullOrEmpty(string? value, string paramName)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Cannot be null or empty.", paramName);
        }
    }
}
