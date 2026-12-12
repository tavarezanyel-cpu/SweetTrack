using BakeryOrderControl.Contracts;
using BakeryOrderControl.WinForms.Services;

namespace BakeryOrderControl.WinForms.Pages;

public class CustomersPage : BaseCrudPage<CustomerDto>
{
    private readonly TextBox _name = new();
    private readonly TextBox _phone = new();
    private readonly TextBox _email = new();
    private readonly TextBox _address = new();

    public CustomersPage(ApiClient api) : base(api, "Search by name, ID, phone or e-mail...") { }

    protected override Task<List<CustomerDto>> LoadAsync(string? search) => Api.GetCustomersAsync(search);
    protected override Task SaveAsync(CustomerDto item) => Api.SaveCustomerAsync(item);
    protected override Task DeleteAsync(CustomerDto item) => Api.DeleteCustomerAsync(item.Id);

    protected override void BuildEditorFields()
    {
        AddField("Name", _name);
        AddField("Phone", _phone);
        AddField("E-mail", _email);
        AddField("Address", _address);
    }

    protected override void ShowItem(CustomerDto item)
    {
        _name.Text = item.Name;
        _phone.Text = item.Phone;
        _email.Text = item.Email;
        _address.Text = item.Address;
    }

    protected override CustomerDto ReadItem(CustomerDto current) => new()
    {
        Id = current.Id,
        Name = _name.Text,
        Phone = _phone.Text,
        Email = _email.Text,
        Address = _address.Text
    };
}
