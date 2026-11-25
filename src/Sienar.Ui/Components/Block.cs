// ReSharper disable once CheckNamespace
namespace Sienar.Ui;

/// <summary>
/// A simple spacer tool
/// </summary>
public class Block : DynamicElement
{
	/// <inheritdoc />
	protected override string Css =>
		new CssBuilder("block")
			.AddClasses(Attributes)
			.Build();
}
