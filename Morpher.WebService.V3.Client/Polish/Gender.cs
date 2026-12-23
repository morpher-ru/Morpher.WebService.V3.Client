namespace Morpher.WebService.V3.Polish
{
    using System.Runtime.Serialization;

    [DataContract]
    public enum Gender
    {
        [EnumMember(Value = "Męskoosobowy")] MasculinePersonal,
        [EnumMember(Value = "Męskozwierzęcy")] MasculineAnimate,
        [EnumMember(Value = "Męskorzeczowy")] MasculineInanimate,
        [EnumMember(Value = "Żeński")] Feminine,
        [EnumMember(Value = "Nijaki")] Neuter
    }
}
