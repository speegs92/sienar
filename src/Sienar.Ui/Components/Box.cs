// ReSharper disable once CheckNamespace
namespace Sienar.Ui;

/// <summary>
/// A simple container with a neutral background and box shadow
/// </summary>
public class Box : DynamicElement
{
	/// <inheritdoc />
	protected override string Css =>
		new CssBuilder("box")
			.AddClasses(Attributes)
			.Build();
}
