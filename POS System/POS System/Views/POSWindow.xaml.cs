using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using POS_System.Data.Entities;
using POS_System.Services;

namespace POS_System.Views;

public sealed partial class POSWindow : Window
{
    private readonly User _currentUser;
    private readonly IProductService _productService;
    private readonly ISalesService _salesService;
    private readonly ICustomerService _customerService;
    
    private ObservableCollection<Product> _products = new();
    private ObservableCollection<CartItem> _cartItems = new();
    private string _selectedCategory = "All";

    public POSWindow(User currentUser)
    {
        this.InitializeComponent();
        _currentUser = currentUser;
        
        // Maximize window
        this.MaximizeWindow();
        
        var services = ((App)Application.Current).Services;
        _productService = services.GetRequiredService<IProductService>();
        _salesService = services.GetRequiredService<ISalesService>();
        _customerService = services.GetRequiredService<ICustomerService>();
        
        ProductsGridView.ItemsSource = _products;
        
        WelcomeText.Text = $"Welcome, {_currentUser.Username}";
        DateText.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        OrderNumberText.Text = $"#ORD{DateTime.Now:MMddHHmm}";
        
        LoadProductsAsync();
        LoadCustomersAsync();
        UpdateCategoryButtons();
    }

    private async void LoadProductsAsync()
    {
        try
        {
            var products = await _productService.GetAllProductsAsync();
            _products.Clear();
            
            var filteredProducts = _selectedCategory == "All" 
                ? products.Where(p => p.IsActive)
                : products.Where(p => p.IsActive && p.Category?.Name == _selectedCategory);
                
            foreach (var product in filteredProducts)
            {
                _products.Add(product);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading products: {ex.Message}");
        }
    }
    
    private async void LoadCustomersAsync()
    {
        try
        {
            var customers = await _customerService.GetAllCustomersAsync();
            CustomerComboBox.ItemsSource = customers.Where(c => c.IsActive).ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading customers: {ex.Message}");
        }
    }

    private void AllCategoriesButton_Click(object sender, RoutedEventArgs e)
    {
        _selectedCategory = "All";
        UpdateCategoryButtons();
        LoadProductsAsync();
    }
    
    private void CategoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string category)
        {
            _selectedCategory = category;
            UpdateCategoryButtons();
            LoadProductsAsync();
        }
    }
    
    private void UpdateCategoryButtons()
    {
        // Reset all buttons to default style
        var defaultBrush = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        var defaultForeground = new SolidColorBrush(Microsoft.UI.Colors.Gray);
        var activeBrush = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 107, 53));
        var activeForeground = new SolidColorBrush(Microsoft.UI.Colors.White);
        
        AllCategoriesButton.Background = _selectedCategory == "All" ? activeBrush : defaultBrush;
        AllCategoriesButton.Foreground = _selectedCategory == "All" ? activeForeground : defaultForeground;
        
        HeadsetButton.Background = defaultBrush;
        ShoesButton.Background = defaultBrush;
        MobilesButton.Background = defaultBrush;
        WatchesButton.Background = defaultBrush;
        LaptopsButton.Background = defaultBrush;
        ApplianceButton.Background = defaultBrush;
    }
    
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var searchTerm = SearchBox.Text;
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            LoadProductsAsync();
            return;
        }
        
        FilterProducts(searchTerm);
    }
    
    private async void FilterProducts(string searchTerm)
    {
        try
        {
            var products = await _productService.SearchProductsAsync(searchTerm);
            _products.Clear();
            
            var filteredProducts = _selectedCategory == "All" 
                ? products.Where(p => p.IsActive)
                : products.Where(p => p.IsActive && p.Category?.Name == _selectedCategory);
                
            foreach (var product in filteredProducts)
            {
                _products.Add(product);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error filtering products: {ex.Message}");
        }
    }
    
    private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int productId)
        {
            AddProductToCart(productId);
        }
    }
    
    private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int productId)
        {
            RemoveProductFromCart(productId);
        }
    }

    private void AddProductToCart(int productId)
    {
        var product = _products.FirstOrDefault(p => p.Id == productId);
        if (product == null) return;
        
        var existingItem = _cartItems.FirstOrDefault(ci => ci.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.Quantity++;
            existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
        }
        else
        {
            _cartItems.Add(new CartItem
            {
                ProductId = productId,
                ProductName = product.Name,
                Quantity = 1,
                UnitPrice = product.Price,
                TotalPrice = product.Price
            });
        }
        
        UpdateOrderDisplay();
    }
    
    private void RemoveProductFromCart(int productId)
    {
        var existingItem = _cartItems.FirstOrDefault(ci => ci.ProductId == productId);
        if (existingItem != null)
        {
            if (existingItem.Quantity > 1)
            {
                existingItem.Quantity--;
                existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
            }
            else
            {
                _cartItems.Remove(existingItem);
            }
            
            UpdateOrderDisplay();
        }
    }
    
    private void UpdateOrderDisplay()
    {
        ItemCountText.Text = _cartItems.Count.ToString();
        OrderNumberText.Text = $"#ORD{DateTime.Now:MMddHHmm}";
    }

    private void AdminPanelButton_Click(object sender, RoutedEventArgs e)
    {
        var adminWindow = new AdminWindow(_currentUser);
        adminWindow.Activate();
        this.Close();
    }
    
    private async void ProcessTransaction_Click(object sender, RoutedEventArgs e)
    {
        if (_cartItems.Count == 0)
        {
            ShowMessage("No items in cart");
            return;
        }
        
        await ProcessSaleAsync();
    }
    
    private async Task ProcessSaleAsync()
    {
        try
        {
            var subtotal = _cartItems.Sum(item => item.TotalPrice);
            var tax = subtotal * 0.1m;
            var total = subtotal + tax;

            var sale = new Sale
            {
                UserId = _currentUser.Id,
                SubTotal = subtotal,
                TaxAmount = tax,
                TotalAmount = total,
                AmountPaid = total,
                ChangeAmount = 0,
                PaymentMethod = "Cash",
                CreatedAt = DateTime.UtcNow,
                SaleItems = _cartItems.Select(item => new SaleItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };

            await _salesService.CreateSaleAsync(sale);
            
            _cartItems.Clear();
            UpdateOrderDisplay();
            ShowMessage("Transaction completed successfully!");
        }
        catch (Exception ex)
        {
            ShowMessage($"Transaction failed: {ex.Message}");
        }
    }
    
    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Activate();
        this.Close();
    }
    
    private void ShowMessage(string message)
    {
        System.Diagnostics.Debug.WriteLine(message);
    }
}

public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

