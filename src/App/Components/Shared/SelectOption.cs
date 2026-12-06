using System.Diagnostics.CodeAnalysis;

namespace Craftsman.Components.Shared;

[ExcludeFromCodeCoverage]
public sealed record SelectOption(string Value, string Text, bool Selected = false);
