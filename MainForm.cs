using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace StoreApp
{
    public partial class MainForm : Form
    {
        private CheckedListBox clbProducts;
        private DataGridView dgvSelected;
        private Button btnCalculate;
        private Button btnConvertWords;
        private Button btnExportPdf;
        private Label lblTotal;

        private List<Product> allProducts = new();

        public MainForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.Text = "Магазин";
            this.Size = new System.Drawing.Size(800, 600);

            clbProducts = new CheckedListBox { Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(300, 400) };
            dgvSelected = new DataGridView { Location = new System.Drawing.Point(350, 20), Size = new System.Drawing.Size(400, 300) };
            btnCalculate = new Button { Text = "Обчислити суму", Location = new System.Drawing.Point(350, 330) };
            btnConvertWords = new Button { Text = "Перетворити у слова", Location = new System.Drawing.Point(500, 330) };
            btnExportPdf = new Button { Text = "Експортувати PDF", Location = new System.Drawing.Point(650, 330) };
            lblTotal = new Label { Text = "Сума: 0.00", Location = new System.Drawing.Point(350, 370), AutoSize = true };

            this.Controls.Add(clbProducts);
            this.Controls.Add(dgvSelected);
            this.Controls.Add(btnCalculate);
            this.Controls.Add(btnConvertWords);
            this.Controls.Add(btnExportPdf);
            this.Controls.Add(lblTotal);

            dgvSelected.ColumnCount = 3;
            dgvSelected.Columns[0].Name = "Назва товару";
            dgvSelected.Columns[1].Name = "Ціна за одиницю";
            dgvSelected.Columns[2].Name = "Кількість";

            dgvSelected.Columns[0].ReadOnly = true;
            dgvSelected.Columns[1].ReadOnly = true;

            clbProducts.ItemCheck += ClbProducts_ItemCheck;
            btnCalculate.Click += BtnCalculate_Click;
            btnConvertWords.Click += BtnConvertWords_Click;
            btnExportPdf.Click += BtnExportPdf_Click;
        }

        private void LoadProducts()
        {
            try
            {
                string json = File.ReadAllText("products.json");
                allProducts = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();

                foreach (var p in allProducts)
                {
                    clbProducts.Items.Add($"{p.Name} - {p.Price:F2} грн");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження товарів: " + ex.Message);
            }
        }

        private void ClbProducts_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke(new Action(UpdateSelectedProducts));
        }

        private void UpdateSelectedProducts()
        {
            dgvSelected.Rows.Clear();
            foreach (int index in clbProducts.CheckedIndices)
            {
                var product = allProducts[index];
                dgvSelected.Rows.Add(product.Name, product.Price.ToString("F2"), 0);
            }
        }

        private void BtnCalculate_Click(object? sender, EventArgs e)
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvSelected.Rows)
            {
                if (row.Cells[2].Value != null && int.TryParse(row.Cells[2].Value.ToString(), out int qty))
                {
                    decimal price = decimal.Parse(row.Cells[1].Value.ToString()!);
                    total += price * qty;
                }
            }
            lblTotal.Text = $"Сума: {total:F2} грн";
        }

        private void BtnConvertWords_Click(object? sender, EventArgs e)
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvSelected.Rows)
            {
                if (row.Cells[2].Value != null && int.TryParse(row.Cells[2].Value.ToString(), out int qty))
                {
                    decimal price = decimal.Parse(row.Cells[1].Value.ToString()!);
                    total += price * qty;
                }
            }
            MessageBox.Show(NumberToText(total));
        }

        private void BtnExportPdf_Click(object? sender, EventArgs e)
        {
            PdfExporter.ExportToPdf(dgvSelected, lblTotal.Text);
            MessageBox.Show("PDF збережено у файл 'check.pdf'");
        }

        private string NumberToText(decimal number)
        {
            int grn = (int)Math.Floor(number);
            int kop = (int)((number - grn) * 100);
            return $"{NumToWords(grn)} грн {kop:D2} к.";
        }

        private string NumToWords(int number)
        {
            // Простий варіант для демонстрації
            string[] units = { "нуль", "один", "два", "три", "чотири", "п’ять", "шість", "сім", "вісім", "дев’ять" };
            string[] tens = { "", "десять", "двадцять", "тридцять", "сорок", "п’ятдесят", "шістдесят", "сімдесят", "вісімдесят", "дев’яносто" };
            string[] teens = { "десять", "одинадцять", "дванадцять", "тринадцять", "чотирнадцять", "п’ятнадцять", "шістнадцять", "сімнадцять", "вісімнадцять", "дев’ятнадцять" };

            if (number < 10) return units[number];
            else if (number < 20) return teens[number - 10];
            else if (number < 100) return tens[number / 10] + (number % 10 > 0 ? " " + units[number % 10] : "");
            else return number.ToString(); // для простоти
        }
    }
}