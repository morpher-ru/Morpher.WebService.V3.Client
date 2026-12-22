namespace Morpher.WebService.V3.Polish
{
    using System.Runtime.Serialization;

    [DataContract]
    public class NumberSpellingResult
    {
        [DataMember(Name = "n")]
        public DeclensionForms NumberDeclension { get; set; }

        [DataMember(Name = "unit")]
        public DeclensionForms UnitDeclension { get; set; }
    }
}
