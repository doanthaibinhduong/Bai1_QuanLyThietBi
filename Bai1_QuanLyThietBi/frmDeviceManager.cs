using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Bai1_QuanLyThietBi
{
    public partial class frmDeviceManager : Form
    {
        private TextBox txtDeviceId;
        private TextBox txtDeviceName;
        private ComboBox cboCategory;
        private TextBox txtPrice;
        private NumericUpDown numQuantity;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private DataGridView dgvDevices;
        private ErrorProvider errorProvider;

        private BindingList<Product> _deviceList;
        private BindingSource _bindingSource;
        private int _autoId = 1;

        public frmDeviceManager()
        {
            InitializeComponent();
            InitializeCustomUI();
            SetupDataBinding();
        }

        private void InitializeCustomUI()
        {
            this.Text = "Bài 1: Quản Lý Danh Mục Thiết Bị Điện Tử";
            this.Size = new Size(880, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            errorProvider = new ErrorProvider
            {
                BlinkStyle = ErrorBlinkStyle.NeverBlink
            };

            // GroupBox Nhập liệu
            GroupBox grpInput = new GroupBox
            {
                Text = "Thông tin thiết bị",
                Location = new Point(15, 12),
                Size = new Size(830, 150)
            };

            grpInput.Controls.Add(new Label { Text = "Mã thiết bị:", Location = new Point(20, 32), AutoSize = true });
            txtDeviceId = new TextBox { Location = new Point(120, 29), Width = 180, ReadOnly = true, BackColor = Color.WhiteSmoke };
            grpInput.Controls.Add(txtDeviceId);

            grpInput.Controls.Add(new Label { Text = "Tên thiết bị:", Location = new Point(20, 70), AutoSize = true });
            txtDeviceName = new TextBox { Location = new Point(120, 67), Width = 260 };
            grpInput.Controls.Add(txtDeviceName);

            grpInput.Controls.Add(new Label { Text = "Loại thiết bị:", Location = new Point(20, 108), AutoSize = true });
            cboCategory = new ComboBox
            {
                Location = new Point(120, 105),
                Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboCategory.Items.AddRange(new object[] { "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện", "Thiết bị gia dụng" });
            grpInput.Controls.Add(cboCategory);

            grpInput.Controls.Add(new Label { Text = "Đơn giá (VNĐ):", Location = new Point(440, 32), AutoSize = true });
            txtPrice = new TextBox { Location = new Point(550, 29), Width = 220 };
            grpInput.Controls.Add(txtPrice);

            grpInput.Controls.Add(new Label { Text = "Số lượng tồn:", Location = new Point(440, 70), AutoSize = true });
            numQuantity = new NumericUpDown
            {
                Location = new Point(550, 67),
                Width = 220,
                Minimum = 0,
                Maximum = 100000
            };
            grpInput.Controls.Add(numQuantity);

            this.Controls.Add(grpInput);

            // Khu vực nút chức năng
            btnAdd = new Button { Text = "Thêm mới", Location = new Point(15, 172), Size = new Size(110, 36) };
            btnUpdate = new Button { Text = "Cập nhật", Location = new Point(135, 172), Size = new Size(110, 36) };
            btnDelete = new Button { Text = "Xóa", Location = new Point(255, 172), Size = new Size(110, 36) };
            btnClear = new Button { Text = "Làm mới / Hủy", Location = new Point(375, 172), Size = new Size(130, 36) };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();

            this.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // DataGridView cấu hình cột hoàn toàn bằng code
            dgvDevices = new DataGridView
            {
                Location = new Point(15, 220),
                Size = new Size(830, 285),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "Mã thiết bị",
                DataPropertyName = "Id",
                FillWeight = 15
            });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = "Name",
                FillWeight = 35
            });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = "Category",
                FillWeight = 20
            });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá (VNĐ)",
                DataPropertyName = "Price",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng tồn",
                DataPropertyName = "Quantity",
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvDevices.SelectionChanged += DgvDevices_SelectionChanged;
            this.Controls.Add(dgvDevices);
        }

        private void SetupDataBinding()
        {
            _deviceList = new BindingList<Product>
            {
                new Product { Id = "TB001", Name = "iPhone 16 Pro Max", Category = "Điện thoại", Price = 34990000, Quantity = 12 },
                new Product { Id = "TB002", Name = "MacBook Air M3 13 inch", Category = "Laptop", Price = 27500000, Quantity = 7 },
                new Product { Id = "TB003", Name = "Chuột Logitech MX Master 3S", Category = "Phụ kiện", Price = 2490000, Quantity = 25 }
            };
            _autoId = 4;

            _bindingSource = new BindingSource
            {
                DataSource = _deviceList
            };
            dgvDevices.DataSource = _bindingSource;
            ClearInputs();
        }

        private bool ValidateInputs(out decimal price)
        {
            errorProvider.Clear();
            bool isValid = true;
            price = 0;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0.");
                isValid = false;
            }

            return isValid;
        }

        private void DgvDevices_SelectionChanged(object sender, EventArgs e)
        {
            if (_bindingSource != null && _bindingSource.Current is Product selected)
            {
                txtDeviceId.Text = selected.Id;
                txtDeviceName.Text = selected.Name;
                cboCategory.SelectedItem = selected.Category;
                txtPrice.Text = selected.Price.ToString("0");
                numQuantity.Value = selected.Quantity;
                errorProvider.Clear();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price)) return;

            Product newItem = new Product
            {
                Id = string.Format("TB{0:D3}", _autoId++),
                Name = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            _deviceList.Add(newItem);
            _bindingSource.Position = _deviceList.Count - 1;
            ClearInputs();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is Product selected)
            {
                if (!ValidateInputs(out decimal price)) return;

                selected.Name = txtDeviceName.Text.Trim();
                selected.Category = cboCategory.SelectedItem.ToString();
                selected.Price = price;
                selected.Quantity = (int)numQuantity.Value;
                _bindingSource.ResetCurrentItem();
                MessageBox.Show("Cập nhật thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is Product selected)
            {
                DialogResult result = MessageBox.Show(
                    string.Format("Bạn có chắc chắn muốn xóa thiết bị '{0}' không?", selected.Name),
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _deviceList.Remove(selected);
                    ClearInputs();
                }
            }
        }

        private void ClearInputs()
        {
            txtDeviceId.Text = string.Format("TB{0:D3}", _autoId);
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            errorProvider.Clear();
            txtDeviceName.Focus();
        }
    }
}
