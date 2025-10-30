using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;
namespace DoAnCShap
{
    public partial class Frm_Login : Form
    {
        public Frm_Login()
        {
            InitializeComponent();
        }

        Login_BUS bus = new Login_BUS();
        NhanVien nv = new NhanVien();
        private static bool _exiting;
        

        public void HienThiCV()
        {
        }
        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }


    
    

        
        public static string SetValueForText1 = "";
        public static string SetValueForText2 = "";

        public static string BtnPhanQuyen;
        public static string ID_USER = "";
        public static bool IsClose = false;
        public static bool QLNV;//4
        public static bool QLKH;
        public static bool QLLK;
        public static bool QLLLK;
        public static bool QLBH;
        public static bool BaoHanh;
        public static bool QLNCC;
        public static bool QLNK;
        public static bool PhanQuyenn;
        public static bool ThongKe;
        public static bool HoaDon;
        public static bool Setting;
        public static string TenTaiKhoan = "";//lấy thêm têm tài khoản nhé, 

      

        public bool KiemTraChucVu()
        {
            bool KiemTra = false;
            for (int i = 0; i < bus.GetLogin1(txtTenDN.Text).Rows.Count; i++)
            {
                if (bus.GetLogin1(txtTenDN.Text).Rows[i][1].ToString() == "CV01")
                    return KiemTra = true;
            }
            return KiemTra;
        }
        int demsolanLogin = 0;
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtTenDN.Text;
            string password = txtMatKhau.Text;

            int count = bus.GetLogin(username, password).Rows.Count;
            if (txtTenDN.Text == "")
            {
                labelMessBox.Text = "Tên Đăng Nhập Không Được để trống";
                return;
            }
            if (txtMatKhau.Text == "")
            {
                labelMessBox.Text = "Mật Khẩu Không Được để trống";
                return;
            }
            if (count == 0)
            {
                labelMessBox.Text = "Tên Đăng Nhập Hoặc mật khẩu không đúng";   

                if (KiemTraChucVu() == true)
                {
                    demsolanLogin++;
                    if (demsolanLogin == 5)
                    {
                        linklblQuenPass.Visible = true;
                    }
                    else
                    {

                    }

                }
            }
            else
            {
                TenTaiKhoan = bus.GetLogin(username, password).Rows[0][10].ToString();
                SetValueForText1 = username;
                Frm_Home frm1 = new Frm_Home();
                frm1.Show();
               
                this.Close();
            }

        }

       

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void linklblQuenPass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            Frm_LaylaiPass frm_LaylaiPass = new Frm_LaylaiPass();
            frm_LaylaiPass.Show();
        }

        private void Frm_Login_Load(object sender, EventArgs e)
        {
            txtTenDN.KeyDown += txtTenDN_KeyDown;
            txtMatKhau.KeyDown += txtMatKhau_KeyDown;

            txtTenDN.MouseEnter += txtTenDN_MouseEnter;
            txtTenDN.MouseLeave += txtTenDN_MouseLeave;
            txtMatKhau.MouseEnter += txtMatKhau_MouseEnter;
            txtMatKhau.MouseLeave += txtMatKhau_MouseLeave;
        }

        private void txtTenDN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtMatKhau.Focus();
                e.Handled = true; // Ngăn xử lý mặc định
                e.SuppressKeyPress = true;
            }
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick(); // Gọi sự kiện đăng nhập
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void txtTenDN_MouseEnter(object sender, EventArgs e)
        {
            txtTenDN.Cursor = Cursors.Hand;
        }

        private void txtTenDN_MouseLeave(object sender, EventArgs e)
        {
            txtTenDN.Cursor = Cursors.IBeam;
        }

        private void txtMatKhau_MouseEnter(object sender, EventArgs e)
        {
            txtMatKhau.Cursor = Cursors.Hand;
        }

        private void txtMatKhau_MouseLeave(object sender, EventArgs e)
        {
            txtMatKhau.Cursor = Cursors.IBeam;
        }
    }
}
