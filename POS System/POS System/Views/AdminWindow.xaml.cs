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

public sealed partial class AdminWindow : Window
{
    private readonly ICustomerService _customerService;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ISupplierService _supplierService;
    private readonly User _currentUser;
    
    private ObservableCollection<Customer> _customers = new();
    private ObservableCollection<Product> _products = new();
    private ObservableCollection<Supplier> _suppliers = new();

    public AdminWindow(User currentUser)
    {
        this.InitializeComponent();
        _currentUser = currentUser;
        
        // Maximize window
        this.MaximizeWindow();
        
        var services = ((App)Application.Current).Services;
        _customerService = services.GetRequiredService<ICustomerService>();
        _productService = services.GetRequiredService<IProductService>();
        _categoryService = services.GetRequiredService<ICategoryService>();
        _supplierService = services.GetRequiredService<ISupplierService>();
        
        DataListView.ItemsSource = _products;
        
        this.Activated += AdminWindow_Activated;
        
        // Set initial view to products
        ShowProductsView();
    }

    private async void AdminWindow_Activated(object sender, WindowActivatedEventArgs e)
    {
        if (e.WindowActivationState != WindowActivationState.Deactivated)
        {
            this.Activated -= AdminWindow_Activated; // Only run once
            await LoadDataAsync();
        }
    }

    private async Task LoadDataAsync()
    {
        await LoadCustomersAsync();
        await LoadProductsAsync();
        await LoadSuppliersAsync();
    }

    private async Task LoadCustomersAsync()
    {
        try
        {
            var customers = await _customerService.GetAllCustomersAsync();
            _customers.Clear();
            foreach (var customer in customers.Where(c => c.IsActive))
            {
                _customers.Add(customer);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load customers: {ex.Message}");
        }
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            var products = await _productService.GetAllProductsAsync();
            _products.Clear();
            foreach (var product in products.Where(p => p.IsActive))
            {
                _products.Add(product);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load products: {ex.Message}");
        }
    }

    private async Task LoadSuppliersAsync()
    {
        try
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            _suppliers.Clear();
            foreach (var supplier in suppliers.Where(s => s.IsActive))
            {
                _suppliers.Add(supplier);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load suppliers: {ex.Message}");
        }
    }

    private void ProductsNavButton_Click(object sender, RoutedEventArgs e)
    {
        ShowProductsView();
    }

    private void CustomersNavButton_Click(object sender, RoutedEventArgs e)
    {
        ShowCustomersView();
    }

    private void SuppliersNavButton_Click(object sender, RoutedEventArgs e)
    {
        ShowSuppliersView();
    }

    private async void PurchaseOrdersNavButton_Click(object sender, RoutedEventArgs e)
    {
        await ShowInfoAsync("Purchase Orders", "Purchase Order Management Features:\n\n• Create purchase orders\n• Track order status\n• Receive inventory\n• Manage supplier orders\n• Cost tracking\n\nPurchase order management coming soon!");
    }

    private async void EmployeesNavButton_Click(object sender, RoutedEventArgs e)
    {
        await ShowInfoAsync("Employee Management", "Employee Management Features:\n\n• Employee profiles\n• Role assignments\n• Performance tracking\n• Shift management\n• Commission calculations\n• Attendance tracking\n\nEmployee management interface coming soon!");
    }

    private async void ReportsNavButton_Click(object sender, RoutedEventArgs e)
    {
        await ShowInfoAsync("Reports & Analytics", "Available Reports:\n\n📊 Sales Reports\n• Daily, weekly, monthly sales\n• Product performance\n• Payment method analysis\n\n📦 Inventory Reports\n• Stock levels\n• Low stock alerts\n• Product movement\n\n👥 Customer Reports\n• Customer analytics\n• Purchase history\n• Loyalty program stats\n\n💰 Financial Reports\n• Profit & loss\n• Tax reports\n• Expense tracking\n\nDetailed reporting interface coming soon!");
    }



    private void ShowProductsView()
    {
        PageTitle.Text = "Product List";
        PageSubtitle.Text = "Manage your products";
        AddButton.Content = "🔥 Add Product";
        AddButton.Click -= AddCustomerButton_Click;
        AddButton.Click -= AddSupplierButton_Click;
        AddButton.Click += AddProductButton_Click;
        DataListView.ItemsSource = _products;
        SearchBox.PlaceholderText = "🔍 Search products...";
        SearchBox.TextChanged -= CustomerSearchBox_TextChanged;
        SearchBox.TextChanged -= SupplierSearchBox_TextChanged;
        SearchBox.TextChanged += ProductSearchBox_TextChanged;
        
        UpdateTableHeaders("SKU", "Product Name", "Category", "Price", "Unit", "Qty", "Created By", "Actions");
        
        // Update navigation button styles - simplified
        ProductsNavButton.Opacity = 1.0;
        CustomersNavButton.Opacity = 0.7;
    }

    private void ShowCustomersView()
    {
        PageTitle.Text = "Customer Management";
        PageSubtitle.Text = "Manage your customers";
        AddButton.Content = "👤 Add Customer";
        AddButton.Click -= AddProductButton_Click;
        AddButton.Click -= AddSupplierButton_Click;
        AddButton.Click += AddCustomerButton_Click;
        DataListView.ItemsSource = _customers;
        SearchBox.PlaceholderText = "🔍 Search customers...";
        SearchBox.TextChanged -= ProductSearchBox_TextChanged;
        SearchBox.TextChanged -= SupplierSearchBox_TextChanged;
        SearchBox.TextChanged += CustomerSearchBox_TextChanged;
        
        UpdateTableHeaders("ID", "Customer Name", "Email", "Phone", "City", "Points", "Joined", "Actions");
        
        // Update navigation button styles - simplified
        CustomersNavButton.Opacity = 1.0;
        ProductsNavButton.Opacity = 0.7;
    }

    private void ShowSuppliersView()
    {
        PageTitle.Text = "Supplier Management";
        PageSubtitle.Text = "Manage your suppliers";
        AddButton.Content = "🏢 Add Supplier";
        AddButton.Click -= AddCustomerButton_Click;
        AddButton.Click -= AddProductButton_Click;
        AddButton.Click += AddSupplierButton_Click;
        DataListView.ItemsSource = _suppliers;
        SearchBox.PlaceholderText = "🔍 Search suppliers...";
        SearchBox.TextChanged -= CustomerSearchBox_TextChanged;
        SearchBox.TextChanged -= ProductSearchBox_TextChanged;
        SearchBox.TextChanged += SupplierSearchBox_TextChanged;
        
        UpdateTableHeaders("ID", "Supplier Name", "Contact Person", "Phone", "Email", "City", "Payment Terms", "Actions");
        
        // Update navigation button styles - simplified
        ProductsNavButton.Opacity = 0.7;
        CustomersNavButton.Opacity = 0.7;
    }

    private async void CustomerSearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var searchTerm = SearchBox.Text;
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            await LoadCustomersAsync();
            return;
        }

