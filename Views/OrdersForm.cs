using NNShop.Controllers;
using NNShop.Models;

namespace NNShop.Views;

public sealed class OrdersForm : Form
{
    private readonly ShopController controller; private readonly DataGridView grid = new(); private readonly TextBox details = new();
    public OrdersForm(ShopController controller)
    {
        this.controller = controller; Text = "Order History"; Width = 850; Height = 500; StartPosition = FormStartPosition.CenterParent;
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AutoGenerateColumns = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Order number", DataPropertyName = "OrderNumber", Width = 145 }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Customer", DataPropertyName = "CustomerName", Width = 160 }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date", DataPropertyName = "CreatedAtUtc", Width = 150 }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status", DataPropertyName = "Status", Width = 85 }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Total", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }, Width = 90 }); grid.SelectionChanged += (_, _) => ShowDetails(); Controls.Add(grid);
        details.Dock = DockStyle.Bottom; details.Multiline = true; details.ReadOnly = true; details.Height = 90; details.ScrollBars = ScrollBars.Vertical; Controls.Add(details); LoadOrders();
    }
    private void LoadOrders() => grid.DataSource = controller.GetOrders().ToList();
    private void ShowDetails()
    {
        if (grid.CurrentRow?.DataBoundItem is not ShopOrder order) { details.Clear(); return; }
        details.Text = $"Delivery: {order.DeliveryAddress}\r\nEmail: {order.Email}\r\nItems: {string.Join(", ", order.Items.Select(item => $"{item.ProductName} x{item.Quantity}"))}";
    }
}
