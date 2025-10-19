using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using POS_System.Data.Entities;

namespace POS_System.Views;

public sealed partial class ProductWindow : Window
{
    public Product? Product { get; private set; }
    public bool DialogResult { get; private set; }
    private readonly bool _isEditMode;
    private readonly List<Category> _categories;

    public ProductWindow(List<Category> categories, Product? product = null)
    {
        this.InitializeComponent();
        _categories = categories;
        _isEditMode = product != null;
        
        // Set window size and maximize
        this.SetWindowSize(800, 700);
        this.MaximizeWindow();
        
        // Load categories
        CategoryComboBox.ItemsSource = _categories;
        
        if (_isEditMode && product != null)
        {
            Title = "Edit Product";
            LoadProductData(product);
        }
        else
        {
            Title = "Add Product";
            if (_categories.Any())
            {
                CategoryComboBox.SelectedIndex = 0;
            }
        }
        
        // Center the window
        this.CenterOnScreen();
    }

    private void LoadProductData(Product product)
    {
        Product = product;
        NameTextBox.Text = product.Name;
        DescriptionTextBox.Text = product.Description ?? "";
        PriceBox.Value = (double)product.Price;
        StockQuantityBox.Value = product.StockQuantity;
        SKUTextBox.Text = product.SKU ?? "";
        BarcodeTextBox.Text = product.Barcode ?? "";
        ReorderLevelBox.Value = product.ReorderPoint ?? 0;
        CostPriceBox.Value = (double)(product.CostPrice ?? 0);
        
        // Set category
        var category = _categories.FirstOrDefault(c => c.Id == product.CategoryId);
        if (category != null)
        {
            CategoryComboBox.SelectedItem = category;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            ShowError("Product name is required.");
            return;
        }

        if (PriceBox.Value <= 0)
        {
            ShowError("Price must be greater than 0.");
            return;
        }

        if (CategoryComboBox.SelectedItem == null)
        {
            ShowError("Please select a category.");
            return;
        }

        var selectedCategory = (Category)CategoryComboBox.SelectedItem;

        if (_isEditMode && Product != null)
        {
            // Update existing product
            Product.Name = NameTextBox.Text.Trim();
            Product.Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim();
            Product.Price = (decimal)PriceBox.Value;
            Product.CategoryId = selectedCategory.Id;
            Product.StockQuantity = (int)StockQuantityBox.Value;
            Product.SKU = string.IsNullOrWhiteSpace(SKUTextBox.Text) ? null : SKUTextBox.Text.Trim();
            Product.Barcode = string.IsNullOrWhiteSpace(BarcodeTextBox.Text) ? null : BarcodeTextBox.Text.Trim();
            Product.ReorderPoint = (int)ReorderLevelBox.Value;
            Product.CostPrice = (decimal)CostPriceBox.Value;
            Product.UpdatedAt = DateTime.Now;
        }
        else
        {
            // Create new product
            Product = new Product
            {
                Name = NameTextBox.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim(),
                Price = (decimal)PriceBox.Value,
                CategoryId = selectedCategory.Id,
                StockQuantity = (int)StockQuantityBox.Value,
                SKU = string.IsNullOrWhiteSpace(SKUTextBox.Text) ? null : SKUTextBox.Text.Trim(),
                Barcode = string.IsNullOrWhiteSpace(BarcodeTextBox.Text) ? null : BarcodeTextBox.Text.Trim(),
                ReorderPoint = (int)ReorderLevelBox.Value,
                CostPrice = (decimal)CostPriceBox.Value,
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
        }

        DialogResult = true;
        this.Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        this.Close();
    }

    private async void ShowError(string message)
    {
        var dialog = new ContentDialog
        {
            Title = "Error",
            Content = message,
            CloseButtonText = "OK",
            XamlRoot = this.Content.XamlRoot
        };
        await dialog.ShowAsync();
    }
}

public static class WindowExtensions
{
    public static void SetWindowSize(this Window window, int width, int height)
    {
        var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
        
        if (appWindow != null)
        {
            appWindow.Resize(new Windows.Graphics.SizeInt32(width, height));
        }
    }
    
    public static void MaximizeWindow(this Window window)
    {
        var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
        
        if (appWindow != null)
        {
            var presenter = appWindow.Presenter as Microsoft.UI.Windowing.OverlappedPresenter;
            presenter?.Maximize();
        }
    }
    
    public static void CenterOnScreen(this Window window)
    {
        var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
        
        if (appWindow != null)
        {
            var displayArea = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId, Microsoft.UI.Windowing.DisplayAreaFallback.Nearest);
            if (displayArea != null)
            {
                var centerX = (displayArea.WorkArea.Width - appWindow.Size.Width) / 2;
                var centerY = (displayArea.WorkArea.Height - appWindow.Size.Height) / 2;
                appWindow.Move(new Windows.Graphics.PointInt32(centerX, centerY));
            }
        }
    }
}