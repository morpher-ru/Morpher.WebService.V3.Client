namespace Morpher.WebService.V3.Polish
{
    using System.Runtime.Serialization;

    [DataContract]
    public enum Gender
    {
        [EnumMember(Value = "Męski")] Masculine,
        [EnumMember(Value = "Żeński")] Feminine,
        [EnumMember(Value = "Nijaki")] Neuter,
        [EnumMember(Value = "Mnoga")] Plural
    }
}
