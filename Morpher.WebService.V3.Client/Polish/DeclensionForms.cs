namespace Morpher.WebService.V3.Polish
{
    using System.Runtime.Serialization;

    [DataContract]
    public class DeclensionForms
    {
        [DataMember(Name = "M")] public string Nominative { get; set; }
        [DataMember(Name = "D")] public string Genitive { get; set; }
        [DataMember(Name = "C")] public string Dative { get; set; }
        [DataMember(Name = "B")] public string Accusative { get; set; }
        [DataMember(Name = "N")] public string Instrumental { get; set; }
        [DataMember(Name = "Ms")] public string Locative { get; set; }
        [DataMember(Name = "W")] public string Vocative { get; set; }
    }
}
