namespace Sienar.Ui;

/// <summary>
/// The Sienar-supported theme colors
/// </summary>
public enum ThemeColor
{
	/// <summary>
	/// The primary app theme color
	/// </summary>
	[HtmlValue("primary")]
	Primary,

	/// <summary>
	/// The hyperlink theme color
	/// </summary>
	[HtmlValue("link")]
	Link,

	/// <summary>
	/// The theme color used to indicate a successful action
	/// </summary>
	[HtmlValue("success")]
	Success,

	/// <summary>
	/// The theme color used to relate information
	/// </summary>
	[HtmlValue("info")]
	Info,

	/// <summary>
	/// The theme color used to warn the user of elevated risk
	/// </summary>
	[HtmlValue("warning")]
	Warning,

	/// <summary>
	/// The theme color used to warn the user of imminent danger
	/// </summary>
	[HtmlValue("danger")]
	Danger,

	/// <summary>
	/// The white color
	/// </summary>
	[HtmlValue("white")]
	White,

	/// <summary>
	/// The black color
	/// </summary>
	[HtmlValue("black")]
	Black,

	/// <summary>
	/// The light color
	/// </summary>
	[HtmlValue("light")]
	Light,

	/// <summary>
	/// The dark color
	/// </summary>
	[HtmlValue("dark")]
	Dark
}
