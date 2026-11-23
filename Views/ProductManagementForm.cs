using NNShop.Controllers;
using NNShop.Models;

namespace NNShop.Views;

public sealed class ProductManagementForm : Form
{
    private readonly ShopController controller; private readonly DataGridView grid = new();
    private readonly TextBox nameBox = new(); private readonly TextBox descriptionBox = new(); private readonly TextBox categoryBox = new(); private readonly NumericUpDown priceBox = new(); private readonly NumericUpDown stockBox = new();
    public ProductManagementForm(ShopController controller)
    {
        this.controller = controller; Text = "Product Management"; Width = 900; Height = 580; StartPosition = FormStartPosition.CenterParent; BuildLayout(); RefreshProducts();
    }
    private void BuildLayout()
    {
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AutoGenerateColumns = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", Width = 180 }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "Category", Width = 100 }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "Price", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }, Width = 75 }); grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock", DataPropertyName = "Stock", Width = 60 }); grid.SelectionChanged += (_, _) => LoadSelected(); Controls.Add(grid);
        var editor = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 145, Padding = new Padding(8), ColumnCount = 4, RowCount = 3 }; for (var i = 0; i < 4; i++) editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        Add(editor, "Name", nameBox, 0, 0); Add(editor, "Category", categoryBox, 1, 0); Add(editor, "Price", priceBox, 2, 0); Add(editor, "Stock", stockBox, 3, 0); Add(editor, "Description", descriptionBox, 0, 1, 3);
        priceBox.DecimalPlaces = 2; priceBox.Maximum = 1000000; stockBox.Maximum = 1000000;
        var add = new Button { Text = "New" }; add.Click += (_, _) => ClearEditor(); var save = new Button { Text = "Save" }; save.Click += (_, _) => Save(); var delete = new Button { Text = "Delete" }; delete.Click += (_, _) => Delete(); editor.Controls.Add(add, 0, 2); editor.Controls.Add(save, 1, 2); editor.Controls.Add(delete, 2, 2); Controls.Add(editor);
    }
    private static void Add(TableLayoutPanel layout, string label, Control field, int column, int row, int span = 1) { var panel = new Panel { Dock = DockStyle.Fill }; panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Top, Height = 20 }); field.Dock = DockStyle.Bottom; panel.Controls.Add(field); layout.Controls.Add(panel, column, row); if (span > 1) layout.SetColumnSpan(panel, span); }
    private void RefreshProducts() => grid.DataSource = controller.GetProducts().ToList();
    private Product? Selected() => grid.CurrentRow?.DataBoundItem as Product;
    private void LoadSelected() { var p = Selected(); if (p is null) return; nameBox.Text = p.Name; descriptionBox.Text = p.Description; categoryBox.Text = p.Category; priceBox.Value = p.Price; stockBox.Value = p.Stock; }
    private void ClearEditor() { grid.ClearSelection(); nameBox.Clear(); descriptionBox.Clear(); categoryBox.Clear(); priceBox.Value = 0; stockBox.Value = 0; }
    private void Save()
    {
        try { var p = Selected() ?? new Product { Name = nameBox.Text, Description = descriptionBox.Text, Category = categoryBox.Text }; p.Name = nameBox.Text; p.Description = descriptionBox.Text; p.Category = categoryBox.Text; p.Price = priceBox.Value; p.Stock = (int)stockBox.Value; controller.SaveProduct(p); RefreshProducts(); MessageBox.Show("Product saved."); }
        catch (Exception exception) { MessageBox.Show(exception.Message, "Product management", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void Delete() { var p = Selected(); if (p is null) return; if (MessageBox.Show("Delete the selected product?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { controller.DeleteProduct(p.Id); RefreshProducts(); ClearEditor(); } }
}
