namespace Sienar.Ui;

/// <summary>
/// The Sienar-supported breakpoints
/// </summary>
public enum Breakpoint
{
	/// <summary>
	/// The phone-sized breakpoint
	/// </summary>
	[HtmlValue("mobile")]
	Mobile,

	/// <summary>
	/// The tablet-sized breakpoint
	/// </summary>
	[HtmlValue("tablet")]
	Tablet,

	/// <summary>
	/// The small desktop-sized breakpoint
	/// </summary>
	[HtmlValue("desktop")]
	Desktop,

	/// <summary>
	/// The widescreen-sized breakpoint
	/// </summary>
	[HtmlValue("widescreen")]
	Widescreen,

	/// <summary>
	/// The full-HD-sized breakpoint
	/// </summary>
	[HtmlValue("fullhd")]
	FullHd
}
