namespace Morpher.WebService.V3.Polish
{
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    [DataContract]
    public class DeclensionResult : DeclensionForms
    {
        [DataMember(Name = "rodzaj")]
        [JsonConverter(typeof(StringEnumConverter))]
        public Gender? Gender { get; set; }

        [DataMember(Name = "liczba")]
        [JsonConverter(typeof(StringEnumConverter))]
        public Number? Number { get; set; }

        [DataMember(Name = "mnoga")]
        public DeclensionForms Plural { get; set; }

        [DataMember(Name = "imię")]
        public string GivenName { get; set; }

        [DataMember(Name = "nazwisko")]
        public string Surname { get; set; }
    }
}
