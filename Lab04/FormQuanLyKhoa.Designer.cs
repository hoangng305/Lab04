namespace Lab04;

partial class FormQuanLyKhoa
{
    private System.ComponentModel.IContainer components = null!;

    private Panel pnlHeader = null!;
    private Label lblTieuDe = null!;

    private Panel pnlMain = null!;
    private GroupBox grpThongTin = null!;
    private Label lblTenKhoa = null!;
    private TextBox txtTenKhoa = null!;
    private Label lblNamThanhLap = null!;
    private NumericUpDown numNamThanhLap = null!;
    private CheckBox chkChuaRoNam = null!;
    private Label lblTongSoGV = null!;
    private NumericUpDown numTongSoGV = null!;
    private CheckBox chkChuaRoGV = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLamMoi = null!;

    private DataGridView dgvKhoa = null!;
    private DataGridViewTextBoxColumn colTenKhoa = null!;
    private DataGridViewTextBoxColumn colNamThanhLap = null!;
    private DataGridViewTextBoxColumn colTongSoGV = null!;

    private StatusStrip statusStripKhoa = null!;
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
        this.pnlHeader = new Panel();
        this.lblTieuDe = new Label();

        this.pnlMain = new Panel();
        this.grpThongTin = new GroupBox();
        this.lblTenKhoa = new Label();
        this.txtTenKhoa = new TextBox();
        this.lblNamThanhLap = new Label();
        this.numNamThanhLap = new NumericUpDown();
        this.chkChuaRoNam = new CheckBox();
        this.lblTongSoGV = new Label();
        this.numTongSoGV = new NumericUpDown();
        this.chkChuaRoGV = new CheckBox();
        this.btnThem = new Button();
        this.btnSua = new Button();
        this.btnXoa = new Button();
        this.btnLamMoi = new Button();

        this.dgvKhoa = new DataGridView();
        this.colTenKhoa = new DataGridViewTextBoxColumn();
        this.colNamThanhLap = new DataGridViewTextBoxColumn();
        this.colTongSoGV = new DataGridViewTextBoxColumn();

        this.statusStripKhoa = new StatusStrip();
        this.lblTrangThai = new ToolStripStatusLabel();
        this.lblTongSo = new ToolStripStatusLabel();

