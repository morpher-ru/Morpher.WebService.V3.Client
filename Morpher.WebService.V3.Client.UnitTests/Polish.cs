namespace Morpher.WebService.V3.Client.UnitTests
{
    using System;
    using System.Collections.Specialized;
    using System.Net;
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
            DeclensionResult result = Parse(@"{ ""D"": ""genitive"", ""rodzaj"": ""Mnoga"" }");

            Assert.AreEqual("genitive", result.Genitive);
            Assert.IsNull(result.Plural);
        }

        [Test]
        public void Parse_NoGenderAndNoNames()
        {
            DeclensionResult result = Parse(MinimalResponse);

            Assert.IsNull(result.Gender);
            Assert.IsNull(result.GivenName);
            Assert.IsNull(result.Surname);
        }

        [TestCase("Męski", Gender.Masculine)]
        [TestCase("Żeński", Gender.Feminine)]
        [TestCase("Nijaki", Gender.Neuter)]
        [TestCase("Mnoga", Gender.Plural)]
        public void Parse_Gender(string value, Gender expected)
        {
            DeclensionResult result = Parse(@"{ ""rodzaj"": """ + value + @""" }");

            Assert.AreEqual(expected, result.Gender);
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
    }
}
