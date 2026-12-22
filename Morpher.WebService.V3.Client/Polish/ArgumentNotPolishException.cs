namespace Morpher.WebService.V3.Polish
{
    public class ArgumentNotPolishException : InvalidArgumentException
    {
        public override string Message =>
            "Не найдено польских слов.";

        public ArgumentNotPolishException(string parameterName)
            : base(parameterName)
        {
        }
    }
}
