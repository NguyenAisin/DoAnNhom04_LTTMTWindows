using Microsoft.EntityFrameworkCore;

namespace QuanLyKhachSan.DAL.Repositories
{
    internal static class CodeGenerator
    {
        public static string FormatNext(IEnumerable<string> existingCodes, string prefix, int digits)
        {
            int max = 0;
            foreach (string code in existingCodes)
            {
                if (!string.IsNullOrWhiteSpace(code) &&
                    code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(code.Substring(prefix.Length), out int n) &&
                    n > max)
                {
                    max = n;
                }
            }
            return prefix + (max + 1).ToString().PadLeft(digits, '0');
        }
    }
}
