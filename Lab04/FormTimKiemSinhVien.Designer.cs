namespace Lab04;

partial class FormTimKiemSinhVien
{
    private System.ComponentModel.IContainer components = null!;

    private Panel pnlHeader = null!;
    private Label lblTieuDe = null!;
    private Panel pnlFilter = null!;
    private Label lblTuKhoa = null!;
    private TextBox txtTuKhoa = null!;
    private Label lblKhoa = null!;
    private ComboBox cboKhoa = null!;
    private Label lblDiemTu = null!;
    private NumericUpDown numDiemTu = null!;
    private Label lblDiemDen = null!;
    private NumericUpDown numDiemDen = null!;
    private CheckBox chkBaoGomChuaCoDiem = null!;
    private Button btnXoaBoLoc = null!;
    private Panel pnlMain = null!;
    private Label lblKetQua = null!;
    private DataGridView dgvKetQua = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colMaSV = null!;
    private DataGridViewTextBoxColumn colHoTen = null!;
    private DataGridViewTextBoxColumn colNgaySinh = null!;
    private DataGridViewTextBoxColumn colGioiTinh = null!;
    private DataGridViewTextBoxColumn colDiemTB = null!;
    private DataGridViewTextBoxColumn colKhoa = null!;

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
        this.pnlFilter = new Panel();
        this.lblTuKhoa = new Label();
        this.txtTuKhoa = new TextBox();
        this.lblKhoa = new Label();
        this.cboKhoa = new ComboBox();
        this.lblDiemTu = new Label();
        this.numDiemTu = new NumericUpDown();
        this.lblDiemDen = new Label();
        this.numDiemDen = new NumericUpDown();
        this.chkBaoGomChuaCoDiem = new CheckBox();
        this.btnXoaBoLoc = new Button();
        this.pnlMain = new Panel();
        this.lblKetQua = new Label();
        this.dgvKetQua = new DataGridView();
        this.colId = new DataGridViewTextBoxColumn();
        this.colMaSV = new DataGridViewTextBoxColumn();
        this.colHoTen = new DataGridViewTextBoxColumn();
        this.colNgaySinh = new DataGridViewTextBoxColumn();
        this.colGioiTinh = new DataGridViewTextBoxColumn();
        this.colDiemTB = new DataGridViewTextBoxColumn();
        this.colKhoa = new DataGridViewTextBoxColumn();