        try
        {
            var customers = await _customerService.SearchCustomersAsync(searchTerm);
            _customers.Clear();
            foreach (var customer in customers.Where(c => c.IsActive))
            {
                _customers.Add(customer);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Search failed: {ex.Message}");
        }
    }

    private async void ProductSearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var searchTerm = SearchBox.Text;
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            await LoadProductsAsync();
            return;
        }

        try
        {
            var products = await _productService.SearchProductsAsync(searchTerm);
            _products.Clear();
            foreach (var product in products.Where(p => p.IsActive))
            {
                _products.Add(product);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Search failed: {ex.Message}");
        }
    }

    private async void SupplierSearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var searchTerm = SearchBox.Text;
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            await LoadSuppliersAsync();
            return;
        }

        try
        {
            var suppliers = await _supplierService.SearchSuppliersAsync(searchTerm);
            _suppliers.Clear();
            foreach (var supplier in suppliers.Where(s => s.IsActive))
            {
                _suppliers.Add(supplier);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Search failed: {ex.Message}");
        }
    }

    private async void AddSupplierButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new SupplierWindow();
        window.Activate();
        
        window.Closed += async (s, args) =>
        {
            if (window.DialogResult && window.Supplier != null)
            {
                try
                {
                    await _supplierService.CreateSupplierAsync(window.Supplier);
                    await LoadSuppliersAsync();
                }
                catch (Exception ex)
                {
                    ShowError($"Failed to create supplier: {ex.Message}");
                }
            }
        };
    }

    private async void EditSupplierButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int supplierId)
        {
            try
            {
                var supplier = await _supplierService.GetSupplierByIdAsync(supplierId);
                if (supplier != null)
                {
                    var window = new SupplierWindow(supplier);
                    window.Activate();
                    
                    window.Closed += async (s, args) =>
                    {
                        if (window.DialogResult && window.Supplier != null)
                        {
                            try
                            {
                                await _supplierService.UpdateSupplierAsync(window.Supplier);
                                await LoadSuppliersAsync();
                            }
                            catch (Exception ex)
                            {
                                ShowError($"Failed to update supplier: {ex.Message}");
                            }
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to edit supplier: {ex.Message}");
            }
        }
    }

    private async void DeleteSupplierButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int supplierId)
        {
            var dialog = new ContentDialog
            {
                Title = "Delete Supplier",
                Content = "Are you sure you want to delete this supplier?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = this.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                try
                {
                    await _supplierService.DeleteSupplierAsync(supplierId);
                    await LoadSuppliersAsync();
                }
                catch (Exception ex)
                {
                    ShowError($"Failed to delete supplier: {ex.Message}");
                }
            }
        }
    }

    private async void AddCustomerButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new CustomerDialog();
        dialog.XamlRoot = this.Content.XamlRoot;
        
        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary && dialog.Customer != null)
        {
            try
            {
                await _customerService.CreateCustomerAsync(dialog.Customer);
                await LoadCustomersAsync();
            }
            catch (Exception ex)
            {
                ShowError($"Failed to create customer: {ex.Message}");
            }
        }
    }

    private async void EditCustomerButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int customerId)
        {
            try
            {
                var customer = await _customerService.GetCustomerByIdAsync(customerId);
                if (customer != null)
                {
                    var dialog = new CustomerDialog(customer);
                    dialog.XamlRoot = this.Content.XamlRoot;
                    
                    var result = await dialog.ShowAsync();
                    if (result == ContentDialogResult.Primary && dialog.Customer != null)
                    {
                        await _customerService.UpdateCustomerAsync(dialog.Customer);
                        await LoadCustomersAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to edit customer: {ex.Message}");
            }
        }
    }

    private async void DeleteCustomerButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int customerId)
        {
            var dialog = new ContentDialog
            {
                Title = "Delete Customer",
                Content = "Are you sure you want to delete this customer?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = this.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                try
                {
                    await _customerService.DeleteCustomerAsync(customerId);
                    await LoadCustomersAsync();
                }
                catch (Exception ex)
                {
                    ShowError($"Failed to delete customer: {ex.Message}");
                }
            }
        }
    }

    private async void AddProductButton_Click(object sender, RoutedEventArgs e)
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        var window = new ProductWindow(categories.ToList());
        window.Activate();
        
        window.Closed += async (s, args) =>
        {
            if (window.DialogResult && window.Product != null)
            {
                try
                {
                    await _productService.CreateProductAsync(window.Product);
                    await LoadProductsAsync();
                }
                catch (Exception ex)
                {
                    ShowError($"Failed to create product: {ex.Message}");
                }
            }
        };
    }

    private async void EditProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int productId)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(productId);
                var categories = await _categoryService.GetAllCategoriesAsync();
                
                if (product != null)
                {
                    var window = new ProductWindow(categories.ToList(), product);
                    window.Activate();
                    
                    window.Closed += async (s, args) =>
                    {
                        if (window.DialogResult && window.Product != null)
                        {
                            try
                            {
                                await _productService.UpdateProductAsync(window.Product);
                                await LoadProductsAsync();
                            }
                            catch (Exception ex)
                            {
                                ShowError($"Failed to update product: {ex.Message}");
                            }
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to edit product: {ex.Message}");
            }
        }
    }

    private async void DeleteProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int productId)
        {
            var dialog = new ContentDialog
            {
                Title = "Delete Product",
                Content = "Are you sure you want to delete this product?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = this.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                try
                {
                    await _productService.DeleteProductAsync(productId);
                    await LoadProductsAsync();
                }
                catch (Exception ex)
                {
                    ShowError($"Failed to delete product: {ex.Message}");
                }
            }
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        var posWindow = new POSWindow(_currentUser);
        posWindow.Activate();
        this.Close();
    }

    private async void ShowError(string message)
    {
        // Check if XamlRoot is available
        if (this.Content?.XamlRoot != null)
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
        else
        {
            // Fallback to debug output if XamlRoot not available
            System.Diagnostics.Debug.WriteLine($"Error: {message}");
        }
    }

    private async Task ShowInfoAsync(string title, string message)
    {
        if (this.Content?.XamlRoot != null)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.Content.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }

    private void UpdateTableHeaders(string h0, string h1, string h2, string h3, string h4, string h5, string h6, string h7)
    {
        Header0.Text = h0;
        Header1.Text = h1;
        Header2.Text = h2;
        Header3.Text = h3;
        Header4.Text = h4;
        Header5.Text = h5;
        Header6.Text = h6;
        Header7.Text = h7;
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataListView.ItemsSource == _products)
        {
            EditProductButton_Click(sender, e);
        }
        else if (DataListView.ItemsSource == _customers)
        {
            EditCustomerButton_Click(sender, e);
        }
        else if (DataListView.ItemsSource == _suppliers)
        {
            EditSupplierButton_Click(sender, e);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataListView.ItemsSource == _products)
        {
            DeleteProductButton_Click(sender, e);
        }
        else if (DataListView.ItemsSource == _customers)
        {
            DeleteCustomerButton_Click(sender, e);
        }
        else if (DataListView.ItemsSource == _suppliers)
        {
            DeleteSupplierButton_Click(sender, e);
        }
    }
}

