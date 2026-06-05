using Keeply.ViewModels.Containers; 
namespace Keeply.UI.Selectors;
public class MainViewSelector : DataTemplateSelector
{
    public DataTemplate ShopTemplate { get; set; }
    public DataTemplate InventoryTemplate { get; set; }
    public DataTemplate ProfileTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        // Теперь item — это объект PageContainer
        if (item is PageContainer page)
        {
            return page.Name switch
            {
                "ShopList" => ShopTemplate,
                "Inventory" => InventoryTemplate,
                "Profile" => ProfileTemplate,
                _ => ShopTemplate
            };
        }
        return ShopTemplate;
    }
}