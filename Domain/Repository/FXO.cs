using System.Linq.Expressions;

namespace Domain.Repository
{
    internal static class FXO
    {
        private static string ImageBaseURL = "";
        public static Expression<Func<T, bool>> AndAlso<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            ParameterExpression param = expr1.Parameters[0];
            if (ReferenceEquals(param, expr2.Parameters[0]))
            {
                return Expression.Lambda<Func<T, bool>>(
                    Expression.AndAlso(expr1.Body, expr2.Body), param);
            }
            return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(expr1.Body, Expression.Invoke(expr2, param)), param);
        }

        public static Expression<Func<T, bool>> ORAlso<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            ParameterExpression param = expr1.Parameters[0];
            if (ReferenceEquals(param, expr2.Parameters[0]))
            {
                return Expression.Lambda<Func<T, bool>>(
                    Expression.OrElse(expr1.Body, expr2.Body), param);
            }
            return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, Expression.Invoke(expr2, param)), param);
        }

        public static async Task<string> GetImageBase()
        {
            if (ImageBaseURL.Length == 0)
            {
                return await SetImageBase();
            }
            return ImageBaseURL;
        }

        public static async Task<string> GetImageBase(string avatar)
        {
            if (ImageBaseURL.Length == 0)
            {
                await SetImageBase();
            }

            if (avatar != null)
                if (avatar.Length > 0)
                    return ImageBaseURL + avatar;
            return "";
        }

        public static async Task<string> SetImageBase()
        {
            return ImageBaseURL;
        }
    }
}
