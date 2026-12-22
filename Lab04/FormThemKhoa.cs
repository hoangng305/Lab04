namespace Lab04;

public partial class FormThemKhoa : Form
{
    // Form cha đọc property này SAU KHI ShowDialog() trả về DialogResult.OK
    public string? TenKhoaMoi { get; private set; }

    public FormThemKhoa()
    {
        InitializeComponent();
    }

    private void btnLuu_Click(object sender, EventArgs e)
    {
        TenKhoaMoi = txtTenKhoa.Text.Trim();
        if (string.IsNullOrWhiteSpace(TenKhoaMoi))
        {
            MessageBox.Show(
                "Vui lòng nhập tên Khoa!",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtTenKhoa.Focus();
            return;
        }

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void btnHuy_Click(object sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }
}
