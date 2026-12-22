namespace Lab04;

partial class FormChinh
{
    private System.ComponentModel.IContainer components = null!;

    private MenuStrip menuStripChinh = null!;
    private ToolStripMenuItem mnuTep = null!;
    private ToolStripMenuItem mnuThoat = null!;
    private ToolStripMenuItem mnuDuLieu = null!;
    private ToolStripMenuItem mnuQuanLyKhoa = null!;
    private ToolStripMenuItem mnuTimKiem = null!;

    private Panel pnlHeader = null!;
    private Label lblTieuDe = null!;

    private Panel pnlMain = null!;
    private GroupBox grpThongTin = null!;
    private Label lblMaSV = null!;
    private TextBox txtMaSV = null!;
    private Label lblHoTen = null!;
    private TextBox txtHoTen = null!;
    private Label lblNgaySinh = null!;
    private DateTimePicker dtpNgaySinh = null!;
    private Label lblGioiTinh = null!;
    private RadioButton rdoNam = null!;
    private RadioButton rdoNu = null!;
    private Label lblKhoa = null!;
    private ComboBox cboKhoa = null!;
    private Button btnThemKhoa = null!;
    private Label lblDiemTB = null!;
    private TextBox txtDiemTB = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLamMoi = null!;

    private DataGridView dgvSinhVien = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colMaSV = null!;
    private DataGridViewTextBoxColumn colHoTen = null!;
    private DataGridViewTextBoxColumn colNgaySinh = null!;
    private DataGridViewTextBoxColumn colGioiTinh = null!;
    private DataGridViewTextBoxColumn colKhoa = null!;
    private DataGridViewTextBoxColumn colDiemTB = null!;

    private StatusStrip statusStripChinh = null!;
    private ToolStripStatusLabel lblTrangThai = null!;
    private ToolStripStatusLabel lblTongSo = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.menuStripChinh = new MenuStrip();
        this.mnuTep = new ToolStripMenuItem();
        this.mnuThoat = new ToolStripMenuItem();
        this.mnuDuLieu = new ToolStripMenuItem();
        this.mnuQuanLyKhoa = new ToolStripMenuItem();
        this.mnuTimKiem = new ToolStripMenuItem();

        this.pnlHeader = new Panel();
        this.lblTieuDe = new Label();

        this.pnlMain = new Panel();
        this.grpThongTin = new GroupBox();
        this.lblMaSV = new Label();
        this.txtMaSV = new TextBox();
        this.lblHoTen = new Label();
        this.txtHoTen = new TextBox();
        this.lblNgaySinh = new Label();
        this.dtpNgaySinh = new DateTimePicker();
        this.lblGioiTinh = new Label();
        this.rdoNam = new RadioButton();
        this.rdoNu = new RadioButton();
        this.lblKhoa = new Label();
        this.cboKhoa = new ComboBox();
        this.btnThemKhoa = new Button();
        this.lblDiemTB = new Label();
        this.txtDiemTB = new TextBox();
        this.btnThem = new Button();
        this.btnSua = new Button();
        this.btnXoa = new Button();
        this.btnLamMoi = new Button();

        this.dgvSinhVien = new DataGridView();
        this.colId = new DataGridViewTextBoxColumn();
        this.colMaSV = new DataGridViewTextBoxColumn();
        this.colHoTen = new DataGridViewTextBoxColumn();
        this.colNgaySinh = new DataGridViewTextBoxColumn();
        this.colGioiTinh = new DataGridViewTextBoxColumn();
        this.colKhoa = new DataGridViewTextBoxColumn();
        this.colDiemTB = new DataGridViewTextBoxColumn();

        this.statusStripChinh = new StatusStrip();
        this.lblTrangThai = new ToolStripStatusLabel();
        this.lblTongSo = new ToolStripStatusLabel();

        this.menuStripChinh.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        this.pnlMain.SuspendLayout();
        this.grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
        this.statusStripChinh.SuspendLayout();
        this.SuspendLayout();

        // menuStripChinh
        this.menuStripChinh.Items.AddRange(new ToolStripItem[] {
            this.mnuTep,
            this.mnuDuLieu
        });
        this.menuStripChinh.Location = new Point(0, 0);
        this.menuStripChinh.Name = "menuStripChinh";
        this.menuStripChinh.Size = new Size(1060, 26);
        this.menuStripChinh.TabIndex = 0;

