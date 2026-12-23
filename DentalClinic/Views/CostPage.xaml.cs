using DentalClinic.Data;
using DentalClinic.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DentalClinic.Views;

public class BasketItem : INotifyPropertyChanged
{
    public Service Service { get; set; } = null!;

    private int _qty = 1;
    public int Quantity
    {
        get => _qty;
        set
        {
            _qty = Math.Max(1, value);
            OnChanged(nameof(Quantity));
            OnChanged(nameof(Sum));
        }
    }
    public decimal Sum => Service.Price * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;
    void OnChanged(string n) => PropertyChanged?.Invoke(this, new(n));
}

public partial class CostPage : UserControl
{
    private readonly ObservableCollection<BasketItem> _basket = new();

    public CostPage()
    {
        InitializeComponent();
        BasketGrid.ItemsSource = _basket;
        _basket.CollectionChanged += (_, _) => UpdateTotal();
        LoadServices();
    }

    private void LoadServices()
    {
        using var db = new ClinicContext();
        ServiceList.ItemsSource = db.Services.ToList();
    }

    private void ServiceList_MouseDoubleClick(object s,
        System.Windows.Input.MouseButtonEventArgs e)
    {
        if (ServiceList.SelectedItem is not Service sv) return;
        var existing = _basket.FirstOrDefault(b => b.Service.Id == sv.Id);
        if (existing != null) existing.Quantity++;
        else _basket.Add(new BasketItem { Service = sv });
        BasketGrid.Items.Refresh();
        UpdateTotal();
    }

    private void Clear_Click(object s, RoutedEventArgs e)
    {
        _basket.Clear();
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        var total = _basket.Sum(b => b.Sum);
        TotalText.Text = $"Итого: {total:N2} ₽";
    }
}