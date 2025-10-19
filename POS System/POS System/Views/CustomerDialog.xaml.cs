using System;
using Microsoft.UI.Xaml.Controls;
using POS_System.Data.Entities;

namespace POS_System.Views;

public sealed partial class CustomerDialog : ContentDialog
{
    public Customer? Customer { get; private set; }
    private readonly bool _isEditMode;

    public CustomerDialog(Customer? customer = null)
    {
        this.InitializeComponent();
        _isEditMode = customer != null;
        
        if (_isEditMode && customer != null)
        {
            Title = "Edit Customer";
            LoadCustomerData(customer);
            EditModePanel.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
        }
        else
        {
            Title = "Add Customer";
        }
    }

    private void LoadCustomerData(Customer customer)
    {
        NameTextBox.Text = customer.Name;
        PhoneTextBox.Text = customer.Phone ?? "";
        EmailTextBox.Text = customer.Email ?? "";
        AddressTextBox.Text = customer.Address ?? "";
        NotesTextBox.Text = customer.Notes ?? "";
        
        if (customer.DateOfBirth.HasValue)
        {
            DateOfBirthPicker.Date = new DateTimeOffset(customer.DateOfBirth.Value);
        }
        
        if (customer.Anniversary.HasValue)
        {
            AnniversaryPicker.Date = new DateTimeOffset(customer.Anniversary.Value);
        }
        
        // Set customer group
        var groups = new[] { "Regular", "VIP", "Premium", "Corporate" };
        var index = Array.IndexOf(groups, customer.CustomerGroup);
        CustomerGroupComboBox.SelectedIndex = index >= 0 ? index : 0;
        
        if (_isEditMode)
        {
            LoyaltyPointsBox.Value = (double)customer.LoyaltyPoints;
            TotalSpentBox.Value = (double)customer.TotalSpent;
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

        // Create or update customer
        if (_isEditMode && Customer != null)
        {
            // Update existing customer
            Customer.Name = NameTextBox.Text.Trim();
            Customer.Phone = string.IsNullOrWhiteSpace(PhoneTextBox.Text) ? null : PhoneTextBox.Text.Trim();
            Customer.Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();
            Customer.Address = string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text.Trim();
            Customer.Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();
            Customer.DateOfBirth = null;
            Customer.Anniversary = null;
            Customer.CustomerGroup = ((ComboBoxItem)CustomerGroupComboBox.SelectedItem)?.Content?.ToString() ?? "Regular";
            Customer.LoyaltyPoints = (decimal)LoyaltyPointsBox.Value;
            Customer.TotalSpent = (decimal)TotalSpentBox.Value;
        }
        else
        {
            // Create new customer
            Customer = new Customer
            {
                Name = NameTextBox.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(PhoneTextBox.Text) ? null : PhoneTextBox.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text.Trim(),
                Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim(),
                DateOfBirth = null,
                Anniversary = null,
                CustomerGroup = ((ComboBoxItem)CustomerGroupComboBox.SelectedItem)?.Content?.ToString() ?? "Regular",
                LoyaltyPoints = 0,
                TotalSpent = 0,
                TotalVisits = 0,
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
        }
    }
}