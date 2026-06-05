using CommunityToolkit.Mvvm.ComponentModel;
using Keeply.Core.Entities;
using Keeply.Core.Enums;
using Keeply.Core.Extensions;
using Keeply.Core.Interfaces.Repositories;

namespace Keeply.ViewModels.Models
{
    public partial class ShopListItemVm : ObservableObject
    {
        private ShopListItem _item;
        private readonly IShopListRepository _repository;

        public string Id 
        {
            get => _item.Id; 
            set
            {
                _item.Id = value;
            } 
        }
        public double Amount
        {
            get => _item.Amount;
            set
            {
                _item.Amount = value;
            }
        }
        public string ProductId
        {
            get => _item.ProductId;
            set
            {
                _item.ProductId = value;
            }
        }
        public string UserId
        {
            get => _item.UserId;
            set
            {
                _item.UserId = value;
            }
        }
        public Product? Product
        {
            get => _item.Product;
            set
            {
                _item.Product = value;
            }
        }
        public DateTime AddedAt
        {
            get => _item.AddedAt;
            set
            {
                _item.AddedAt = value;
            }
        }
        public string StringMeasure
        {
            get => _item.Product?.Measure.GetDescription() ?? "?";
        }

        public ShopListItem Item
        {
            get => _item;
        }

        public ShopListItemVm(IShopListRepository repository, ShopListItem item)
        {
            _item = item;
            _repository = repository;
        }

        public bool IsChecked
        {
            get => _item.IsChecked;
            set
            {
                if (_item.IsChecked != value)
                {
                    _item.IsChecked = value;
                    OnPropertyChanged(); 
                    _ = _repository.UpdateItemCheckStatus(_item.Id);
                }
            }
        }
    }
}
