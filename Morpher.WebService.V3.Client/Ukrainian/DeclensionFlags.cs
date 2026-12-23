namespace Morpher.WebService.V3.Ukrainian
{
    using System;
    using System.Diagnostics.CodeAnalysis;

    [Flags]
    [SuppressMessage("ReSharper", "StyleCop.SA1602")]
    public enum DeclensionFlags
    {
        Feminine = 1 << 2,
        Masculine = 1 << 3
    }
}
