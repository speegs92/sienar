// ReSharper disable once CheckNamespace

using Microsoft.AspNetCore.Components.Rendering;

namespace Sienar.Ui;

/// <summary>
/// A button
/// </summary>
public class Button : DynamicElement
{
	/// <inheritdoc />
	protected override string Css => new CssBuilder("button")
		.AddClasses(Attributes)
		.AddClasses($"is-{Color?.GetHtmlValue()}", Color.HasValue)
		.AddClasses($"is-{Size?.GetHtmlValue()}", Size.HasValue)
		.AddClasses("is-responsive", Responsive)
		.AddClasses("is-fullwidth", Fullwidth)
		.AddClasses("is-outlined", Outlined)
		.AddClasses("is-inverted", Inverted)
		.AddClasses("is-rounded", Rounded)
		.AddClasses("is-hovered", Hovered)
		.AddClasses("is-focused", Focused)
		.AddClasses("is-active", Active)
		.AddClasses("is-loading", Loading)
		.AddClasses("is-static", Static)
		.Build();

	/// <summary>
	/// The button's theme color
	/// </summary>
	[Parameter]
	public ThemeColor? Color { get; set; }

	/// <summary>
	/// The button's size
	/// </summary>
	[Parameter]
	public Size? Size { get; set; }

	/// <summary>
	/// Whether the button is responsive
	/// </summary>
	[Parameter]
	public bool Responsive { get; set; }

	/// <summary>
	/// Whether the button is fullwidth
	/// </summary>
	[Parameter]
	public bool Fullwidth { get; set; }

	/// <summary>
	/// Whether the button is outlined
	/// </summary>
	[Parameter]
	public bool Outlined { get; set; }

	/// <summary>
	/// Whether the button is inverted
	/// </summary>
	[Parameter]
	public bool Inverted { get; set; }

	/// <summary>
	/// Whether the button is rounded
	/// </summary>
	[Parameter]
	public bool Rounded { get; set; }

	/// <summary>
	/// Whether the button is hovered
	/// </summary>
	[Parameter]
	public bool Hovered { get; set; }

	/// <summary>
	/// Whether the button is focused
	/// </summary>
	[Parameter]
	public bool Focused { get; set; }

	/// <summary>
	/// Whether the button is active
	/// </summary>
	[Parameter]
	public bool Active { get; set; }

	/// <summary>
	/// Whether the button is loading
	/// </summary>
	[Parameter]
	public bool Loading { get; set; }

	/// <summary>
	/// Whether the button is static
	/// </summary>
	[Parameter]
	public bool Static { get; set; }

	/// <summary>
	/// The target for the underlying link
	/// </summary>
	/// <remarks>
	/// If this value is <see langword="null"/>, the button renders as a <c>&lt;button&gt;</c>.
	/// </remarks>
	[Parameter]
	public string? Href { get; set; }

	/// <inheritdoc />
	protected override void BuildRenderTree(RenderTreeBuilder builder)
	{
		Tag ??= string.IsNullOrEmpty(Href) ? "button" : "a";
		base.BuildRenderTree(builder);
	}
}