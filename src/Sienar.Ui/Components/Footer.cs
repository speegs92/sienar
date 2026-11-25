// ReSharper disable once CheckNamespace
namespace Sienar.Ui;

/// <summary>
/// A footer
/// </summary>
public class Footer : DynamicElement
{
	/// <inheritdoc />
	protected override string Css
		=> new CssBuilder("footer")
			.AddClasses(Attributes)
			.Build();

	/// <summary>
	/// Creates a new instance of <c>Footer</c>
	/// </summary>
	public Footer() => DefaultTag = "footer";
}