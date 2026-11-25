// ReSharper disable once CheckNamespace
namespace Sienar.Ui;

/// <summary>
/// A wrapper for WYSIWYG content
/// </summary>
public class Content : DynamicElement
{
	/// <inheritdoc />
	protected override string Css =>
		new CssBuilder("content")
			.AddClasses(Attributes)
			.Build();
}
