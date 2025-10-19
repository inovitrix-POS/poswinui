using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using POS_System.Data.Entities;

namespace POS_System.Views;

public sealed partial class SupplierWindow : Window
{
    public Supplier? Supplier { get; private set; }
    public bool DialogResult { get; private set; }

    public SupplierWindow()
    {
        this.InitializeComponent();
        WindowTitle.Text = "Add Supplier";
        this.Title = "Add Supplier";
    }

    public SupplierWindow(Supplier supplier) : this()
    {
        Supplier = supplier;
        WindowTitle.Text = "Edit Supplier";
        this.Title = "Edit Supplier";
        LoadSupplierData();
    }

    private void LoadSupplierData()
    {
        if (Supplier == null) return;

        NameTextBox.Text = Supplier.Name;
        ContactPersonTextBox.Text = Supplier.ContactPerson ?? string.Empty;
        PhoneTextBox.Text = Supplier.Phone ?? string.Empty;
        EmailTextBox.Text = Supplier.Email ?? string.Empty;
        AddressTextBox.Text = Supplier.Address ?? string.Empty;
        CityTextBox.Text = Supplier.City ?? string.Empty;
        PostalCodeTextBox.Text = Supplier.PostalCode ?? string.Empty;
        CountryTextBox.Text = Supplier.Country ?? "India";
        TaxNumberTextBox.Text = Supplier.TaxNumber ?? string.Empty;
        PaymentTermsNumberBox.Value = Supplier.PaymentTerms;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            ShowError("Supplier name is required.");
            return;
        }

        if (Supplier == null)
        {
            Supplier = new Supplier();
        }

        Supplier.Name = NameTextBox.Text.Trim();
        Supplier.ContactPerson = string.IsNullOrWhiteSpace(ContactPersonTextBox.Text) ? null : ContactPersonTextBox.Text.Trim();
        Supplier.Phone = string.IsNullOrWhiteSpace(PhoneTextBox.Text) ? null : PhoneTextBox.Text.Trim();
        Supplier.Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();
        Supplier.Address = string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text.Trim();
        Supplier.City = string.IsNullOrWhiteSpace(CityTextBox.Text) ? null : CityTextBox.Text.Trim();
        Supplier.PostalCode = string.IsNullOrWhiteSpace(PostalCodeTextBox.Text) ? null : PostalCodeTextBox.Text.Trim();
        Supplier.Country = string.IsNullOrWhiteSpace(CountryTextBox.Text) ? "India" : CountryTextBox.Text.Trim();
        Supplier.TaxNumber = string.IsNullOrWhiteSpace(TaxNumberTextBox.Text) ? null : TaxNumberTextBox.Text.Trim();
        Supplier.PaymentTerms = (int)PaymentTermsNumberBox.Value;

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