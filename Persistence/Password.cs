using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public class Password
    {
        private string[] invalidCharacters = { " ", "'", "\"", ";", "<", ">", "\\", "|" };
        public (bool Status,string Message) ValidatePassword(string password, string username)
        {
            if (password.Length < 8)
                return (false, "رمز عبور باید حداقل 8 کاراکتر باشد");

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
                return (false, "رمز عبور باید شامل حداقل یک کاراکتر خاص باشد");

            if (invalidCharacters.Any(password.Contains))
                return (false, "رمز عبور نباید شامل کاراکترهای غیرمجاز باشد");

            if (password.Contains(username, StringComparison.OrdinalIgnoreCase))
                return (false, "رمز عبور نباید شامل نام کاربری باشد");

            if (!password.Any(char.IsUpper) || !password.Any(char.IsLower))
                return (false, "رمز عبور باید شامل حروف بزرگ و کوچک باشد");

            return (true,"رمز شما معتبر است");
        }
    }
}
