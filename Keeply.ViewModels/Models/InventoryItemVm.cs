using Keeply.Core.Entities;

namespace Keeply.ViewModels.Models;

public class EntryInventoryItemVm : BaseViewModel
{
    private bool _dontSpecifyManufactured;
    private bool _dontSpecifyExpires;
    private DateTime? _tempManufacturedAt;
    private DateTime? _tempExpiresAt;

    public InventoryItem Source { get; }

    public Product? Product => Source.Product;
    public string ProductId => Source.ProductId;
    public string UserId => Source.UserId;

    public double InitialQuantity
    {
        get => Source.InitialQuantity;
        set { Source.InitialQuantity = value; Source.CurrentQuantity = value; OnPropertyChanged(); }
    }

    public DateTime? ManufacturedAt
    {
        get => Source.ManufacturedAt;
        set { Source.ManufacturedAt = value; OnPropertyChanged(); }
    }

    public DateTime? ExpiresAt
    {
        get => Source.ExpiresAt;
        set { Source.ExpiresAt = value; OnPropertyChanged(); }
    }

    public bool DontSpecifyManufactured
    {
        get => _dontSpecifyManufactured;
        set
        {
            if (SetProperty(ref _dontSpecifyManufactured, value))
            {
                if (value)
                {
                    _tempManufacturedAt = ManufacturedAt; 
                    ManufacturedAt = null;
                }
                else
                {
                    ManufacturedAt = _tempManufacturedAt ?? DateTime.Now; 
                }
                OnPropertyChanged(nameof(IsManufacturedEnabled));
            }
        }
    }

    public bool DontSpecifyExpires
    {
        get => _dontSpecifyExpires;
        set
        {
            if (SetProperty(ref _dontSpecifyExpires, value))
            {
                if (value)
                {
                    _tempExpiresAt = ExpiresAt;
                    ExpiresAt = null;
                }
                else
                {
                    ExpiresAt = _tempExpiresAt ?? DateTime.Now.AddDays(7);
                }
                OnPropertyChanged(nameof(IsExpiryEnabled));
            }
        }
    }

    public bool IsManufacturedEnabled => !DontSpecifyManufactured;
    public bool IsExpiryEnabled => !DontSpecifyExpires;

    public EntryInventoryItemVm(InventoryItem source)
    {
        Source = source;
        _dontSpecifyManufactured = source.ManufacturedAt == null;
        _dontSpecifyExpires = source.ExpiresAt == null;
    }
}