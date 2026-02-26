
namespace Persistence
{
    public class Randomize
    {
        public int GenerateVerificationCode(int length)
        {
            Random random = new Random();
            string code = "";
            for (int i = 0; i < length; i++)
            {
                int digit = 0;
                while(digit==0)
                {
                    digit = random.Next(0, 10);
                }
                code += digit.ToString();
            }

            return int.Parse(code);
        }

        public string GeneratePassword(int length)
        {
            Random random = new Random();
            string code = "";
            for (int i = 0; i < length; i++)
            {
                int digit = random.Next(0, 10);
                code += digit.ToString();
            }

            return code;
        }

        public int GetRandomUniqueOrUsed(List<int> usedList, int min, int max)
        {
            var random = new Random();
            int totalCount = max - min + 1;

            if (usedList.Count >= totalCount)
            {
                return usedList[random.Next(usedList.Count)];
            }

            var availableNumbers = Enumerable.Range(min, totalCount).Where(x => !usedList.Contains(x)).ToList();

            return availableNumbers[random.Next(availableNumbers.Count)];
        }

    }
}
