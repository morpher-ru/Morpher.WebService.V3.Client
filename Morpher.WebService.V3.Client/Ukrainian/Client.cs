using System;
using System.Net;
using Morpher.WebService.V3.Russian;

namespace Morpher.WebService.V3.Ukrainian
{
    using System.Globalization;

    public class Client
    {
        readonly Func<MyWebClient> _newClient;

        internal Client(Func<MyWebClient> newClient)
        {
            _newClient = newClient;
            UserDict = new UserDict(_newClient);
        }

        public UserDict UserDict { get; }

        public DeclensionResult Parse(string lemma)
        {
            return Parse(lemma, null);
        }

        public DeclensionResult Parse(string lemma, DeclensionFlags? flags)
        {
            if (string.IsNullOrWhiteSpace(lemma))
            {
                throw new ArgumentEmptyException(nameof(lemma));
            }
            
            using (var client = _newClient())
            {
                if (flags != null)
                {
                    client.AddParam("flags", flags.ToString().Replace(" ", string.Empty));
                }

                client.AddParam("s", lemma);

                try
                {
                    var declensionResult = client.GetObject<DeclensionResult>("/ukrainian/declension");

                    declensionResult.Nominative = lemma;

                    return declensionResult;
                }
                catch (UnknownResponseException e) when (e.Status == 494)
                {
                    throw new InvalidFlagsException(nameof(flags));
                }
                catch (UnknownResponseException e) when (e.Status == 496)
                {
                    throw new ArgumentNotUkrainianException(nameof(lemma));
                }
            }
        }

        public NumberSpellingResult Spell(decimal number, string unit)
        {
            if (string.IsNullOrWhiteSpace(unit))
            {
                throw new ArgumentEmptyException(nameof(unit));
            }

            using (var client = _newClient())
            {
                client.AddParam("n", number.ToString(CultureInfo.InvariantCulture));
                client.AddParam("unit", unit);

                return client.GetObject<NumberSpellingResult>("/ukrainian/spell");
            }
        }
    }
}
