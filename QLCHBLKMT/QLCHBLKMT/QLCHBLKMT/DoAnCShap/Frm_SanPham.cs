using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;
using System.IO;

namespace DoAnCShap
{
    public partial class Frm_SanPham : Form
    {
        public Frm_SanPham()
        {
            InitializeComponent();
        }

        LinhKien_BUS bus = new LinhKien_BUS();
        LinhKien lk = new LinhKien();
        NhaSanXuat_BUS nsx = new NhaSanXuat_BUS();
        NhaCungCap_BUS ncc = new NhaCungCap_BUS();
        LoaiLinhKien_BUS llk = new LoaiLinhKien_BUS();
        int flag = 0;
        string TenHinh = "";
        public String DuongDanFolderHinh = @"C:\Users\Nguyen Khanh\source\repos\DATN\DoAnCShap\bin\Debug\ImageLK";
        public void DisPlay()
        {
            dataGridViewLK.DataSource = bus.GetData("");
            DataTable dt = bus.GetData("");
            
        }

        public void HienThiTimKiem(string condition)
        {
            dataGridViewLK.DataSource = bus.GetSearch("" + condition);
        }
        public void HienThiNSX()
        {
           
        }

        public void HienThiNhaCungCap()
        {
            cboNCC.DataSource = ncc.GetData("");
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "MaNCC";
        }
        public void HienThiLoaiLK()
        {
            cboMaLoai.DataSource = llk.GetData("");
            cboMaLoai.DisplayMember = "TenLLK";
            cboMaLoai.ValueMember = "MaLLK";
        }
        public void xulychucnang(Boolean b1, Boolean b2, Boolean b3)
        {
            btnThem.Enabled = b1;
            btnXoa.Enabled = b3;
            btnLuu.Enabled = b2;
            btnHuy.Enabled = b2;
        }


        public void XuLyTextBox(Boolean b1, Boolean b2)
        {
            txtMaLinhKien.Enabled = b1;
            txtTenLinhKien.Enabled = b1;
            cboMaLoai.Enabled = b1;
            cboNCC.Enabled = b1;
            txtDonViTinh.Enabled = b1;
            txtSoLuong.Enabled = b1;
            txtDonGia.Enabled = b1;
            txtKhuyenMai.Enabled = b1;
            txtTinhTrang.Enabled = b1;
            comboBoxBaoHanh.Enabled = b1;
            txtXuatXu.Enabled = b1;

        }

        public void Clear()
        {
            pictureBox1.Controls.Clear();
            txtMaLinhKien.Clear();
            txtTenLinhKien.Clear();
            cboMaLoai.ResetText();
            cboNCC.ResetText();
            txtDonViTinh.Clear();
            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtKhuyenMai.Clear();
            txtTinhTrang.Clear();
            txtMaLinhKien.Clear();
            comboBoxBaoHanh.ResetText();
            txtXuatXu.Clear();
            errorMes.Clear();
            pictureBox1.Image = null;

            
          
        }

