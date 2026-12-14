namespace Practica13_14_15
{
    public class InputValidator
    {
        public bool TryParseSize(string text, out int value, int min = 1, int max = 30)
        {
            return int.TryParse(text, out value) && value >= min && value <= max;
        }

        public bool TryParseInt(string text, out int value)
        {
            return int.TryParse(text, out value);
        }
    }
}
