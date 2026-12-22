namespace Morpher.WebService.V3.Polish
{
    using System;

    public class Client
    {
        readonly Func<MyWebClient> _newClient;

        internal Client(Func<MyWebClient> newClient)
        {
            _newClient = newClient;
        }

        public DeclensionResult Parse(string lemma, DeclensionFlags? flags = null)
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
                    var declensionResult = client.GetObject<DeclensionResult>("/polish/declension");

                    declensionResult.Nominative = lemma;

                    return declensionResult;
                }
                catch (UnknownResponseException e)
                {
                    switch (e.Status)
                    {
                        case 496: throw new ArgumentNotPolishException(nameof(lemma));
                        case 494: throw new InvalidFlagsException(nameof(flags));
                    }

                    throw;
                }
            }
        }
    }
}
