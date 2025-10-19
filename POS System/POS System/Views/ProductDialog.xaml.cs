using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml.Controls;
using POS_System.Data.Entities;

namespace POS_System.Views;

public sealed partial class ProductDialog : ContentDialog
{
    public Product? Product { get; private set; }
    private readonly bool _isEditMode;
    private readonly List<Category> _categories;

    public ProductDialog(List<Category> categories, Product? product = null)
    {
        this.InitializeComponent();
        _categories = categories;
        _isEditMode = product != null;
        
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

    private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            args.Cancel = true;
            return;
        }

        if (PriceBox.Value <= 0)
        {
            args.Cancel = true;
            return;
        }

        if (CategoryComboBox.SelectedItem == null)
        {
            args.Cancel = true;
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
    }
}