namespace Morpher.WebService.V3.Polish
{
    using System;
    using System.Diagnostics.CodeAnalysis;

    [Flags]
    [SuppressMessage("ReSharper", "StyleCop.SA1602")]
    public enum DeclensionFlags
    {
        Feminine = 1 << 0,
        Masculine = 1 << 1
    }
}
