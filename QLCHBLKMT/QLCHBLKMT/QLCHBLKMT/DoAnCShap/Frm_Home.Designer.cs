
namespace DoAnCShap
{
    partial class Frm_Home
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Home));
            this.panelChildForm = new System.Windows.Forms.Panel();
            this.groupGioiThieu = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelBot = new System.Windows.Forms.Panel();
            this.labeldateTime = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnThuNho = new System.Windows.Forms.Button();
            this.labelHienThiTenDangNhap = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lbl_HienThiForm = new System.Windows.Forms.Label();
            this.panelSideMenu = new System.Windows.Forms.Panel();
            this.btnSetting = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnPhanQuyen = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnBaohanh = new System.Windows.Forms.Button();
            this.btnBanHang = new System.Windows.Forms.Button();
            this.btnNhaSanXuat = new System.Windows.Forms.Button();
            this.btnNhaCungCap = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLoaiLK = new System.Windows.Forms.Button();
            this.btnLinhKien = new System.Windows.Forms.Button();
            this.btnPhieuNhap = new System.Windows.Forms.Button();
            this.btnHoaDon = new System.Windows.Forms.Button();
            this.btnKhachHang = new System.Windows.Forms.Button();
            this.btnNhanVien = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.panelChildForm.SuspendLayout();
            this.groupGioiThieu.SuspendLayout();
            this.panelBot.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelSideMenu.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelChildForm
            // 
            this.panelChildForm.BackColor = System.Drawing.Color.White;
            this.panelChildForm.Controls.Add(this.groupGioiThieu);
            this.panelChildForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChildForm.Location = new System.Drawing.Point(305, 62);
            this.panelChildForm.Margin = new System.Windows.Forms.Padding(4);
            this.panelChildForm.Name = "panelChildForm";
            this.panelChildForm.Size = new System.Drawing.Size(1099, 655);
            this.panelChildForm.TabIndex = 25;
            // 
            // groupGioiThieu
            // 
            this.groupGioiThieu.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupGioiThieu.Controls.Add(this.label3);
            this.groupGioiThieu.Controls.Add(this.lblName);
            this.groupGioiThieu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupGioiThieu.Location = new System.Drawing.Point(82, 33);
            this.groupGioiThieu.Margin = new System.Windows.Forms.Padding(4);
            this.groupGioiThieu.Name = "groupGioiThieu";
            this.groupGioiThieu.Padding = new System.Windows.Forms.Padding(4);
            this.groupGioiThieu.Size = new System.Drawing.Size(941, 586);
            this.groupGioiThieu.TabIndex = 12;
            this.groupGioiThieu.TabStop = false;
            this.groupGioiThieu.Text = "Giới Thiệu";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(201, 202);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 25);
            this.label3.TabIndex = 84;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Red;
            this.lblName.Location = new System.Drawing.Point(199, 62);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(518, 37);
            this.lblName.TabIndex = 76;
            this.lblName.Text = "PHẦN MỀM BÁN LINH KIỆN ĐIỆN THOẠI";
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panelBot
            // 
            this.panelBot.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.panelBot.Controls.Add(this.labeldateTime);
            this.panelBot.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.panelBot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBot.Location = new System.Drawing.Point(305, 717);
            this.panelBot.Margin = new System.Windows.Forms.Padding(4);
            this.panelBot.Name = "panelBot";
            this.panelBot.Size = new System.Drawing.Size(1099, 55);
            this.panelBot.TabIndex = 24;
            // 
            // labeldateTime
            // 
            this.labeldateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labeldateTime.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.labeldateTime.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.labeldateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeldateTime.ForeColor = System.Drawing.Color.White;
            this.labeldateTime.Location = new System.Drawing.Point(660, 7);
            this.labeldateTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labeldateTime.Name = "labeldateTime";
            this.labeldateTime.Size = new System.Drawing.Size(423, 41);
            this.labeldateTime.TabIndex = 1;
            this.labeldateTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labeldateTime.Visible = false;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.panelTop.Controls.Add(this.btnThuNho);
            this.panelTop.Controls.Add(this.labelHienThiTenDangNhap);
            this.panelTop.Controls.Add(this.btnLogout);
            this.panelTop.Controls.Add(this.lbl_HienThiForm);
            this.panelTop.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(305, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1099, 62);
            this.panelTop.TabIndex = 23;
            // 
            // btnThuNho
            // 
            this.btnThuNho.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnThuNho.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnThuNho.FlatAppearance.BorderSize = 0;
            this.btnThuNho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuNho.Image = ((System.Drawing.Image)(resources.GetObject("btnThuNho.Image")));
            this.btnThuNho.Location = new System.Drawing.Point(8, 7);
            this.btnThuNho.Margin = new System.Windows.Forms.Padding(4);
            this.btnThuNho.Name = "btnThuNho";
            this.btnThuNho.Size = new System.Drawing.Size(68, 43);
            this.btnThuNho.TabIndex = 5;
            this.btnThuNho.UseVisualStyleBackColor = false;
            this.btnThuNho.Click += new System.EventHandler(this.iconBtnThuNho_Click);
            // 
            // labelHienThiTenDangNhap
            // 
            this.labelHienThiTenDangNhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHienThiTenDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.labelHienThiTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHienThiTenDangNhap.ForeColor = System.Drawing.Color.White;
            this.labelHienThiTenDangNhap.Location = new System.Drawing.Point(835, 7);
            this.labelHienThiTenDangNhap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHienThiTenDangNhap.Name = "labelHienThiTenDangNhap";
            this.labelHienThiTenDangNhap.Size = new System.Drawing.Size(188, 43);
            this.labelHienThiTenDangNhap.TabIndex = 4;
            this.labelHienThiTenDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelHienThiTenDangNhap.Click += new System.EventHandler(this.labelHienThiTenDangNhap_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.Location = new System.Drawing.Point(1044, 7);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(51, 43);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lbl_HienThiForm
            // 
            this.lbl_HienThiForm.BackColor = System.Drawing.Color.Transparent;
            this.lbl_HienThiForm.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_HienThiForm.ForeColor = System.Drawing.Color.White;
            this.lbl_HienThiForm.Location = new System.Drawing.Point(116, 11);
            this.lbl_HienThiForm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_HienThiForm.Name = "lbl_HienThiForm";
            this.lbl_HienThiForm.Size = new System.Drawing.Size(393, 34);
            this.lbl_HienThiForm.TabIndex = 0;
            this.lbl_HienThiForm.Text = "\r\nHome";
            this.lbl_HienThiForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelSideMenu
            // 
            this.panelSideMenu.AutoScroll = true;
            this.panelSideMenu.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.panelSideMenu.Controls.Add(this.btnSetting);
            this.panelSideMenu.Controls.Add(this.btnProfile);
            this.panelSideMenu.Controls.Add(this.btnPhanQuyen);
            this.panelSideMenu.Controls.Add(this.btnThongKe);
            this.panelSideMenu.Controls.Add(this.btnBaohanh);
            this.panelSideMenu.Controls.Add(this.btnBanHang);
            this.panelSideMenu.Controls.Add(this.btnNhaSanXuat);
            this.panelSideMenu.Controls.Add(this.btnNhaCungCap);
            this.panelSideMenu.Controls.Add(this.btnExit);
            this.panelSideMenu.Controls.Add(this.btnLoaiLK);
            this.panelSideMenu.Controls.Add(this.btnLinhKien);
            this.panelSideMenu.Controls.Add(this.btnPhieuNhap);
            this.panelSideMenu.Controls.Add(this.btnHoaDon);
            this.panelSideMenu.Controls.Add(this.btnKhachHang);
            this.panelSideMenu.Controls.Add(this.btnNhanVien);
            this.panelSideMenu.Controls.Add(this.panelLogo);
            this.panelSideMenu.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.panelSideMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideMenu.Location = new System.Drawing.Point(0, 0);
            this.panelSideMenu.Margin = new System.Windows.Forms.Padding(4);
            this.panelSideMenu.Name = "panelSideMenu";
            this.panelSideMenu.Size = new System.Drawing.Size(305, 772);
            this.panelSideMenu.TabIndex = 0;
            // 
            // btnSetting
            // 
            this.btnSetting.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnSetting.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnSetting.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnSetting.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSetting.FlatAppearance.BorderSize = 0;
            this.btnSetting.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetting.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnSetting.ForeColor = System.Drawing.Color.White;
            this.btnSetting.Image = ((System.Drawing.Image)(resources.GetObject("btnSetting.Image")));
            this.btnSetting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSetting.Location = new System.Drawing.Point(0, 852);
            this.btnSetting.Margin = new System.Windows.Forms.Padding(4);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnSetting.Size = new System.Drawing.Size(284, 48);
            this.btnSetting.TabIndex = 1;
            this.btnSetting.Text = "Cài Đặt";
            this.btnSetting.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSetting.UseVisualStyleBackColor = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click_1);
            // 
            // btnProfile
            // 
            this.btnProfile.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnProfile.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnProfile.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnProfile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProfile.FlatAppearance.BorderSize = 0;
            this.btnProfile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.Image = ((System.Drawing.Image)(resources.GetObject("btnProfile.Image")));
            this.btnProfile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfile.Location = new System.Drawing.Point(0, 795);
            this.btnProfile.Margin = new System.Windows.Forms.Padding(4);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnProfile.Size = new System.Drawing.Size(284, 57);
            this.btnProfile.TabIndex = 18;
            this.btnProfile.Text = "Thông tin cá nhân";
            this.btnProfile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnProfile.UseVisualStyleBackColor = false;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnPhanQuyen
            // 
            this.btnPhanQuyen.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnPhanQuyen.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnPhanQuyen.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnPhanQuyen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPhanQuyen.FlatAppearance.BorderSize = 0;
            this.btnPhanQuyen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnPhanQuyen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnPhanQuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhanQuyen.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnPhanQuyen.ForeColor = System.Drawing.Color.White;
            this.btnPhanQuyen.Image = ((System.Drawing.Image)(resources.GetObject("btnPhanQuyen.Image")));
            this.btnPhanQuyen.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPhanQuyen.Location = new System.Drawing.Point(0, 738);
            this.btnPhanQuyen.Margin = new System.Windows.Forms.Padding(4);
            this.btnPhanQuyen.Name = "btnPhanQuyen";
            this.btnPhanQuyen.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnPhanQuyen.Size = new System.Drawing.Size(284, 57);
            this.btnPhanQuyen.TabIndex = 17;
            this.btnPhanQuyen.Text = "Phân quyền";
            this.btnPhanQuyen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPhanQuyen.UseVisualStyleBackColor = false;
            this.btnPhanQuyen.Click += new System.EventHandler(this.btnPhanQuyen_Click_1);
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnThongKe.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnThongKe.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnThongKe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Image = ((System.Drawing.Image)(resources.GetObject("btnThongKe.Image")));
            this.btnThongKe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThongKe.Location = new System.Drawing.Point(0, 681);
            this.btnThongKe.Margin = new System.Windows.Forms.Padding(4);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnThongKe.Size = new System.Drawing.Size(284, 57);
            this.btnThongKe.TabIndex = 16;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click_1);
            // 
            // btnBaohanh
            // 
            this.btnBaohanh.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnBaohanh.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnBaohanh.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnBaohanh.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBaohanh.FlatAppearance.BorderSize = 0;
            this.btnBaohanh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnBaohanh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnBaohanh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaohanh.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnBaohanh.ForeColor = System.Drawing.Color.White;
            this.btnBaohanh.Image = ((System.Drawing.Image)(resources.GetObject("btnBaohanh.Image")));
            this.btnBaohanh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBaohanh.Location = new System.Drawing.Point(0, 624);
            this.btnBaohanh.Margin = new System.Windows.Forms.Padding(4);
            this.btnBaohanh.Name = "btnBaohanh";
            this.btnBaohanh.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnBaohanh.Size = new System.Drawing.Size(284, 57);
            this.btnBaohanh.TabIndex = 15;
            this.btnBaohanh.Text = "Bảo hành";
            this.btnBaohanh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBaohanh.UseVisualStyleBackColor = false;
            this.btnBaohanh.Click += new System.EventHandler(this.btnBaohanh_Click_1);
            // 
            // btnBanHang
            // 
            this.btnBanHang.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnBanHang.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnBanHang.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnBanHang.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBanHang.FlatAppearance.BorderSize = 0;
            this.btnBanHang.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnBanHang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnBanHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBanHang.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnBanHang.ForeColor = System.Drawing.Color.White;
            this.btnBanHang.Image = ((System.Drawing.Image)(resources.GetObject("btnBanHang.Image")));
            this.btnBanHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBanHang.Location = new System.Drawing.Point(0, 567);
            this.btnBanHang.Margin = new System.Windows.Forms.Padding(4);
            this.btnBanHang.Name = "btnBanHang";
            this.btnBanHang.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnBanHang.Size = new System.Drawing.Size(284, 57);
            this.btnBanHang.TabIndex = 14;
            this.btnBanHang.Text = "Bán hàng";
            this.btnBanHang.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBanHang.UseVisualStyleBackColor = false;
            this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
            // 
            // btnNhaSanXuat
            // 
            this.btnNhaSanXuat.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnNhaSanXuat.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnNhaSanXuat.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnNhaSanXuat.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhaSanXuat.FlatAppearance.BorderSize = 0;
            this.btnNhaSanXuat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnNhaSanXuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnNhaSanXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhaSanXuat.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnNhaSanXuat.ForeColor = System.Drawing.Color.White;
            this.btnNhaSanXuat.Image = ((System.Drawing.Image)(resources.GetObject("btnNhaSanXuat.Image")));
            this.btnNhaSanXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhaSanXuat.Location = new System.Drawing.Point(0, 510);
            this.btnNhaSanXuat.Margin = new System.Windows.Forms.Padding(4);
            this.btnNhaSanXuat.Name = "btnNhaSanXuat";
            this.btnNhaSanXuat.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnNhaSanXuat.Size = new System.Drawing.Size(284, 57);
            this.btnNhaSanXuat.TabIndex = 21;
            this.btnNhaSanXuat.Text = "Nhà sản xuất";
            this.btnNhaSanXuat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNhaSanXuat.UseVisualStyleBackColor = false;
            this.btnNhaSanXuat.Click += new System.EventHandler(this.btnNhaSanXuat_Click_1);
            // 
            // btnNhaCungCap
            // 
            this.btnNhaCungCap.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnNhaCungCap.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnNhaCungCap.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnNhaCungCap.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhaCungCap.FlatAppearance.BorderSize = 0;
            this.btnNhaCungCap.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnNhaCungCap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnNhaCungCap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhaCungCap.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnNhaCungCap.ForeColor = System.Drawing.Color.White;
            this.btnNhaCungCap.Image = ((System.Drawing.Image)(resources.GetObject("btnNhaCungCap.Image")));
            this.btnNhaCungCap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhaCungCap.Location = new System.Drawing.Point(0, 448);
            this.btnNhaCungCap.Margin = new System.Windows.Forms.Padding(4);
            this.btnNhaCungCap.Name = "btnNhaCungCap";
            this.btnNhaCungCap.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnNhaCungCap.Size = new System.Drawing.Size(284, 62);
            this.btnNhaCungCap.TabIndex = 13;
            this.btnNhaCungCap.Text = "Nhà cung cấp";
            this.btnNhaCungCap.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNhaCungCap.UseVisualStyleBackColor = false;
            this.btnNhaCungCap.Click += new System.EventHandler(this.btnNhaCungCap_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.ForeColor = System.Drawing.Color.Silver;
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.Location = new System.Drawing.Point(0, 900);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnExit.Size = new System.Drawing.Size(284, 55);
            this.btnExit.TabIndex = 12;
            this.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnLoaiLK
            // 
            this.btnLoaiLK.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnLoaiLK.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnLoaiLK.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnLoaiLK.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLoaiLK.FlatAppearance.BorderSize = 0;
            this.btnLoaiLK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnLoaiLK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnLoaiLK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoaiLK.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnLoaiLK.ForeColor = System.Drawing.Color.White;
            this.btnLoaiLK.Image = ((System.Drawing.Image)(resources.GetObject("btnLoaiLK.Image")));
            this.btnLoaiLK.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLoaiLK.Location = new System.Drawing.Point(0, 393);
            this.btnLoaiLK.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoaiLK.Name = "btnLoaiLK";
            this.btnLoaiLK.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnLoaiLK.Size = new System.Drawing.Size(284, 55);
            this.btnLoaiLK.TabIndex = 2;
            this.btnLoaiLK.Text = "Loại linh kiện";
            this.btnLoaiLK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLoaiLK.UseVisualStyleBackColor = false;
            this.btnLoaiLK.Click += new System.EventHandler(this.btnLoaiLK_Click);
            // 
            // btnLinhKien
            // 
            this.btnLinhKien.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnLinhKien.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnLinhKien.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnLinhKien.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLinhKien.FlatAppearance.BorderSize = 0;
            this.btnLinhKien.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnLinhKien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnLinhKien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLinhKien.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnLinhKien.ForeColor = System.Drawing.Color.White;
            this.btnLinhKien.Image = ((System.Drawing.Image)(resources.GetObject("btnLinhKien.Image")));
            this.btnLinhKien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLinhKien.Location = new System.Drawing.Point(0, 338);
            this.btnLinhKien.Margin = new System.Windows.Forms.Padding(4);
            this.btnLinhKien.Name = "btnLinhKien";
            this.btnLinhKien.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnLinhKien.Size = new System.Drawing.Size(284, 55);
            this.btnLinhKien.TabIndex = 2;
            this.btnLinhKien.Text = "Linh kiện";
            this.btnLinhKien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLinhKien.UseVisualStyleBackColor = false;
            this.btnLinhKien.Click += new System.EventHandler(this.btnLinhKien_Click);
            // 
            // btnPhieuNhap
            // 
            this.btnPhieuNhap.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnPhieuNhap.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnPhieuNhap.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnPhieuNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPhieuNhap.FlatAppearance.BorderSize = 0;
            this.btnPhieuNhap.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnPhieuNhap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnPhieuNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhieuNhap.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnPhieuNhap.ForeColor = System.Drawing.Color.White;
            this.btnPhieuNhap.Image = ((System.Drawing.Image)(resources.GetObject("btnPhieuNhap.Image")));
            this.btnPhieuNhap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPhieuNhap.Location = new System.Drawing.Point(0, 283);
            this.btnPhieuNhap.Margin = new System.Windows.Forms.Padding(4);
            this.btnPhieuNhap.Name = "btnPhieuNhap";
            this.btnPhieuNhap.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnPhieuNhap.Size = new System.Drawing.Size(284, 55);
            this.btnPhieuNhap.TabIndex = 2;
            this.btnPhieuNhap.Text = "Nhập hàng";
            this.btnPhieuNhap.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPhieuNhap.UseVisualStyleBackColor = false;
            this.btnPhieuNhap.Click += new System.EventHandler(this.btnPhieuNhap_Click);
            // 
            // btnHoaDon
            // 
            this.btnHoaDon.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnHoaDon.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnHoaDon.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnHoaDon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHoaDon.FlatAppearance.BorderSize = 0;
            this.btnHoaDon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnHoaDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoaDon.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnHoaDon.Image = ((System.Drawing.Image)(resources.GetObject("btnHoaDon.Image")));
            this.btnHoaDon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHoaDon.Location = new System.Drawing.Point(0, 228);
            this.btnHoaDon.Margin = new System.Windows.Forms.Padding(4);
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnHoaDon.Size = new System.Drawing.Size(284, 55);
            this.btnHoaDon.TabIndex = 2;
            this.btnHoaDon.Text = "Quản lý hóa đơn bán";
            this.btnHoaDon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnHoaDon.UseVisualStyleBackColor = false;
            this.btnHoaDon.Click += new System.EventHandler(this.btnHoaDon_Click);
            // 
            // btnKhachHang
            // 
            this.btnKhachHang.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnKhachHang.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnKhachHang.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnKhachHang.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnKhachHang.FlatAppearance.BorderSize = 0;
            this.btnKhachHang.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnKhachHang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhachHang.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnKhachHang.ForeColor = System.Drawing.Color.White;
            this.btnKhachHang.Image = ((System.Drawing.Image)(resources.GetObject("btnKhachHang.Image")));
            this.btnKhachHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKhachHang.Location = new System.Drawing.Point(0, 173);
            this.btnKhachHang.Margin = new System.Windows.Forms.Padding(4);
            this.btnKhachHang.Name = "btnKhachHang";
            this.btnKhachHang.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnKhachHang.Size = new System.Drawing.Size(284, 55);
            this.btnKhachHang.TabIndex = 2;
            this.btnKhachHang.Text = "Quản lý khách hàng";
            this.btnKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKhachHang.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKhachHang.UseVisualStyleBackColor = false;
            this.btnKhachHang.Click += new System.EventHandler(this.btnKhachHang_Click);
            // 
            // btnNhanVien
            // 
            this.btnNhanVien.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.btnNhanVien.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnNhanVien.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.btnNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhanVien.FlatAppearance.BorderSize = 0;
            this.btnNhanVien.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnNhanVien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.btnNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanVien.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.btnNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnNhanVien.Image = ((System.Drawing.Image)(resources.GetObject("btnNhanVien.Image")));
            this.btnNhanVien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhanVien.Location = new System.Drawing.Point(0, 113);
            this.btnNhanVien.Margin = new System.Windows.Forms.Padding(4);
            this.btnNhanVien.Name = "btnNhanVien";
            this.btnNhanVien.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.btnNhanVien.Size = new System.Drawing.Size(284, 60);
            this.btnNhanVien.TabIndex = 2;
            this.btnNhanVien.Text = "Quản lý nhân viên";
            this.btnNhanVien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNhanVien.UseVisualStyleBackColor = false;
            this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.Controls.Add(this.pictureBox1);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Margin = new System.Windows.Forms.Padding(4);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(284, 113);
            this.panelLogo.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(284, 113);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.button2.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.button2.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.button2.Dock = System.Windows.Forms.DockStyle.Top;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(0, 843);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(284, 10);
            this.button2.TabIndex = 20;
            this.button2.Text = "Nhà cung cấp";
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = global::DoAnCShap.Properties.Settings.Default.BackGroundColoPanelTop;
            this.button3.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", global::DoAnCShap.Properties.Settings.Default, "BackGroundColoPanelTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.button3.DataBindings.Add(new System.Windows.Forms.Binding("Font", global::DoAnCShap.Properties.Settings.Default, "ChangeFont", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.button3.Dock = System.Windows.Forms.DockStyle.Top;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = global::DoAnCShap.Properties.Settings.Default.ChangeFont;
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(0, 910);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.button3.Size = new System.Drawing.Size(284, 62);
            this.button3.TabIndex = 22;
            this.button3.Text = "Nhà cung cấp";
            this.button3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // Frm_Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1404, 772);
            this.ControlBox = false;
            this.Controls.Add(this.panelChildForm);
            this.Controls.Add(this.panelBot);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelSideMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1261, 733);
            this.Name = "Frm_Home";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelChildForm.ResumeLayout(false);
            this.groupGioiThieu.ResumeLayout(false);
            this.groupGioiThieu.PerformLayout();
            this.panelBot.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelSideMenu.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnLogout;
        public System.Windows.Forms.Panel panelTop;
        public System.Windows.Forms.Label labelHienThiTenDangNhap;
        public System.Windows.Forms.Button btnNhanVien;
        public System.Windows.Forms.Button btnLinhKien;
        public System.Windows.Forms.Button btnHoaDon;
        public System.Windows.Forms.Button btnKhachHang;
        public System.Windows.Forms.Button btnLoaiLK;
        public System.Windows.Forms.Button btnPhieuNhap;
        public System.Windows.Forms.Button btnNhaCungCap;
        public System.Windows.Forms.Button btnBanHang;
        public System.Windows.Forms.Button btnProfile;
        public System.Windows.Forms.Button btnPhanQuyen;
        public System.Windows.Forms.Button btnThongKe;
        public System.Windows.Forms.Button btnBaohanh;
        public System.Windows.Forms.Panel panelChildForm;
        private System.Windows.Forms.Timer timer1;
        public System.Windows.Forms.Panel panelBot;
        public System.Windows.Forms.Panel panelSideMenu;
        public System.Windows.Forms.Label labeldateTime;
        public System.Windows.Forms.Label lbl_HienThiForm;
        private System.Windows.Forms.Button btnSetting;
        private System.Windows.Forms.Button btnThuNho;
        private System.Windows.Forms.GroupBox groupGioiThieu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblName;
        public System.Windows.Forms.Button button2;
        public System.Windows.Forms.Button btnNhaSanXuat;
        public System.Windows.Forms.Button button3;
    }
}

