// ReSharper disable once CheckNamespace
namespace Sienar.Ui;

/// <summary>
/// A delete button
/// </summary>
public class Delete : DynamicElement
{
	/// <inheritdoc />
	protected override string Css => new CssBuilder("delete")
		.AddClasses(Attributes)
		.AddClasses($"is-{Size?.GetHtmlValue()}", Size.HasValue)
		.Build();

	/// <summary>
	/// The delete button's size
	/// </summary>
	[Parameter]
	public Size? Size { get; set; }

	/// <summary>
	/// Creates a new instance of <c>Delete</c>
	/// </summary>
	public Delete() => HasChildContent = false;
}