        this.pnlHeader.SuspendLayout();
        this.pnlMain.SuspendLayout();
        this.grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numNamThanhLap)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTongSoGV)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).BeginInit();
        this.statusStripKhoa.SuspendLayout();
        this.SuspendLayout();

        // pnlHeader
        this.pnlHeader.BackColor = Color.FromArgb(232, 240, 254);
        this.pnlHeader.Controls.Add(this.lblTieuDe);
        this.pnlHeader.Dock = DockStyle.Top;
        this.pnlHeader.Location = new Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new Size(920, 56);
        this.pnlHeader.TabIndex = 0;

        // lblTieuDe
        this.lblTieuDe.Dock = DockStyle.Fill;
        this.lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        this.lblTieuDe.ForeColor = Color.FromArgb(13, 71, 161);
        this.lblTieuDe.Location = new Point(0, 0);
        this.lblTieuDe.Name = "lblTieuDe";
        this.lblTieuDe.Size = new Size(920, 56);
        this.lblTieuDe.TabIndex = 0;
        this.lblTieuDe.Text = "QUẢN LÝ KHOA";
        this.lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

        // pnlMain
        this.pnlMain.Controls.Add(this.dgvKhoa);
        this.pnlMain.Controls.Add(this.grpThongTin);
        this.pnlMain.Dock = DockStyle.Fill;
        this.pnlMain.Location = new Point(0, 56);
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new Padding(12);
        this.pnlMain.Size = new Size(920, 448);
        this.pnlMain.TabIndex = 1;

        // grpThongTin
        this.grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        this.grpThongTin.BackColor = Color.White;
        this.grpThongTin.Controls.Add(this.btnLamMoi);
        this.grpThongTin.Controls.Add(this.btnXoa);
        this.grpThongTin.Controls.Add(this.btnSua);
        this.grpThongTin.Controls.Add(this.btnThem);
        this.grpThongTin.Controls.Add(this.chkChuaRoGV);
        this.grpThongTin.Controls.Add(this.numTongSoGV);
        this.grpThongTin.Controls.Add(this.lblTongSoGV);
        this.grpThongTin.Controls.Add(this.chkChuaRoNam);
        this.grpThongTin.Controls.Add(this.numNamThanhLap);
        this.grpThongTin.Controls.Add(this.lblNamThanhLap);
        this.grpThongTin.Controls.Add(this.txtTenKhoa);
        this.grpThongTin.Controls.Add(this.lblTenKhoa);
        this.grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.grpThongTin.ForeColor = Color.FromArgb(33, 37, 41);
        this.grpThongTin.Location = new Point(12, 12);
        this.grpThongTin.Name = "grpThongTin";
        this.grpThongTin.Size = new Size(300, 424);
        this.grpThongTin.TabIndex = 0;
        this.grpThongTin.TabStop = false;
        this.grpThongTin.Text = "Thông Tin Khoa";

        // lblTenKhoa
        this.lblTenKhoa.AutoSize = true;
        this.lblTenKhoa.Font = new Font("Segoe UI", 9.5F);
        this.lblTenKhoa.Location = new Point(18, 36);
        this.lblTenKhoa.Name = "lblTenKhoa";
        this.lblTenKhoa.Text = "Tên Khoa:";

        // txtTenKhoa
        this.txtTenKhoa.Font = new Font("Segoe UI", 9.5F);
        this.txtTenKhoa.Location = new Point(18, 60);
        this.txtTenKhoa.Name = "txtTenKhoa";
        this.txtTenKhoa.Size = new Size(262, 24);
        this.txtTenKhoa.TabIndex = 0;

        // lblNamThanhLap
        this.lblNamThanhLap.AutoSize = true;
        this.lblNamThanhLap.Font = new Font("Segoe UI", 9.5F);
        this.lblNamThanhLap.Location = new Point(18, 102);
        this.lblNamThanhLap.Name = "lblNamThanhLap";
        this.lblNamThanhLap.Text = "Năm thành lập:";

        // numNamThanhLap
        this.numNamThanhLap.Enabled = false;
        this.numNamThanhLap.Font = new Font("Segoe UI", 9.5F);
        this.numNamThanhLap.Location = new Point(18, 126);
        this.numNamThanhLap.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        this.numNamThanhLap.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
        this.numNamThanhLap.Name = "numNamThanhLap";
        this.numNamThanhLap.Size = new Size(150, 24);
        this.numNamThanhLap.TabIndex = 1;
        this.numNamThanhLap.Value = new decimal(new int[] { 1900, 0, 0, 0 });

        // chkChuaRoNam
        this.chkChuaRoNam.AutoSize = true;
        this.chkChuaRoNam.Checked = true;
        this.chkChuaRoNam.CheckState = CheckState.Checked;
        this.chkChuaRoNam.Font = new Font("Segoe UI", 9.5F);
        this.chkChuaRoNam.Location = new Point(180, 128);
        this.chkChuaRoNam.Name = "chkChuaRoNam";
        this.chkChuaRoNam.TabIndex = 2;
        this.chkChuaRoNam.Text = "Chưa rõ";
        this.chkChuaRoNam.CheckedChanged += this.chkChuaRoNam_CheckedChanged;

        // lblTongSoGV
        this.lblTongSoGV.AutoSize = true;
        this.lblTongSoGV.Font = new Font("Segoe UI", 9.5F);
        this.lblTongSoGV.Location = new Point(18, 168);
        this.lblTongSoGV.Name = "lblTongSoGV";
        this.lblTongSoGV.Text = "Tổng số Giảng viên:";

        // numTongSoGV
        this.numTongSoGV.Enabled = false;
        this.numTongSoGV.Font = new Font("Segoe UI", 9.5F);
        this.numTongSoGV.Location = new Point(18, 192);
        this.numTongSoGV.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        this.numTongSoGV.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        this.numTongSoGV.Name = "numTongSoGV";
        this.numTongSoGV.Size = new Size(150, 24);
        this.numTongSoGV.TabIndex = 3;

        // chkChuaRoGV
        this.chkChuaRoGV.AutoSize = true;
        this.chkChuaRoGV.Checked = true;
        this.chkChuaRoGV.CheckState = CheckState.Checked;
        this.chkChuaRoGV.Font = new Font("Segoe UI", 9.5F);
        this.chkChuaRoGV.Location = new Point(180, 194);
        this.chkChuaRoGV.Name = "chkChuaRoGV";
        this.chkChuaRoGV.TabIndex = 4;
        this.chkChuaRoGV.Text = "Chưa rõ";
        this.chkChuaRoGV.CheckedChanged += this.chkChuaRoGV_CheckedChanged;

        // btnThem
        this.btnThem.BackColor = Color.FromArgb(40, 167, 69);
        this.btnThem.FlatAppearance.BorderSize = 0;
        this.btnThem.FlatStyle = FlatStyle.Flat;
        this.btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnThem.ForeColor = Color.White;
        this.btnThem.Location = new Point(18, 250);
        this.btnThem.Name = "btnThem";
        this.btnThem.Size = new Size(125, 38);
        this.btnThem.TabIndex = 5;
        this.btnThem.Text = "+ Thêm";
        this.btnThem.UseVisualStyleBackColor = false;
        this.btnThem.Click += this.btnThem_Click;

        // btnSua
        this.btnSua.BackColor = Color.FromArgb(13, 110, 253);
        this.btnSua.FlatAppearance.BorderSize = 0;
        this.btnSua.FlatStyle = FlatStyle.Flat;
        this.btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnSua.ForeColor = Color.White;
        this.btnSua.Location = new Point(155, 250);
        this.btnSua.Name = "btnSua";
        this.btnSua.Size = new Size(125, 38);
        this.btnSua.TabIndex = 6;
        this.btnSua.Text = "Sửa";
        this.btnSua.UseVisualStyleBackColor = false;
        this.btnSua.Click += this.btnSua_Click;

        // btnXoa
        this.btnXoa.BackColor = Color.FromArgb(220, 53, 69);
        this.btnXoa.FlatAppearance.BorderSize = 0;
        this.btnXoa.FlatStyle = FlatStyle.Flat;
        this.btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnXoa.ForeColor = Color.White;
        this.btnXoa.Location = new Point(18, 300);
        this.btnXoa.Name = "btnXoa";
        this.btnXoa.Size = new Size(125, 38);
        this.btnXoa.TabIndex = 7;
        this.btnXoa.Text = "× Xóa";
        this.btnXoa.UseVisualStyleBackColor = false;
        this.btnXoa.Click += this.btnXoa_Click;

        // btnLamMoi
        this.btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
        this.btnLamMoi.FlatAppearance.BorderSize = 0;
        this.btnLamMoi.FlatStyle = FlatStyle.Flat;
        this.btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnLamMoi.ForeColor = Color.White;
        this.btnLamMoi.Location = new Point(155, 300);
        this.btnLamMoi.Name = "btnLamMoi";
        this.btnLamMoi.Size = new Size(125, 38);
        this.btnLamMoi.TabIndex = 8;
        this.btnLamMoi.Text = "↻ Làm mới";
        this.btnLamMoi.UseVisualStyleBackColor = false;
        this.btnLamMoi.Click += this.btnLamMoi_Click;

        // dgvKhoa
        this.dgvKhoa.AllowUserToAddRows = false;
        this.dgvKhoa.AllowUserToDeleteRows = false;
        this.dgvKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvKhoa.AutoGenerateColumns = false;
        this.dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvKhoa.BackgroundColor = Color.White;
        this.dgvKhoa.BorderStyle = BorderStyle.FixedSingle;
        this.dgvKhoa.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 253);
        this.dgvKhoa.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.dgvKhoa.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        this.dgvKhoa.ColumnHeadersHeight = 36;
        this.dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvKhoa.Columns.AddRange(new DataGridViewColumn[] {
            this.colTenKhoa,
            this.colNamThanhLap,
            this.colTongSoGV
        });
        this.dgvKhoa.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 226, 255);
        this.dgvKhoa.DefaultCellStyle.SelectionForeColor = Color.Black;
        this.dgvKhoa.EnableHeadersVisualStyles = false;
        this.dgvKhoa.Location = new Point(324, 18);
        this.dgvKhoa.MultiSelect = false;
        this.dgvKhoa.Name = "dgvKhoa";
        this.dgvKhoa.ReadOnly = true;
        this.dgvKhoa.RowHeadersVisible = false;
        this.dgvKhoa.RowTemplate.Height = 30;
        this.dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvKhoa.Size = new Size(584, 418);
        this.dgvKhoa.TabIndex = 1;
        this.dgvKhoa.CellClick += this.dgvKhoa_CellClick;
        this.dgvKhoa.CellFormatting += this.dgvKhoa_CellFormatting;

        // colTenKhoa
        this.colTenKhoa.DataPropertyName = "TenKhoa";
        this.colTenKhoa.FillWeight = 160F;
        this.colTenKhoa.HeaderText = "Tên Khoa";
        this.colTenKhoa.Name = "colTenKhoa";

        // colNamThanhLap
        this.colNamThanhLap.DataPropertyName = "NamThanhLap";
        this.colNamThanhLap.FillWeight = 100F;
        this.colNamThanhLap.HeaderText = "Năm thành lập";
        this.colNamThanhLap.Name = "colNamThanhLap";

        // colTongSoGV
        this.colTongSoGV.DataPropertyName = "TongSoGiangVien";
        this.colTongSoGV.FillWeight = 110F;
        this.colTongSoGV.HeaderText = "Tổng số Giảng viên";
        this.colTongSoGV.Name = "colTongSoGV";

        // statusStripKhoa
        this.statusStripKhoa.Items.AddRange(new ToolStripItem[] {
            this.lblTrangThai,
            this.lblTongSo
        });
        this.statusStripKhoa.Location = new Point(0, 504);
        this.statusStripKhoa.Name = "statusStripKhoa";
        this.statusStripKhoa.Size = new Size(920, 26);
        this.statusStripKhoa.TabIndex = 2;

        // lblTrangThai
        this.lblTrangThai.Name = "lblTrangThai";
        this.lblTrangThai.Size = new Size(57, 21);
        this.lblTrangThai.Text = "Sẵn sàng";

        // lblTongSo
        this.lblTongSo.Name = "lblTongSo";
        this.lblTongSo.Size = new Size(848, 21);
        this.lblTongSo.Spring = true;
        this.lblTongSo.Text = "Tổng số Khoa: 0";
        this.lblTongSo.TextAlign = ContentAlignment.MiddleRight;

        // FormQuanLyKhoa
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(245, 247, 250);
        this.ClientSize = new Size(920, 530);
        this.Controls.Add(this.pnlMain);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.statusStripKhoa);
        this.Font = new Font("Segoe UI", 9.5F);
        this.MinimumSize = new Size(760, 460);
        this.Name = "FormQuanLyKhoa";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Quản lý Khoa";
        this.Load += this.FormQuanLyKhoa_Load;

        this.pnlHeader.ResumeLayout(false);
        this.pnlMain.ResumeLayout(false);
        this.grpThongTin.ResumeLayout(false);
        this.grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numNamThanhLap)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTongSoGV)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).EndInit();
        this.statusStripKhoa.ResumeLayout(false);
        this.statusStripKhoa.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