        // mnuTep
        this.mnuTep.DropDownItems.AddRange(new ToolStripItem[] { this.mnuThoat });
        this.mnuTep.Name = "mnuTep";
        this.mnuTep.Size = new Size(42, 22);
        this.mnuTep.Text = "Tệp";

        // mnuThoat
        this.mnuThoat.Name = "mnuThoat";
        this.mnuThoat.Size = new Size(120, 22);
        this.mnuThoat.Text = "Thoát";
        this.mnuThoat.Click += this.mnuThoat_Click;

        // mnuDuLieu
        this.mnuDuLieu.DropDownItems.AddRange(new ToolStripItem[] {
            this.mnuQuanLyKhoa,
            this.mnuTimKiem
        });
        this.mnuDuLieu.Name = "mnuDuLieu";
        this.mnuDuLieu.Size = new Size(62, 22);
        this.mnuDuLieu.Text = "Dữ liệu";

        // mnuQuanLyKhoa
        this.mnuQuanLyKhoa.Name = "mnuQuanLyKhoa";
        this.mnuQuanLyKhoa.ShortcutKeys = Keys.F1;
        this.mnuQuanLyKhoa.Size = new Size(180, 22);
        this.mnuQuanLyKhoa.Text = "Quản lý khoa";
        this.mnuQuanLyKhoa.Click += this.mnuQuanLyKhoa_Click;

        // mnuTimKiem
        this.mnuTimKiem.Name = "mnuTimKiem";
        this.mnuTimKiem.ShortcutKeys = Keys.Control | Keys.F;
        this.mnuTimKiem.Size = new Size(180, 22);
        this.mnuTimKiem.Text = "Tìm kiếm";
        this.mnuTimKiem.Click += this.mnuTimKiem_Click;

        // pnlHeader
        this.pnlHeader.BackColor = Color.FromArgb(232, 240, 254);
        this.pnlHeader.Controls.Add(this.lblTieuDe);
        this.pnlHeader.Dock = DockStyle.Top;
        this.pnlHeader.Location = new Point(0, 26);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new Size(1060, 58);
        this.pnlHeader.TabIndex = 1;

        // lblTieuDe
        this.lblTieuDe.Dock = DockStyle.Fill;
        this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblTieuDe.ForeColor = Color.FromArgb(13, 71, 161);
        this.lblTieuDe.Location = new Point(0, 0);
        this.lblTieuDe.Name = "lblTieuDe";
        this.lblTieuDe.Size = new Size(1060, 58);
        this.lblTieuDe.TabIndex = 0;
        this.lblTieuDe.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
        this.lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

        // pnlMain
        this.pnlMain.Controls.Add(this.dgvSinhVien);
        this.pnlMain.Controls.Add(this.grpThongTin);
        this.pnlMain.Dock = DockStyle.Fill;
        this.pnlMain.Location = new Point(0, 84);
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new Padding(12);
        this.pnlMain.Size = new Size(1060, 540);
        this.pnlMain.TabIndex = 2;

        // grpThongTin
        this.grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        this.grpThongTin.BackColor = Color.White;
        this.grpThongTin.Controls.Add(this.btnLamMoi);
        this.grpThongTin.Controls.Add(this.btnXoa);
        this.grpThongTin.Controls.Add(this.btnSua);
        this.grpThongTin.Controls.Add(this.btnThem);
        this.grpThongTin.Controls.Add(this.txtDiemTB);
        this.grpThongTin.Controls.Add(this.lblDiemTB);
        this.grpThongTin.Controls.Add(this.btnThemKhoa);
        this.grpThongTin.Controls.Add(this.cboKhoa);
        this.grpThongTin.Controls.Add(this.lblKhoa);
        this.grpThongTin.Controls.Add(this.rdoNu);
        this.grpThongTin.Controls.Add(this.rdoNam);
        this.grpThongTin.Controls.Add(this.lblGioiTinh);
        this.grpThongTin.Controls.Add(this.dtpNgaySinh);
        this.grpThongTin.Controls.Add(this.lblNgaySinh);
        this.grpThongTin.Controls.Add(this.txtHoTen);
        this.grpThongTin.Controls.Add(this.lblHoTen);
        this.grpThongTin.Controls.Add(this.txtMaSV);
        this.grpThongTin.Controls.Add(this.lblMaSV);
        this.grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.grpThongTin.ForeColor = Color.FromArgb(33, 37, 41);
        this.grpThongTin.Location = new Point(12, 12);
        this.grpThongTin.Name = "grpThongTin";
        this.grpThongTin.Size = new Size(300, 514);
        this.grpThongTin.TabIndex = 0;
        this.grpThongTin.TabStop = false;
        this.grpThongTin.Text = "Thông Tin Sinh Viên";

