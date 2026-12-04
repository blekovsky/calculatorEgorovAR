using System.Linq;

namespace Calculator
{
    public static class InputValidator
    {
        public static bool IsValidChar(char c)
        {
            return char.IsDigit(c) || "+-*/,.()".Contains(c);
        }

        public static bool CanAddDecimal(string currentText)
        {
            int lastOperatorIndex = currentText.LastIndexOfAny(new char[] { '+', '-', '*', '/' });
            string currentNumber = lastOperatorIndex == -1 ? currentText : currentText.Substring(lastOperatorIndex + 1);

            return !currentNumber.Contains(",") && !currentNumber.Contains(".");
        }
    }
}