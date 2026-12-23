namespace Morpher.WebService.V3.Polish
{
    using System.Runtime.Serialization;

    [DataContract]
    public enum Number
    {
        [EnumMember(Value = "Pojedyncza")] Singular,
        [EnumMember(Value = "Mnoga")] Plural
    }
}