        // lblMaSV
        this.lblMaSV.AutoSize = true;
        this.lblMaSV.Font = new Font("Segoe UI", 9.5F);
        this.lblMaSV.Location = new Point(18, 34);
        this.lblMaSV.Name = "lblMaSV";
        this.lblMaSV.Text = "Mã Số SV:";

        // txtMaSV
        this.txtMaSV.Font = new Font("Segoe UI", 9.5F);
        this.txtMaSV.Location = new Point(18, 58);
        this.txtMaSV.Name = "txtMaSV";
        this.txtMaSV.Size = new Size(262, 24);
        this.txtMaSV.TabIndex = 0;

        // lblHoTen
        this.lblHoTen.AutoSize = true;
        this.lblHoTen.Font = new Font("Segoe UI", 9.5F);
        this.lblHoTen.Location = new Point(18, 94);
        this.lblHoTen.Name = "lblHoTen";
        this.lblHoTen.Text = "Họ Tên:";

        // txtHoTen
        this.txtHoTen.Font = new Font("Segoe UI", 9.5F);
        this.txtHoTen.Location = new Point(18, 118);
        this.txtHoTen.Name = "txtHoTen";
        this.txtHoTen.Size = new Size(262, 24);
        this.txtHoTen.TabIndex = 1;

        // lblNgaySinh
        this.lblNgaySinh.AutoSize = true;
        this.lblNgaySinh.Font = new Font("Segoe UI", 9.5F);
        this.lblNgaySinh.Location = new Point(18, 154);
        this.lblNgaySinh.Name = "lblNgaySinh";
        this.lblNgaySinh.Text = "Ngày sinh:";

        // dtpNgaySinh
        this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
        this.dtpNgaySinh.Font = new Font("Segoe UI", 9.5F);
        this.dtpNgaySinh.Format = DateTimePickerFormat.Custom;
        this.dtpNgaySinh.Location = new Point(18, 178);
        this.dtpNgaySinh.Name = "dtpNgaySinh";
        this.dtpNgaySinh.Size = new Size(262, 24);
        this.dtpNgaySinh.TabIndex = 2;

        // lblGioiTinh
        this.lblGioiTinh.AutoSize = true;
        this.lblGioiTinh.Font = new Font("Segoe UI", 9.5F);
        this.lblGioiTinh.Location = new Point(18, 214);
        this.lblGioiTinh.Name = "lblGioiTinh";
        this.lblGioiTinh.Text = "Giới tính:";

        // rdoNam
        this.rdoNam.AutoSize = true;
        this.rdoNam.Checked = true;
        this.rdoNam.Font = new Font("Segoe UI", 9.5F);
        this.rdoNam.Location = new Point(18, 238);
        this.rdoNam.Name = "rdoNam";
        this.rdoNam.TabIndex = 3;
        this.rdoNam.TabStop = true;
        this.rdoNam.Text = "Nam";

        // rdoNu
        this.rdoNu.AutoSize = true;
        this.rdoNu.Font = new Font("Segoe UI", 9.5F);
        this.rdoNu.Location = new Point(100, 238);
        this.rdoNu.Name = "rdoNu";
        this.rdoNu.TabIndex = 4;
        this.rdoNu.Text = "Nữ";

        // lblKhoa
        this.lblKhoa.AutoSize = true;
        this.lblKhoa.Font = new Font("Segoe UI", 9.5F);
        this.lblKhoa.Location = new Point(18, 272);
        this.lblKhoa.Name = "lblKhoa";
        this.lblKhoa.Text = "Khoa:";

        // cboKhoa
        this.cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboKhoa.Font = new Font("Segoe UI", 9.5F);
        this.cboKhoa.Location = new Point(18, 296);
        this.cboKhoa.Name = "cboKhoa";
        this.cboKhoa.Size = new Size(220, 24);
        this.cboKhoa.TabIndex = 5;

        // btnThemKhoa
        this.btnThemKhoa.BackColor = Color.FromArgb(255, 193, 7);
        this.btnThemKhoa.FlatAppearance.BorderSize = 0;
        this.btnThemKhoa.FlatStyle = FlatStyle.Flat;
        this.btnThemKhoa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnThemKhoa.ForeColor = Color.FromArgb(33, 37, 41);
        this.btnThemKhoa.Location = new Point(244, 294);
        this.btnThemKhoa.Name = "btnThemKhoa";
        this.btnThemKhoa.Size = new Size(36, 28);
        this.btnThemKhoa.TabIndex = 6;
        this.btnThemKhoa.Text = "+";
        this.btnThemKhoa.UseVisualStyleBackColor = false;
        this.btnThemKhoa.Click += this.btnThemKhoa_Click;

