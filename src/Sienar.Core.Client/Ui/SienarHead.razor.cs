namespace Sienar.Ui;

/// <summary>
/// Renders the head content, including meta, style, and script provider content
/// </summary>
public partial class SienarHead
{
	/// <summary>
	/// The Blazor app
	/// </summary>
	[CascadingParameter]
	public BlazorApp App { get; set; } = null!;
}
