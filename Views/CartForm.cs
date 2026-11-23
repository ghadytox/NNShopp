using NNShop.Controllers;
using NNShop.Models;

namespace NNShop.Views;

public sealed class CartForm : Form
{
    private readonly ShopController controller;
    private readonly DataGridView grid = new();
    private readonly Label totalLabel = new();

    public CartForm(ShopController controller)
    {
        this.controller = controller; Text = "Shopping Cart"; Width = 760; Height = 450; StartPosition = FormStartPosition.CenterParent;
        BuildLayout(); RefreshCart();
    }

    private void BuildLayout()
    {
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AutoGenerateColumns = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Product", DataPropertyName = "ProductName", Width = 230 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "Price", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }, Width = 90 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Quantity", DataPropertyName = "Quantity", Width = 75 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Line total", DataPropertyName = "LineTotal", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }, Width = 100 });
        Controls.Add(grid);
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(8), FlowDirection = FlowDirection.RightToLeft };
        var checkout = new Button { Text = "Checkout", Width = 100 }; checkout.Click += (_, _) => Checkout(); bottom.Controls.Add(checkout);
        var remove = new Button { Text = "Remove", Width = 90 }; remove.Click += (_, _) => RemoveSelected(); bottom.Controls.Add(remove);
        var decrease = new Button { Text = "-", Width = 35 }; decrease.Click += (_, _) => ChangeQuantity(-1); bottom.Controls.Add(decrease);
        var increase = new Button { Text = "+", Width = 35 }; increase.Click += (_, _) => ChangeQuantity(1); bottom.Controls.Add(increase);
        totalLabel.AutoSize = true; totalLabel.Padding = new Padding(8, 6, 8, 0); bottom.Controls.Add(totalLabel); Controls.Add(bottom);
    }

    private void RefreshCart()
    {
        var lines = controller.GetCartLines().Select(line => new CartRow(line.Product.Name, line.Product.Price, line.Quantity, line.LineTotal, line.Product.Id)).ToList();
        grid.DataSource = lines; totalLabel.Text = $"Total: {controller.GetCartTotal():C2}";
    }

    private CartRow? Selected() => grid.CurrentRow?.DataBoundItem as CartRow;
    private void ChangeQuantity(int change)
    {
        var row = Selected(); if (row is null) return;
        try { controller.SetQuantity(row.ProductId, row.Quantity + change); RefreshCart(); }
        catch (Exception exception) { MessageBox.Show(exception.Message, "Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void RemoveSelected() { var row = Selected(); if (row is null) return; controller.RemoveFromCart(row.ProductId); RefreshCart(); }
    private void Checkout()
    {
        if (!controller.GetCartLines().Any()) { MessageBox.Show("Your cart is empty."); return; }
        using var form = new CheckoutForm(controller); if (form.ShowDialog(this) == DialogResult.OK) Close();
    }

    private sealed record CartRow(string ProductName, decimal Price, int Quantity, decimal LineTotal, int ProductId);
}

public sealed class CheckoutForm : Form
{
    private readonly ShopController controller;
    private readonly TextBox nameBox = new(); private readonly TextBox emailBox = new(); private readonly TextBox addressBox = new();
    public CheckoutForm(ShopController controller)
    {
        this.controller = controller; Text = "Checkout"; Width = 480; Height = 280; StartPosition = FormStartPosition.CenterParent;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 4 }; layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddField(layout, "Full name", nameBox, 0); AddField(layout, "Email", emailBox, 1); AddField(layout, "Delivery address", addressBox, 2);
        var submit = new Button { Text = "Place order", Width = 110 }; submit.Click += (_, _) => PlaceOrder(); layout.Controls.Add(submit, 1, 3); Controls.Add(layout);
    }
    private static void AddField(TableLayoutPanel layout, string label, Control field, int row) { layout.Controls.Add(new Label { Text = label, AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, 0, row); field.Dock = DockStyle.Fill; layout.Controls.Add(field, 1, row); }
    private void PlaceOrder()
    {
        try { var order = controller.PlaceOrder(new CheckoutViewModel { CustomerName = nameBox.Text, Email = emailBox.Text, DeliveryAddress = addressBox.Text }); MessageBox.Show($"Order {order.OrderNumber} was placed successfully.\nTotal: {order.Total:C2}", "Order confirmed"); DialogResult = DialogResult.OK; }
        catch (Exception exception) { MessageBox.Show(exception.Message, "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
