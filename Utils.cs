using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace inventroy_system
{
    public class Utils
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Regular expression pattern for validating email
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, emailPattern, RegexOptions.IgnoreCase);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        public static bool IsNumeric(string input)
        {
            return input.All(char.IsDigit);
        }

        public static bool IsFloat(String input)
        {
            return float.TryParse(input, out _);
        }

        public static bool TryConvertToInt(string input, out int result)
        {
            return int.TryParse(input, out result);
        }

        public static bool TryConvertToFloat(string input, out float result)
        {
            return float.TryParse(input, out result);
        }


    }


}
