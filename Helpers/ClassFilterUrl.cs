using System;

namespace App_FrontEnd.Helpers
{
    /// <summary>
    /// Builds the class-filter part of a URL. Class ids are stored with spaces and
    /// other characters that are not valid in a query value ("Historic 1"), so every
    /// value is escaped exactly once here — see issue #285.
    /// </summary>
    public static class ClassFilterUrl
    {
        public const string ParameterName = "classId";

        /// <summary>
        /// Returns "&amp;classId=Historic%201", or an empty string when there is no filter.
        /// </summary>
        public static string QueryFragment(string? classId)
            => string.IsNullOrEmpty(classId)
                ? string.Empty
                : $"&{ParameterName}={Uri.EscapeDataString(classId)}";

        /// <summary>
        /// A page link such as "/Leaderboard?id=abc&amp;classId=Historic%201".
        /// </summary>
        public static string PageUrl(string page, string? id, string? classId)
            => $"{page}?id={Uri.EscapeDataString(id ?? string.Empty)}{QueryFragment(classId)}";
    }
}
