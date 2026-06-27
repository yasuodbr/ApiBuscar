using TesteApi.ViewModels;

namespace TesteApi.Views;

public partial class PostsView : ContentPage
{
	public PostsView()
	{
		InitializeComponent();
		this.BindingContext = new PostagemViewModel();
	}
}