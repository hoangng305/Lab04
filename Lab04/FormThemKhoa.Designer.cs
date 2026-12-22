namespace Lab04;

partial class FormThemKhoa
{
    private System.ComponentModel.IContainer components = null!;

    private Label lblTenKhoa = null!;
    private TextBox txtTenKhoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;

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
        this.lblTenKhoa = new Label();
        this.txtTenKhoa = new TextBox();
        this.btnLuu = new Button();
        this.btnHuy = new Button();
        this.SuspendLayout();

        // lblTenKhoa
        this.lblTenKhoa.AutoSize = true;
        this.lblTenKhoa.Font = new Font("Segoe UI", 9.5F);
        this.lblTenKhoa.Location = new Point(24, 26);
        this.lblTenKhoa.Name = "lblTenKhoa";
        this.lblTenKhoa.Size = new Size(69, 17);
        this.lblTenKhoa.TabIndex = 0;
        this.lblTenKhoa.Text = "Tên Khoa:";

        // txtTenKhoa
        this.txtTenKhoa.Font = new Font("Segoe UI", 10F);
        this.txtTenKhoa.Location = new Point(24, 52);
        this.txtTenKhoa.Name = "txtTenKhoa";
        this.txtTenKhoa.Size = new Size(340, 25);
        this.txtTenKhoa.TabIndex = 1;

        // btnLuu
        this.btnLuu.BackColor = Color.FromArgb(40, 167, 69);
        this.btnLuu.FlatAppearance.BorderSize = 0;
        this.btnLuu.FlatStyle = FlatStyle.Flat;
        this.btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnLuu.ForeColor = Color.White;
        this.btnLuu.Location = new Point(144, 98);
        this.btnLuu.Name = "btnLuu";
        this.btnLuu.Size = new Size(105, 36);
        this.btnLuu.TabIndex = 2;
        this.btnLuu.Text = "Lưu";
        this.btnLuu.UseVisualStyleBackColor = false;
        this.btnLuu.Click += this.btnLuu_Click;

        // btnHuy
        this.btnHuy.BackColor = Color.FromArgb(108, 117, 125);
        this.btnHuy.FlatAppearance.BorderSize = 0;
        this.btnHuy.FlatStyle = FlatStyle.Flat;
        this.btnHuy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnHuy.ForeColor = Color.White;
        this.btnHuy.Location = new Point(259, 98);
        this.btnHuy.Name = "btnHuy";
        this.btnHuy.Size = new Size(105, 36);
        this.btnHuy.TabIndex = 3;
        this.btnHuy.Text = "Hủy";
        this.btnHuy.UseVisualStyleBackColor = false;
        this.btnHuy.Click += this.btnHuy_Click;

        // FormThemKhoa
        this.AcceptButton = this.btnLuu;
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.White;
        this.CancelButton = this.btnHuy;
        this.ClientSize = new Size(388, 156);
        this.Controls.Add(this.btnHuy);
        this.Controls.Add(this.btnLuu);
        this.Controls.Add(this.txtTenKhoa);
        this.Controls.Add(this.lblTenKhoa);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormThemKhoa";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Thêm Khoa Mới";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