        // lblDiemTB
        this.lblDiemTB.AutoSize = true;
        this.lblDiemTB.Font = new Font("Segoe UI", 9.5F);
        this.lblDiemTB.Location = new Point(18, 334);
        this.lblDiemTB.Name = "lblDiemTB";
        this.lblDiemTB.Text = "Điểm TB (để trống nếu chưa có):";

        // txtDiemTB
        this.txtDiemTB.Font = new Font("Segoe UI", 9.5F);
        this.txtDiemTB.Location = new Point(18, 358);
        this.txtDiemTB.Name = "txtDiemTB";
        this.txtDiemTB.Size = new Size(262, 24);
        this.txtDiemTB.TabIndex = 7;

        // btnThem
        this.btnThem.BackColor = Color.FromArgb(40, 167, 69);
        this.btnThem.FlatAppearance.BorderSize = 0;
        this.btnThem.FlatStyle = FlatStyle.Flat;
        this.btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnThem.ForeColor = Color.White;
        this.btnThem.Location = new Point(18, 404);
        this.btnThem.Name = "btnThem";
        this.btnThem.Size = new Size(125, 38);
        this.btnThem.TabIndex = 8;
        this.btnThem.Text = "+ Thêm";
        this.btnThem.UseVisualStyleBackColor = false;
        this.btnThem.Click += this.btnThem_Click;

        // btnSua
        this.btnSua.BackColor = Color.FromArgb(13, 110, 253);
        this.btnSua.FlatAppearance.BorderSize = 0;
        this.btnSua.FlatStyle = FlatStyle.Flat;
        this.btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnSua.ForeColor = Color.White;
        this.btnSua.Location = new Point(155, 404);
        this.btnSua.Name = "btnSua";
        this.btnSua.Size = new Size(125, 38);
        this.btnSua.TabIndex = 9;
        this.btnSua.Text = "Sửa";
        this.btnSua.UseVisualStyleBackColor = false;
        this.btnSua.Click += this.btnSua_Click;

        // btnXoa
        this.btnXoa.BackColor = Color.FromArgb(220, 53, 69);
        this.btnXoa.FlatAppearance.BorderSize = 0;
        this.btnXoa.FlatStyle = FlatStyle.Flat;
        this.btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnXoa.ForeColor = Color.White;
        this.btnXoa.Location = new Point(18, 454);
        this.btnXoa.Name = "btnXoa";
        this.btnXoa.Size = new Size(125, 38);
        this.btnXoa.TabIndex = 10;
        this.btnXoa.Text = "× Xóa";
        this.btnXoa.UseVisualStyleBackColor = false;
        this.btnXoa.Click += this.btnXoa_Click;

        // btnLamMoi
        this.btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
        this.btnLamMoi.FlatAppearance.BorderSize = 0;
        this.btnLamMoi.FlatStyle = FlatStyle.Flat;
        this.btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnLamMoi.ForeColor = Color.White;
        this.btnLamMoi.Location = new Point(155, 454);
        this.btnLamMoi.Name = "btnLamMoi";
        this.btnLamMoi.Size = new Size(125, 38);
        this.btnLamMoi.TabIndex = 11;
        this.btnLamMoi.Text = "↻ Làm mới";
        this.btnLamMoi.UseVisualStyleBackColor = false;
        this.btnLamMoi.Click += this.btnLamMoi_Click;

