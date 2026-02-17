using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Product_Inventory_System // <-- เช็คตรงนี้: ถ้า Error แดง ให้แก้เป็น namespace ตามไฟล์เดิมของคุณ
{
    // ==========================================
    // ส่วนที่ 1: Form1 (ต้องอยู่บนสุดเสมอ! ห้ามเอา class อื่นมาวางเหนืออันนี้)
    // ==========================================
    public partial class Form1 : Form
    {
        // ใช้ไฟล์ Text แทน Database
        private string filePath = "products.txt";

        // เก็บข้อมูลใน List แทน Table ใน Database
        private List<Product> productList = new List<Product>();

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase(); // สร้างไฟล์ถ้ายังไม่มี
            LoadDataFromFile();   // โหลดข้อมูลเข้า List
            RefreshGrid();        // แสดงผล
        }

        // --- ส่วนจัดการไฟล์ (แทน Database) ---
        private void InitializeDatabase()
        {
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }
        }

        private void LoadDataFromFile()
        {
            productList.Clear();
            if (File.Exists(filePath))
            {
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        var p = Product.FromFileString(line);
                        if (p != null) productList.Add(p);
                    }
                }
            }
        }

        private void SaveDataToFile()
        {
            var lines = productList.Select(p => p.ToFileString()).ToArray();
            File.WriteAllLines(filePath, lines);
        }

        private void RefreshGrid()
        {
            var sortedList = productList.OrderBy(p => p.ProductID).ToList();
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = sortedList;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("กรุณากรอกรหัสสินค้าและชื่อสินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtUnitPrice.Text, out _) || !int.TryParse(txtQuantity.Text, out _))
            {
                MessageBox.Show("ราคาและจำนวนต้องเป็นตัวเลขเท่านั้น", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtProductID.Text = "";
            txtProductID.ReadOnly = false;
            txtProductName.Text = "";
            cmbCategory.SelectedIndex = -1;
            txtUnitPrice.Text = "";
            txtQuantity.Text = "";
            txtSupplier.Text = "";
            cmbStatus.SelectedIndex = -1;
        }

        // --- Event Handlers ---

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (productList.Any(p => p.ProductID == txtProductID.Text))
            {
                MessageBox.Show("รหัสสินค้านี้มีอยู่แล้ว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var newProduct = new Product
            {
                ProductID = txtProductID.Text,
                ProductName = txtProductName.Text,
                Category = cmbCategory.Text,
                UnitPrice = decimal.Parse(txtUnitPrice.Text),
                Quantity = int.Parse(txtQuantity.Text),
                Supplier = txtSupplier.Text,
                Status = cmbStatus.Text
            };

            productList.Add(newProduct);
            SaveDataToFile();

            MessageBox.Show("บันทึกข้อมูลสำเร็จ");
            RefreshGrid();
            ClearInputs();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var existingProduct = productList.FirstOrDefault(p => p.ProductID == txtProductID.Text);

            if (existingProduct != null)
            {
                existingProduct.ProductName = txtProductName.Text;
                existingProduct.Category = cmbCategory.Text;
                existingProduct.UnitPrice = decimal.Parse(txtUnitPrice.Text);
                existingProduct.Quantity = int.Parse(txtQuantity.Text);
                existingProduct.Supplier = txtSupplier.Text;
                existingProduct.Status = cmbStatus.Text;

                SaveDataToFile();
                MessageBox.Show("แก้ไขข้อมูลสำเร็จ");
                RefreshGrid();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("ไม่พบรหัสสินค้าที่ต้องการแก้ไข");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text)) return;

            var confirm = MessageBox.Show($"คุณแน่ใจหรือไม่ที่จะลบสินค้า ID: {txtProductID.Text}?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                var itemToRemove = productList.FirstOrDefault(p => p.ProductID == txtProductID.Text);
                if (itemToRemove != null)
                {
                    productList.Remove(itemToRemove);
                    SaveDataToFile();

                    MessageBox.Show("ลบข้อมูลสำเร็จ");
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("ไม่พบข้อมูล");
                }
            }
        }

        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtProductID.Text = row.Cells["ProductID"].Value.ToString();
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                cmbCategory.Text = row.Cells["Category"].Value?.ToString();
                txtUnitPrice.Text = row.Cells["UnitPrice"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtSupplier.Text = row.Cells["Supplier"].Value?.ToString();
                cmbStatus.Text = row.Cells["Status"].Value?.ToString();

                txtProductID.ReadOnly = true;
            }
        }
    }

    // ==========================================
    // ส่วนที่ 2: Model Class (ต้องอยู่ข้างล่างสุดเสมอ)
    // ==========================================
    public class Product
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string Supplier { get; set; }
        public string Status { get; set; }

        public string ToFileString()
        {
            return $"{ProductID}|{ProductName}|{Category}|{UnitPrice}|{Quantity}|{Supplier}|{Status}";
        }

        public static Product FromFileString(string line)
        {
            var parts = line.Split('|');
            if (parts.Length < 7) return null;
            return new Product
            {
                ProductID = parts[0],
                ProductName = parts[1],
                Category = parts[2],
                UnitPrice = decimal.Parse(parts[3]),
                Quantity = int.Parse(parts[4]),
                Supplier = parts[5],
                Status = parts[6]
            };
        }
    }
}