        this.pnlHeader.SuspendLayout();
        this.pnlFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDiemTu)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numDiemDen)).BeginInit();
        this.pnlMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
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
        this.lblTieuDe.Text = "TRA CỨU SINH VIÊN";
        this.lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

        // pnlFilter
        this.pnlFilter.BackColor = Color.FromArgb(248, 249, 250);
        this.pnlFilter.Controls.Add(this.btnXoaBoLoc);
        this.pnlFilter.Controls.Add(this.chkBaoGomChuaCoDiem);
        this.pnlFilter.Controls.Add(this.numDiemDen);
        this.pnlFilter.Controls.Add(this.lblDiemDen);
        this.pnlFilter.Controls.Add(this.numDiemTu);
        this.pnlFilter.Controls.Add(this.lblDiemTu);
        this.pnlFilter.Controls.Add(this.cboKhoa);
        this.pnlFilter.Controls.Add(this.lblKhoa);
        this.pnlFilter.Controls.Add(this.txtTuKhoa);
        this.pnlFilter.Controls.Add(this.lblTuKhoa);
        this.pnlFilter.Dock = DockStyle.Top;
        this.pnlFilter.Location = new Point(0, 56);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Size = new Size(920, 152);
        this.pnlFilter.TabIndex = 1;

        // lblTuKhoa
        this.lblTuKhoa.AutoSize = true;
        this.lblTuKhoa.Location = new Point(22, 20);
        this.lblTuKhoa.Name = "lblTuKhoa";
        this.lblTuKhoa.Text = "Mã SV / Họ tên:";

        // txtTuKhoa
        this.txtTuKhoa.Location = new Point(150, 17);
        this.txtTuKhoa.Name = "txtTuKhoa";
        this.txtTuKhoa.PlaceholderText = "Nhập Mã SV hoặc Họ tên...";
        this.txtTuKhoa.Size = new Size(340, 24);
        this.txtTuKhoa.TabIndex = 0;
        this.txtTuKhoa.TextChanged += this.BoLoc_Changed;

        // lblKhoa
        this.lblKhoa.AutoSize = true;
        this.lblKhoa.Location = new Point(22, 56);
        this.lblKhoa.Name = "lblKhoa";
        this.lblKhoa.Text = "Khoa:";

        // cboKhoa
        this.cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboKhoa.Location = new Point(150, 53);
        this.cboKhoa.Name = "cboKhoa";
        this.cboKhoa.Size = new Size(340, 24);
        this.cboKhoa.TabIndex = 1;
        this.cboKhoa.SelectedIndexChanged += this.BoLoc_Changed;

        // lblDiemTu
        this.lblDiemTu.AutoSize = true;
        this.lblDiemTu.Location = new Point(22, 92);
        this.lblDiemTu.Name = "lblDiemTu";
        this.lblDiemTu.Text = "Điểm TB từ:";

        // numDiemTu
        this.numDiemTu.DecimalPlaces = 1;
        this.numDiemTu.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        this.numDiemTu.Location = new Point(150, 89);
        this.numDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        this.numDiemTu.Name = "numDiemTu";
        this.numDiemTu.Size = new Size(92, 24);
        this.numDiemTu.TabIndex = 2;
        this.numDiemTu.ValueChanged += this.BoLoc_Changed;

        // lblDiemDen
        this.lblDiemDen.AutoSize = true;
        this.lblDiemDen.Location = new Point(260, 92);
        this.lblDiemDen.Name = "lblDiemDen";
        this.lblDiemDen.Text = "đến:";

        // numDiemDen
        this.numDiemDen.DecimalPlaces = 1;
        this.numDiemDen.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        this.numDiemDen.Location = new Point(304, 89);
        this.numDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        this.numDiemDen.Name = "numDiemDen";
        this.numDiemDen.Size = new Size(92, 24);
        this.numDiemDen.TabIndex = 3;
        this.numDiemDen.Value = new decimal(new int[] { 10, 0, 0, 0 });
        this.numDiemDen.ValueChanged += this.BoLoc_Changed;

        // chkBaoGomChuaCoDiem
        this.chkBaoGomChuaCoDiem.AutoSize = true;
        this.chkBaoGomChuaCoDiem.Checked = true;
        this.chkBaoGomChuaCoDiem.CheckState = CheckState.Checked;
        this.chkBaoGomChuaCoDiem.Location = new Point(22, 122);
        this.chkBaoGomChuaCoDiem.Name = "chkBaoGomChuaCoDiem";
        this.chkBaoGomChuaCoDiem.Size = new Size(192, 21);
        this.chkBaoGomChuaCoDiem.TabIndex = 4;
        this.chkBaoGomChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
        this.chkBaoGomChuaCoDiem.CheckedChanged += this.BoLoc_Changed;

        // btnXoaBoLoc
        this.btnXoaBoLoc.BackColor = Color.FromArgb(108, 117, 125);
        this.btnXoaBoLoc.FlatAppearance.BorderSize = 0;
        this.btnXoaBoLoc.FlatStyle = FlatStyle.Flat;
        this.btnXoaBoLoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnXoaBoLoc.ForeColor = Color.White;
        this.btnXoaBoLoc.Location = new Point(256, 116);
        this.btnXoaBoLoc.Name = "btnXoaBoLoc";
        this.btnXoaBoLoc.Size = new Size(140, 30);
        this.btnXoaBoLoc.TabIndex = 5;
        this.btnXoaBoLoc.Text = "↻ Xóa bộ lọc";
        this.btnXoaBoLoc.UseVisualStyleBackColor = false;
        this.btnXoaBoLoc.Click += this.btnXoaBoLoc_Click;

        // pnlMain
        this.pnlMain.Controls.Add(this.dgvKetQua);
        this.pnlMain.Controls.Add(this.lblKetQua);
        this.pnlMain.Dock = DockStyle.Fill;
        this.pnlMain.Location = new Point(0, 208);
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new Padding(18, 10, 18, 18);
        this.pnlMain.Size = new Size(920, 352);
        this.pnlMain.TabIndex = 2;

        // lblKetQua
        this.lblKetQua.AutoSize = true;
        this.lblKetQua.Dock = DockStyle.Top;
        this.lblKetQua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.lblKetQua.ForeColor = Color.FromArgb(13, 71, 161);
        this.lblKetQua.Location = new Point(18, 10);
        this.lblKetQua.Name = "lblKetQua";
        this.lblKetQua.Padding = new Padding(0, 0, 0, 6);
        this.lblKetQua.Size = new Size(140, 23);
        this.lblKetQua.TabIndex = 0;
        this.lblKetQua.Text = "Tìm thấy: 0 sinh viên";

        // dgvKetQua
        this.dgvKetQua.AllowUserToAddRows = false;
        this.dgvKetQua.AllowUserToDeleteRows = false;
        this.dgvKetQua.AutoGenerateColumns = false;
        this.dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvKetQua.BackgroundColor = Color.White;
        this.dgvKetQua.BorderStyle = BorderStyle.FixedSingle;
        this.dgvKetQua.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 253);
        this.dgvKetQua.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.dgvKetQua.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        this.dgvKetQua.ColumnHeadersHeight = 36;
        this.dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvKetQua.Columns.AddRange(new DataGridViewColumn[] {
            this.colId,
            this.colMaSV,
            this.colHoTen,
            this.colNgaySinh,
            this.colGioiTinh,
            this.colDiemTB,
            this.colKhoa
        });
        this.dgvKetQua.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 226, 255);
        this.dgvKetQua.DefaultCellStyle.SelectionForeColor = Color.Black;
        this.dgvKetQua.Dock = DockStyle.Fill;
        this.dgvKetQua.EnableHeadersVisualStyles = false;
        this.dgvKetQua.Location = new Point(18, 33);
        this.dgvKetQua.MultiSelect = false;
        this.dgvKetQua.Name = "dgvKetQua";
        this.dgvKetQua.ReadOnly = true;
        this.dgvKetQua.RowHeadersVisible = false;
        this.dgvKetQua.RowTemplate.Height = 30;
        this.dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvKetQua.Size = new Size(884, 301);
        this.dgvKetQua.TabIndex = 1;
        this.dgvKetQua.CellFormatting += this.dgvKetQua_CellFormatting;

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
        this.colHoTen.HeaderText = "Họ tên";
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

        // colDiemTB
        this.colDiemTB.DataPropertyName = "DiemTB";
        this.colDiemTB.FillWeight = 75F;
        this.colDiemTB.HeaderText = "Điểm TB";
        this.colDiemTB.Name = "colDiemTB";

        // colKhoa
        this.colKhoa.DataPropertyName = "Khoa";
        this.colKhoa.FillWeight = 135F;
        this.colKhoa.HeaderText = "Khoa";
        this.colKhoa.Name = "colKhoa";

        // FormTimKiemSinhVien
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.White;
        this.ClientSize = new Size(920, 560);
        this.Controls.Add(this.pnlMain);
        this.Controls.Add(this.pnlFilter);
        this.Controls.Add(this.pnlHeader);
        this.Font = new Font("Segoe UI", 9.5F);
        this.MinimumSize = new Size(760, 480);
        this.Name = "FormTimKiemSinhVien";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Tra cứu Sinh viên";
        this.Load += this.FormTimKiemSinhVien_Load;

        this.pnlHeader.ResumeLayout(false);
        this.pnlFilter.ResumeLayout(false);
        this.pnlFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDiemTu)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numDiemDen)).EndInit();
        this.pnlMain.ResumeLayout(false);
        this.pnlMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
        this.ResumeLayout(false);
    }
}
