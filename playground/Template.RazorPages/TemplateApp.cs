namespace Template.RazorPages;

public class TemplateApp : BlazorApp
{
	public TemplateApp()
	{
		RoutableAssemblies.Add(typeof(TemplateApp).Assembly);
	}
}