        // dgvSinhVien
        this.dgvSinhVien.AllowUserToAddRows = false;
        this.dgvSinhVien.AllowUserToDeleteRows = false;
        this.dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvSinhVien.AutoGenerateColumns = false;
        this.dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvSinhVien.BackgroundColor = Color.White;
        this.dgvSinhVien.BorderStyle = BorderStyle.FixedSingle;
        this.dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 253);
        this.dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        this.dgvSinhVien.ColumnHeadersHeight = 36;
        this.dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] {
            this.colId,
            this.colMaSV,
            this.colHoTen,
            this.colNgaySinh,
            this.colGioiTinh,
            this.colKhoa,
            this.colDiemTB
        });
        this.dgvSinhVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 226, 255);
        this.dgvSinhVien.DefaultCellStyle.SelectionForeColor = Color.Black;
        this.dgvSinhVien.EnableHeadersVisualStyles = false;
        this.dgvSinhVien.Location = new Point(324, 18);
        this.dgvSinhVien.MultiSelect = false;
        this.dgvSinhVien.Name = "dgvSinhVien";
        this.dgvSinhVien.ReadOnly = true;
        this.dgvSinhVien.RowHeadersVisible = false;
        this.dgvSinhVien.RowTemplate.Height = 30;
        this.dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvSinhVien.Size = new Size(724, 508);
        this.dgvSinhVien.TabIndex = 1;
        this.dgvSinhVien.CellClick += this.dgvSinhVien_CellClick;
        this.dgvSinhVien.CellFormatting += this.dgvSinhVien_CellFormatting;

        // colId
        this.colId.DataPropertyName = "Id";
        this.colId.FillWeight = 45F;
        this.colId.HeaderText = "Id";
        this.colId.Name = "colId";

        // colMaSV
        this.colMaSV.DataPropertyName = "MaSV";
        this.colMaSV.FillWeight = 95F;
        this.colMaSV.HeaderText = "Mã SV";
        this.colMaSV.Name = "colMaSV";

        // colHoTen
        this.colHoTen.DataPropertyName = "HoTen";
        this.colHoTen.FillWeight = 140F;
        this.colHoTen.HeaderText = "Họ Tên";
        this.colHoTen.Name = "colHoTen";

        // colNgaySinh
        this.colNgaySinh.DataPropertyName = "NgaySinh";
        this.colNgaySinh.DefaultCellStyle.Format = "dd/MM/yyyy";
        this.colNgaySinh.FillWeight = 90F;
        this.colNgaySinh.HeaderText = "Ngày sinh";
        this.colNgaySinh.Name = "colNgaySinh";

        // colGioiTinh
        this.colGioiTinh.DataPropertyName = "GioiTinh";
        this.colGioiTinh.FillWeight = 70F;
        this.colGioiTinh.HeaderText = "Giới tính";
        this.colGioiTinh.Name = "colGioiTinh";

        // colKhoa
        this.colKhoa.DataPropertyName = "Khoa";
        this.colKhoa.FillWeight = 135F;
        this.colKhoa.HeaderText = "Tên Khoa";
        this.colKhoa.Name = "colKhoa";

        // colDiemTB
        this.colDiemTB.DataPropertyName = "DiemTB";
        this.colDiemTB.FillWeight = 75F;
        this.colDiemTB.HeaderText = "Điểm TB";
        this.colDiemTB.Name = "colDiemTB";

        // statusStripChinh
        this.statusStripChinh.Items.AddRange(new ToolStripItem[] {
            this.lblTrangThai,
            this.lblTongSo
        });
        this.statusStripChinh.Location = new Point(0, 624);
        this.statusStripChinh.Name = "statusStripChinh";
        this.statusStripChinh.Size = new Size(1060, 26);
        this.statusStripChinh.TabIndex = 3;

        // lblTrangThai
        this.lblTrangThai.Name = "lblTrangThai";
        this.lblTrangThai.Size = new Size(57, 21);
        this.lblTrangThai.Text = "Sẵn sàng";

        // lblTongSo
        this.lblTongSo.Name = "lblTongSo";
        this.lblTongSo.Size = new Size(988, 21);
        this.lblTongSo.Spring = true;
        this.lblTongSo.Text = "Tổng số sinh viên: 0";
        this.lblTongSo.TextAlign = ContentAlignment.MiddleRight;

        // FormChinh
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(245, 247, 250);
        this.ClientSize = new Size(1060, 650);
        this.Controls.Add(this.pnlMain);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.menuStripChinh);
        this.Controls.Add(this.statusStripChinh);
        this.Font = new Font("Segoe UI", 9.5F);
        this.MainMenuStrip = this.menuStripChinh;
        this.MinimumSize = new Size(880, 580);
        this.Name = "FormChinh";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Quản Lý Sinh Viên";
        this.Load += this.FormChinh_Load;

        this.menuStripChinh.ResumeLayout(false);
        this.menuStripChinh.PerformLayout();
        this.pnlHeader.ResumeLayout(false);
        this.pnlMain.ResumeLayout(false);
        this.grpThongTin.ResumeLayout(false);
        this.grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
        this.statusStripChinh.ResumeLayout(false);
        this.statusStripChinh.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
