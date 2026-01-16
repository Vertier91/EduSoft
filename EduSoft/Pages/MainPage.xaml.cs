using EduSoft.Models;
using EduSoft.PageModels;

namespace EduSoft.Pages;

public partial class MainPage : ContentPage
{
	public MainPage(MainPageModel model)
	{
		InitializeComponent();
		BindingContext = model;
	}
}