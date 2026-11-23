using NNShop.Controllers;
using NNShop.Models;

namespace NNShop.Views;

public sealed class MainForm : Form
{
    private readonly ShopController controller;
    private readonly DataGridView productsGrid = new();
    private readonly TextBox searchBox = new();
    private readonly ComboBox categoryBox = new();
    private readonly Label statusLabel = new();

    public MainForm(ShopController controller)
    {
        this.controller = controller;
        Text = "NN Shop - Product Catalogue";
        Width = 1000; Height = 650; StartPosition = FormStartPosition.CenterScreen;
        BuildLayout();
        LoadProducts();
    }

    private void BuildLayout()
    {
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8), AutoSize = false };
        toolbar.Controls.Add(new Label { Text = "Search:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        searchBox.Width = 220; searchBox.PlaceholderText = "Product name or description"; searchBox.TextChanged += (_, _) => LoadProducts(); toolbar.Controls.Add(searchBox);
        categoryBox.Width = 150; categoryBox.DropDownStyle = ComboBoxStyle.DropDownList; categoryBox.SelectedIndexChanged += (_, _) => LoadProducts(); toolbar.Controls.Add(categoryBox);
        var cartButton = new Button { Text = "View cart", Width = 110 }; cartButton.Click += (_, _) => OpenCart(); toolbar.Controls.Add(cartButton);
        var ordersButton = new Button { Text = "Order history", Width = 110 }; ordersButton.Click += (_, _) => new OrdersForm(controller).ShowDialog(this); toolbar.Controls.Add(ordersButton);
        var manageButton = new Button { Text = "Manage products", Width = 125 }; manageButton.Click += (_, _) => { using var form = new ProductManagementForm(controller); form.ShowDialog(this); LoadProducts(); }; toolbar.Controls.Add(manageButton);
        Controls.Add(toolbar);

        productsGrid.Dock = DockStyle.Fill; productsGrid.ReadOnly = true; productsGrid.AllowUserToAddRows = false; productsGrid.AutoGenerateColumns = false; productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; productsGrid.MultiSelect = false;
        productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Product", DataPropertyName = "Name", Width = 190 });
        productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "Category", Width = 110 });
        productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "Price", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }, Width = 80 });
        productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock", DataPropertyName = "Stock", Width = 60 });
        Controls.Add(productsGrid);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(8) };
        var addButton = new Button { Text = "Add selected product to cart", Dock = DockStyle.Right, Width = 190 }; addButton.Click += (_, _) => AddSelectedProduct(); bottom.Controls.Add(addButton);
        statusLabel.AutoSize = true; statusLabel.Dock = DockStyle.Left; statusLabel.Padding = new Padding(0, 6, 0, 0); bottom.Controls.Add(statusLabel); Controls.Add(bottom);
    }

    private void LoadProducts()
    {
        var categories = new[] { "All categories" }.Concat(controller.GetCategories()).ToList();
        var current = categoryBox.SelectedItem as string;
        categoryBox.DataSource = categories;
        categoryBox.SelectedItem = current is not null && categories.Contains(current) ? current : "All categories";
        productsGrid.DataSource = controller.GetProducts(searchBox.Text, categoryBox.SelectedItem as string).ToList();
    }

    private void AddSelectedProduct()
    {
        if (productsGrid.CurrentRow?.DataBoundItem is not Product product) { MessageBox.Show("Select a product first."); return; }
        try { controller.AddToCart(product.Id); statusLabel.Text = $"{product.Name} added to cart."; }
        catch (Exception exception) { MessageBox.Show(exception.Message, "Unable to add product", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private void OpenCart() { using var form = new CartForm(controller); form.ShowDialog(this); LoadProducts(); }
}
