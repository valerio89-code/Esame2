namespace Esame2;

[QueryProperty("Item", "Item")]
public partial class ProductPage : ContentPage
{
    public Product Item
    {
        get => BindingContext as Product;
        set => BindingContext = value;
    }
    public ProductPage()
	{
		InitializeComponent();
	}
}