        public string PhatSinhMaSP(DataTable d)
        {
            int sodong = d.Rows.Count;
            string macuoi;
            if (sodong > 9)
                macuoi = d.Rows[sodong - 1]["MaLK"].ToString().Substring(2, 2);
            else
                macuoi = d.Rows[sodong - 1]["MaLK"].ToString().Substring(3, 1);
            return (int.Parse(macuoi) + 1).ToString();
        }
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            pictureBox1.Controls.Clear();
            OpenFileDialog opFile = new OpenFileDialog();
            opFile.Title = "Select a Image";
            opFile.Filter = "Files|*.jpg;*.jpeg;*.png;....";
            if (opFile.ShowDialog() == DialogResult.OK)
            {
                TenHinh = opFile.FileName;
                pictureBox1.Image = new Bitmap(opFile.FileName);
                pictureBox1.ImageLocation = opFile.FileName;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
        public void LuuAnh()
        {
            try
            {
                File.Copy(TenHinh, Application.StartupPath + @"\ImageLK\" + Path.GetFileName(pictureBox1.ImageLocation));
            }
            catch
            {

            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xulychucnang(false, true, false);
            XuLyTextBox(true, false);
            Clear();
            if (bus.PhatSinhMa("").Rows.Count == 0)
            {
                txtMaLinhKien.Text = "LK00";
            }
            else
            {
                if (int.Parse(PhatSinhMaSP(bus.PhatSinhMa(""))) < 10)
                    txtMaLinhKien.Text = "LK0" + PhatSinhMaSP(bus.PhatSinhMa(""));
                else
                    txtMaLinhKien.Text = "LK" + PhatSinhMaSP(bus.PhatSinhMa(""));
            }
            flag = 1;
        }

        private void Frm_SanPham_Load(object sender, EventArgs e)
        {
            xulychucnang(true, false, false);
            XuLyTextBox(false, true);
            HienThiNhaCungCap();

            // làm thêm
            HienThiNSX();

            HienThiLoaiLK();
            DisPlay();
            Clear();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            errorMes.Clear();

            // 1. Kiểm tra dữ liệu trước
            if (!ValidateInputs()) return;

            // 2. Gán thông tin từ form vào DTO
            if (!GanThongTinLinhKien())
            {
                MessageBox.Show("Không thể lấy dữ liệu linh kiện. Vui lòng kiểm tra lại!");
                return;
            }

            // 3. Thêm hoặc sửa tùy theo flag
            try
            {
                if (flag == 1) // Thêm mới
                {
                    bus.AddData(lk);
                    MessageBox.Show("Thêm linh kiện thành công");
                }
                else if (flag == 2) // Sửa
                {
                    bus.EditData(lk);
                    MessageBox.Show("Cập nhật linh kiện thành công");
                }
                else
                {
                    MessageBox.Show("Chưa xác định trạng thái thêm/sửa.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Reset giao diện
            xulychucnang(true, false, false);
            XuLyTextBox(false, true);
            Clear();
            DisPlay();
        }

        private bool ValidateInputs()
        {
            // Kiểm tra các trường bắt buộc
            if (string.IsNullOrWhiteSpace(cboMaLoai.Text))
            {
                errorMes.SetError(cboMaLoai, "Bạn chưa chọn Mã Loại linh kiện.");
                cboMaLoai.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(cboNCC.Text))
            {
                errorMes.SetError(cboNCC, "Bạn chưa chọn Nhà cung cấp.");
                cboNCC.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(txtTenLinhKien.Text))
            {
                errorMes.SetError(txtTenLinhKien, "Tên linh kiện không được để trống.");
                txtTenLinhKien.Focus();
                return false;
            }

            // Kiểm tra trùng tên khi thêm mới
            if (flag == 1)
            {
                foreach (DataGridViewRow row in dataGridViewLK.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (txtTenLinhKien.Text.Trim().Equals(row.Cells["TenLK"].Value?.ToString().Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        errorMes.SetError(txtTenLinhKien, "Tên linh kiện đã tồn tại.");
                        txtTenLinhKien.Focus();
                        return false;
                    }
                }
            }
            // Kiểm tra trùng tên khi sửa (trừ bản ghi hiện tại)
            else if (flag == 2)
            {
                int currentRowIndex = dataGridViewLK.CurrentCell?.RowIndex ?? -1;
                for (int i = 0; i < dataGridViewLK.Rows.Count; i++)
                {
                    if (i == currentRowIndex) continue;
                    var existingName = dataGridViewLK.Rows[i].Cells["TenLK"].Value?.ToString().Trim();
                    if (txtTenLinhKien.Text.Trim().Equals(existingName, StringComparison.OrdinalIgnoreCase))
                    {
                        errorMes.SetError(txtTenLinhKien, "Tên linh kiện đã tồn tại.");
                        txtTenLinhKien.Focus();
                        return false;
                    }
                }
            }

            // Các kiểm tra khác
            if (string.IsNullOrWhiteSpace(comboBoxBaoHanh.Text))
            {
                errorMes.SetError(comboBoxBaoHanh, "Bạn chưa chọn thời gian bảo hành.");
                comboBoxBaoHanh.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtXuatXu.Text))
            {
                errorMes.SetError(txtXuatXu, "Bạn chưa nhập xuất xứ linh kiện.");
                txtXuatXu.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTinhTrang.Text))
            {
                errorMes.SetError(txtTinhTrang, "Bạn chưa nhập tình trạng linh kiện.");
                txtTinhTrang.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDonViTinh.Text))
            {
                errorMes.SetError(txtDonViTinh, "Bạn chưa nhập đơn vị tính.");
                txtDonViTinh.Focus();
                return false;
            }
            if (!int.TryParse(txtDonGia.Text, out int donGia) || donGia < 0)
            {
                errorMes.SetError(txtDonGia, "Đơn giá phải là số nguyên >= 0.");
                txtDonGia.Focus();
                return false;
            }
            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0)
            {
                errorMes.SetError(txtSoLuong, "Số lượng phải là số nguyên >= 0.");
                txtSoLuong.Focus();
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtKhuyenMai.Text))
            {
                if (!int.TryParse(txtKhuyenMai.Text, out int khuyenMai) || khuyenMai < 0)
                {
                    errorMes.SetError(txtKhuyenMai, "Khuyến mãi phải là số nguyên >= 0.");
                    txtKhuyenMai.Focus();
                    return false;
                }
            }

            return true; // Nếu tất cả đều hợp lệ
        }


        private bool GanThongTinLinhKien()
        {
            try
            {
                lk.MaLK = txtMaLinhKien.Text.Trim();
                lk.MaLLK = (cboMaLoai.SelectedValue?.ToString() ?? "").Trim();
                lk.MaNCC = (cboNCC.SelectedValue?.ToString() ?? "").Trim();
                lk.TenLK = txtTenLinhKien.Text.Trim();
                lk.BaoHanh = comboBoxBaoHanh.Text.Trim();
                lk.XuatXu = txtXuatXu.Text.Trim();
                lk.TinhTrang = txtTinhTrang.Text.Trim();
                lk.DonViTinh = txtDonViTinh.Text.Trim();

                lk.DonGia = ParseIntSafe(txtDonGia.Text);
                lk.SoLuongTon = ParseIntSafe(txtSoLuong.Text);
                lk.KhuyenMai = ParseIntSafe(txtKhuyenMai.Text);

                if (pictureBox1.Image == null || string.IsNullOrEmpty(pictureBox1.ImageLocation))
                {
                    lk.HinhAnh = "Không";
                }
                else
                {
                    lk.HinhAnh = Path.GetFileName(pictureBox1.ImageLocation);
                    LuuAnh();
                }

                lk.TrangThai = "1";
                return true;
            }
            catch
            {
                return false;
            }
        }

        private int ParseIntSafe(string text)
        {
            return int.TryParse(text.Trim(), out int result) ? result : 0;
        }


        public void HienThiLK_TXT(int vitri, DataTable d)
        {
            try
            {
                txtMaLinhKien.Text = d.Rows[vitri]["MaLK"].ToString();
                cboMaLoai.Text = d.Rows[vitri]["TenLLK"].ToString();
                cboNCC.Text = d.Rows[vitri]["TenNCC"].ToString();
                txtTenLinhKien.Text = d.Rows[vitri]["TenLK"].ToString();
                comboBoxBaoHanh.Text = d.Rows[vitri]["BaoHanh"].ToString();
                txtXuatXu.Text = d.Rows[vitri]["XuatXu"].ToString();
                //làm thêm
                txtTinhTrang.Text = d.Rows[vitri]["TinhTrang"].ToString();
                txtDonViTinh.Text = d.Rows[vitri]["DonViTinh"].ToString();
                txtDonGia.Text = d.Rows[vitri]["DonGia"].ToString();
                txtSoLuong.Text = d.Rows[vitri]["SoLuongTon"].ToString();
                txtKhuyenMai.Text = d.Rows[vitri]["KhuyenMai"].ToString();
                string[] b = d.Rows[vitri]["HinhAnh"].ToString().Split(';');
                pictureBox1.Controls.Clear();
                try
                {
                    int n;
                    if (b.Length == 1)
                        n = b.Length;
                    else
                        n = b.Length - 1;
                    for (int i = 0; i < n; i++)
                    {
                        PictureBox p = new PictureBox();
                        Size s = new Size(197, 158);
                        p.Size = s;
                        p.SizeMode = PictureBoxSizeMode.StretchImage;
                        pictureBox1.Controls.Add(p);
                        Bitmap a = new Bitmap(DuongDanFolderHinh + "\\" + b[i]);
                        p.Image = a;
                        TenHinh = b[i];

                    }
                }
                catch
                {

                }
            }
            catch
            {

            }
        }

        private void dataGridViewLK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // tránh lỗi khi click header

            try
            {
                DataGridViewRow row = dataGridViewLK.Rows[e.RowIndex];
                txtMaLinhKien.Text = row.Cells["MaLK"].Value?.ToString();
                cboMaLoai.Text = row.Cells["MaLLK"].Value?.ToString();
                cboNCC.Text = row.Cells["MaNCC"].Value?.ToString();
              // cboNSX.Text = row.Cells["MaNSX"].Value?.ToString();
                txtTenLinhKien.Text = row.Cells["TenLK"].Value?.ToString();
                comboBoxBaoHanh.Text = row.Cells["BaoHanh"].Value?.ToString();
                txtXuatXu.Text = row.Cells["XuatXu"].Value?.ToString();
                txtTinhTrang.Text = row.Cells["TinhTrang"].Value?.ToString();
                txtDonViTinh.Text = row.Cells["DonViTinh"].Value?.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
                txtKhuyenMai.Text = row.Cells["KhuyenMai"].Value?.ToString();

                // Load ảnh
                string[] b = row.Cells["HinhAnh"].Value?.ToString().Split(';');
                pictureBox1.Controls.Clear();

                if (b != null)
                {
                    int n = b.Length == 1 ? 1 : b.Length - 1;
                    for (int i = 0; i < n; i++)
                    {
                        PictureBox p = new PictureBox();
                        p.Size = new Size(197, 158);
                        p.SizeMode = PictureBoxSizeMode.StretchImage;
                        pictureBox1.Controls.Add(p);
                        string path = Application.StartupPath + @"\ImageLK\" + b[i];
                        if (System.IO.File.Exists(path))
                        {
                            Bitmap a = new Bitmap(path);
                            p.Image = a;
                        }
                        TenHinh = b[i];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi CellClick: " + ex.Message);
            }

            XuLyTextBox(true, false);
            xulychucnang(true, true, true);
            flag = 2;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                lk.MaLK = txtMaLinhKien.Text;
                bus.DeleteData(lk);
                MessageBox.Show("Xóa Linh Kiện Thành Công");
                XuLyTextBox(false, true);
                Clear();
                DisPlay();
            }
            catch
            {

            }
        }

        private void dataGridViewLK_DoubleClick(object sender, EventArgs e)
        {
            flag = 2;
            xulychucnang(false, true, true);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string condition = txtSearch.Text;
            HienThiTimKiem(condition);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult KQ = MessageBox.Show("Bạn có muốn hủy hay không ?", "Thông Báo !!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (KQ == DialogResult.Yes)
            {
                xulychucnang(true, false, false);
                XuLyTextBox(false, true);
                Clear();
            }
            else
            {

            }
        }


        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) == false && char.IsControl(e.KeyChar) == false)
            {
                e.Handled = true;
            }
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) == false && char.IsControl(e.KeyChar) == false)
            {
                e.Handled = true;
            }
        }

        private void dataGridViewLK_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            dataGridViewLK.Rows[e.RowIndex].Cells[0].Value = (e.RowIndex + 1).ToString();
        }

        private void txtMaLinhKien_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void txtKhuyenMai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) == false && char.IsControl(e.KeyChar) == false)
            {
                e.Handled = true;
            }
        }

      
    }
}
