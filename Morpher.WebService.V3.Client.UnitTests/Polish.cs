namespace Morpher.WebService.V3.Client.UnitTests
{
    using System;
    using System.Collections.Specialized;
    using System.Globalization;
    using System.Net;
    using System.Threading;
    using Moq;
    using NUnit.Framework;
    using V3.Polish;

    [TestFixture]
    public class Polish
    {
        const string FullResponse = @"
{
    ""D"": ""genitive"",
    ""C"": ""dative"",
    ""B"": ""accusative"",
    ""N"": ""instrumental"",
    ""Ms"": ""locative"",
    ""W"": ""vocative"",
    ""rodzaj"": ""Żeński"",
    ""liczba"": ""Pojedyncza"",
    ""mnoga"": {
        ""M"": ""plural nominative"",
        ""D"": ""plural genitive"",
        ""C"": ""plural dative"",
        ""B"": ""plural accusative"",
        ""N"": ""plural instrumental"",
        ""Ms"": ""plural locative"",
        ""W"": ""plural vocative""
    },
    ""imi\u0119"": ""given name"",
    ""nazwisko"": ""surname""
}";

        const string MinimalResponse = @"
{
    ""D"": ""genitive"",
    ""C"": ""dative"",
    ""B"": ""accusative"",
    ""N"": ""instrumental"",
    ""Ms"": ""locative"",
    ""W"": ""vocative""
}";

        const string SpellResponse = @"
{
    ""n"": {
        ""M"": ""number nominative"",
        ""D"": ""number genitive"",
        ""C"": ""number dative"",
        ""B"": ""number accusative"",
        ""N"": ""number instrumental"",
        ""Ms"": ""number locative"",
        ""W"": ""number vocative""
    },
    ""unit"": {
        ""M"": ""unit nominative"",
        ""D"": ""unit genitive"",
        ""C"": ""unit dative"",
        ""B"": ""unit accusative"",
        ""N"": ""unit instrumental"",
        ""Ms"": ""unit locative"",
        ""W"": ""unit vocative""
    }
}";

        static Mock<IWebClient> WebClientReturning(string response, NameValueCollection @params = null)
        {
            var webClient = new Mock<IWebClient>();
            webClient.Setup(client => client.QueryString).Returns(@params ?? new NameValueCollection());
            webClient.Setup(client => client.DownloadString(It.IsAny<string>())).Returns(response);
            return webClient;
        }

        static DeclensionResult Parse(string response, string lemma = "lemma")
        {
            var morpherClient = MockClientHelpers.NewMorpherClientInject(WebClientReturning(response).Object);
            return morpherClient.Polish.Parse(lemma);
        }

        [Test]
        public void Parse_FullResponse()
        {
            DeclensionResult result = Parse(FullResponse);

            Assert.AreEqual("lemma", result.Nominative);
            Assert.AreEqual("genitive", result.Genitive);
            Assert.AreEqual("dative", result.Dative);
            Assert.AreEqual("accusative", result.Accusative);
            Assert.AreEqual("instrumental", result.Instrumental);
            Assert.AreEqual("locative", result.Locative);
            Assert.AreEqual("vocative", result.Vocative);
            Assert.AreEqual(Gender.Feminine, result.Gender);
            Assert.AreEqual(Number.Singular, result.Number);
            Assert.AreEqual("given name", result.GivenName);
            Assert.AreEqual("surname", result.Surname);

            Assert.IsNotNull(result.Plural);
            Assert.AreEqual("plural nominative", result.Plural.Nominative);
            Assert.AreEqual("plural genitive", result.Plural.Genitive);
            Assert.AreEqual("plural dative", result.Plural.Dative);
            Assert.AreEqual("plural accusative", result.Plural.Accusative);
            Assert.AreEqual("plural instrumental", result.Plural.Instrumental);
            Assert.AreEqual("plural locative", result.Plural.Locative);
            Assert.AreEqual("plural vocative", result.Plural.Vocative);
        }

        [Test]
        public void Parse_NoPlural()
        {
            DeclensionResult result = Parse(@"{ ""D"": ""genitive"", ""liczba"": ""Mnoga"" }");

            Assert.AreEqual("genitive", result.Genitive);
            Assert.IsNull(result.Plural);
        }

        [Test]
        public void Parse_NoGenderAndNoNames()
        {
            DeclensionResult result = Parse(MinimalResponse);

            Assert.IsNull(result.Gender);
            Assert.IsNull(result.Number);
            Assert.IsNull(result.GivenName);
            Assert.IsNull(result.Surname);
        }

        [TestCase("Męskoosobowy", Gender.MasculinePersonal)]
        [TestCase("Męskozwierzęcy", Gender.MasculineAnimate)]
        [TestCase("Męskorzeczowy", Gender.MasculineInanimate)]
        [TestCase("Żeński", Gender.Feminine)]
        [TestCase("Nijaki", Gender.Neuter)]
        public void Parse_Gender(string value, Gender expected)
        {
            DeclensionResult result = Parse(@"{ ""rodzaj"": """ + value + @""" }");

            Assert.AreEqual(expected, result.Gender);
        }

        [TestCase("Pojedyncza", Number.Singular)]
        [TestCase("Mnoga", Number.Plural)]
        public void Parse_Number(string value, Number expected)
        {
            DeclensionResult result = Parse(@"{ ""liczba"": """ + value + @""" }");

            Assert.AreEqual(expected, result.Number);
        }

        [TestCase(DeclensionFlags.Masculine, "Masculine")]
        [TestCase(DeclensionFlags.Feminine, "Feminine")]
        [TestCase(DeclensionFlags.Feminine | DeclensionFlags.Masculine, "Feminine%2CMasculine")]
        public void Parse_SendsFlags(DeclensionFlags flags, string expected)
        {
            var @params = new NameValueCollection();
            var morpherClient = MockClientHelpers.NewMorpherClientInject(
                WebClientReturning(MinimalResponse, @params).Object);

            morpherClient.Polish.Parse("lemma", flags);

            Assert.AreEqual(expected, @params.Get("flags"));
        }

        [Test]
        public void Parse_RequestPathAndUrlEncoding()
        {
            var @params = new NameValueCollection();
            var webClient = WebClientReturning(MinimalResponse, @params);
            var morpherClient = MockClientHelpers.NewMorpherClientInject(webClient.Object);

            morpherClient.Polish.Parse("Skłodowska");

            webClient.Verify(client => client.DownloadString("http://ws3.morpher.ru/polish/declension"), Times.Once());
            Assert.AreEqual("Sk%C5%82odowska", @params.Get("s"));
            Assert.AreEqual("json", @params.Get("format"));
            Assert.IsNull(@params.Get("flags"));
        }

        [Test]
        public void Parse_NotPolish()
        {
            MorpherClient morpherClient = MockClientHelpers.ExceptionClient("{}", (HttpStatusCode)496);

            var exception = Assert.Throws<ArgumentNotPolishException>(() => morpherClient.Polish.Parse("тест"));

            Assert.AreEqual("lemma", exception.ParameterName);
            Assert.AreEqual("Не найдено польских слов.", exception.Message);
        }

        [Test]
        public void Parse_InvalidFlags()
        {
            MorpherClient morpherClient = MockClientHelpers.ExceptionClient("{}", (HttpStatusCode)494);

            var exception = Assert.Throws<InvalidFlagsException>(
                () => morpherClient.Polish.Parse("lemma", (DeclensionFlags)0));

            Assert.AreEqual("flags", exception.ParameterName);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Parse_Blank(string lemma)
        {
            var webClient = new Mock<IWebClient>();
            var morpherClient = MockClientHelpers.NewMorpherClientInject(webClient.Object);

            Assert.Throws<ArgumentEmptyException>(() => morpherClient.Polish.Parse(lemma));

            webClient.Verify(client => client.DownloadString(It.IsAny<string>()), Times.Never());
        }

        [Test]
        public void Spell_FullResponse()
        {
            var morpherClient = MockClientHelpers.NewMorpherClientInject(WebClientReturning(SpellResponse).Object);

            NumberSpellingResult result = morpherClient.Polish.Spell(5, "książka");

            AssertForms("number", result.NumberDeclension);
            AssertForms("unit", result.UnitDeclension);
        }

        static void AssertForms(string prefix, DeclensionForms forms)
        {
            Assert.IsNotNull(forms);
            Assert.AreEqual(prefix + " nominative", forms.Nominative);
            Assert.AreEqual(prefix + " genitive", forms.Genitive);
            Assert.AreEqual(prefix + " dative", forms.Dative);
            Assert.AreEqual(prefix + " accusative", forms.Accusative);
            Assert.AreEqual(prefix + " instrumental", forms.Instrumental);
            Assert.AreEqual(prefix + " locative", forms.Locative);
            Assert.AreEqual(prefix + " vocative", forms.Vocative);
        }

        [Test]
        public void Spell_RequestPathAndUrlEncoding()
        {
            var @params = new NameValueCollection();
            var webClient = WebClientReturning(SpellResponse, @params);
            var morpherClient = MockClientHelpers.NewMorpherClientInject(webClient.Object);

            morpherClient.Polish.Spell(5, "książka & co");

            webClient.Verify(client => client.DownloadString("http://ws3.morpher.ru/polish/spell"), Times.Once());
            Assert.AreEqual("5", @params.Get("n"));
            Assert.AreEqual("ksi%C4%85%C5%BCka%20%26%20co", @params.Get("unit"));
            Assert.AreEqual("json", @params.Get("format"));
        }

        [Test]
        public void Spell_SendsNumberWithDecimalPointUnderCommaCulture()
        {
            var @params = new NameValueCollection();
            var morpherClient = MockClientHelpers.NewMorpherClientInject(
                WebClientReturning(SpellResponse, @params).Object);
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;

            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("pl-PL");
                Assert.AreEqual(",", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

                morpherClient.Polish.Spell(-1234.5m, "książka");
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }

            Assert.AreEqual("-1234.5", @params.Get("n"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Spell_BlankUnit(string unit)
        {
            var webClient = new Mock<IWebClient>();
            var morpherClient = MockClientHelpers.NewMorpherClientInject(webClient.Object);

            var exception = Assert.Throws<ArgumentEmptyException>(() => morpherClient.Polish.Spell(5, unit));

            Assert.AreEqual("unit", exception.ParameterName);
            webClient.Verify(client => client.DownloadString(It.IsAny<string>()), Times.Never());
        }

        [Test]
        public void Spell_NotPolish()
        {
            MorpherClient morpherClient = MockClientHelpers.ExceptionClient("{}", (HttpStatusCode)496);

            var exception = Assert.Throws<ArgumentNotPolishException>(() => morpherClient.Polish.Spell(5, "тест"));

            Assert.AreEqual("unit", exception.ParameterName);
        }

        [Test]
        public void Spell_OtherClientError()
        {
            MorpherClient morpherClient = MockClientHelpers.ExceptionClient("error body", (HttpStatusCode)400);

            var exception = Assert.Catch<Exception>(() => morpherClient.Polish.Spell(5, "unit"));

            Assert.AreEqual("UnknownResponseException", exception.GetType().Name);
            StringAssert.Contains("400", exception.Message);
        }
    }
}
