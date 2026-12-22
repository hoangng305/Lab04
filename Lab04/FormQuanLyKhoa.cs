using Lab04.Models;

namespace Lab04;

public partial class FormQuanLyKhoa : Form
{
    private int? idDangSua = null;

    public FormQuanLyKhoa()
    {
        InitializeComponent();
        numNamThanhLap.Maximum = DateTime.Now.Year;
    }

    private void FormQuanLyKhoa_Load(object? sender, EventArgs e)
    {
        LayDanhSachKhoa();
        LamMoiForm();
    }

    private void LayDanhSachKhoa()
    {
        try
        {
            using var db = new QuanLySinhVienDbContext();
            var listKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();

            dgvKhoa.DataSource = null;
            dgvKhoa.DataSource = listKhoa;
            dgvKhoa.ClearSelection();

            lblTongSo.Text = $"Tổng số Khoa: {listKhoa.Count}";
            lblTrangThai.Text = "Sẵn sàng";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể kết nối cơ sở dữ liệu:\n{ex.Message}\n\n" +
                "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            lblTrangThai.Text = "Lỗi kết nối CSDL";
        }
    }

    private void LamMoiForm()
    {
        txtTenKhoa.Clear();
        chkChuaRoNam.Checked = true;
        numNamThanhLap.Value = 1900;
        chkChuaRoGV.Checked = true;
        numTongSoGV.Value = 0;

        idDangSua = null;
        dgvKhoa.ClearSelection();
        txtTenKhoa.Focus();
    }

    private bool ValidateKhoa(out string tenKhoa, out int? namThanhLap, out int? tongSoGV)
    {
        tenKhoa = txtTenKhoa.Text.Trim();
        namThanhLap = chkChuaRoNam.Checked ? null : (int)numNamThanhLap.Value;
        tongSoGV = chkChuaRoGV.Checked ? null : (int)numTongSoGV.Value;

        if (string.IsNullOrWhiteSpace(tenKhoa))
        {
            MessageBox.Show("Vui lòng nhập Tên Khoa!", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenKhoa.Focus();
            return false;
        }

        if (namThanhLap.HasValue && (namThanhLap.Value < 1900 || namThanhLap.Value > DateTime.Now.Year))
        {
            MessageBox.Show($"Năm thành lập phải trong khoảng 1900 - {DateTime.Now.Year}!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            numNamThanhLap.Focus();
            return false;
        }

        if (tongSoGV.HasValue && tongSoGV.Value < 0)
        {
            MessageBox.Show("Tổng số Giảng viên không được là số âm!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            numTongSoGV.Focus();
            return false;
        }

        return true;
    }

    private void chkChuaRoNam_CheckedChanged(object? sender, EventArgs e)
    {
        numNamThanhLap.Enabled = !chkChuaRoNam.Checked;
    }

    private void chkChuaRoGV_CheckedChanged(object? sender, EventArgs e)
    {
        numTongSoGV.Enabled = !chkChuaRoGV.Checked;
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        if (!ValidateKhoa(out string tenKhoa, out int? namThanhLap, out int? tongSoGV)) return;

        try
        {
            using var db = new QuanLySinhVienDbContext();
            if (db.Khoas.Any(k => k.TenKhoa.ToLower() == tenKhoa.ToLower()))
            {
                MessageBox.Show($"Khoa \"{tenKhoa}\" đã tồn tại!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return;
            }

            var khoaMoi = new Khoa
            {
                TenKhoa = tenKhoa,
                NamThanhLap = namThanhLap,
                TongSoGiangVien = tongSoGV
            };

            db.Khoas.Add(khoaMoi);
            db.SaveChanges();

            MessageBox.Show("Thêm khoa mới thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LayDanhSachKhoa();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblTrangThai.Text = "Lỗi lưu dữ liệu";
        }
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (!idDangSua.HasValue)
        {
            MessageBox.Show("Vui lòng chọn Khoa cần sửa trên danh sách!", "Chưa chọn Khoa",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidateKhoa(out string tenKhoa, out int? namThanhLap, out int? tongSoGV)) return;

        try
        {
            using var db = new QuanLySinhVienDbContext();
            var khoa = db.Khoas.Find(idDangSua.Value);
            if (khoa == null)
            {
                MessageBox.Show("Không tìm thấy Khoa trong CSDL (có thể đã bị xóa).", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LayDanhSachKhoa();
                LamMoiForm();
                return;
            }

            if (db.Khoas.Any(k => k.Id != idDangSua.Value && k.TenKhoa.ToLower() == tenKhoa.ToLower()))
            {
                MessageBox.Show($"Tên Khoa \"{tenKhoa}\" đã tồn tại!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return;
            }

            khoa.TenKhoa = tenKhoa;
            khoa.NamThanhLap = namThanhLap;
            khoa.TongSoGiangVien = tongSoGV;

            db.SaveChanges();

            MessageBox.Show("Cập nhật Khoa thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LayDanhSachKhoa();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Cập nhật thất bại:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblTrangThai.Text = "Lỗi cập nhật dữ liệu";
        }
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (!idDangSua.HasValue)
        {
            MessageBox.Show("Vui lòng chọn Khoa cần xóa trên danh sách!", "Chưa chọn Khoa",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new QuanLySinhVienDbContext();
            var khoa = db.Khoas.Find(idDangSua.Value);
            if (khoa == null)
            {
                MessageBox.Show("Không tìm thấy Khoa trong CSDL.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LayDanhSachKhoa();
                LamMoiForm();
                return;
            }

            // Kiểm tra ràng buộc khóa ngoại: không cho xóa Khoa đang có sinh viên
            int soSinhVien = db.SinhViens.Count(sv => sv.KhoaId == khoa.Id);
            if (soSinhVien > 0)
            {
                MessageBox.Show(
                    $"Không thể xóa Khoa \"{khoa.TenKhoa}\" vì hiện đang có {soSinhVien} sinh viên thuộc Khoa này!\n\n" +
                    "Vui lòng chuyển hoặc xóa các sinh viên thuộc Khoa trước khi xóa Khoa.",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa Khoa \"{khoa.TenKhoa}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            db.Khoas.Remove(khoa);
            db.SaveChanges();

            MessageBox.Show("Xóa Khoa thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LayDanhSachKhoa();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Xóa thất bại:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblTrangThai.Text = "Lỗi xóa dữ liệu";
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        LamMoiForm();
    }

    private void dgvKhoa_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvKhoa.Rows[e.RowIndex].DataBoundItem is not Khoa khoa) return;

        idDangSua = khoa.Id;
        txtTenKhoa.Text = khoa.TenKhoa;

        if (khoa.NamThanhLap.HasValue)
        {
            chkChuaRoNam.Checked = false;
            decimal val = Math.Clamp(khoa.NamThanhLap.Value, (int)numNamThanhLap.Minimum, (int)numNamThanhLap.Maximum);
            numNamThanhLap.Value = val;
        }
        else
        {
            chkChuaRoNam.Checked = true;
            numNamThanhLap.Value = 1900;
        }

        if (khoa.TongSoGiangVien.HasValue)
        {
            chkChuaRoGV.Checked = false;
            decimal val = Math.Clamp(khoa.TongSoGiangVien.Value, (int)numTongSoGV.Minimum, (int)numTongSoGV.Maximum);
            numTongSoGV.Value = val;
        }
        else
        {
            chkChuaRoGV.Checked = true;
            numTongSoGV.Value = 0;
        }
    }

    private void dgvKhoa_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        string colName = dgvKhoa.Columns[e.ColumnIndex].Name;
        if ((colName == nameof(colNamThanhLap) || colName == nameof(colTongSoGV)) && e.Value == null)
        {
            e.Value = "Chưa có";
            e.FormattingApplied = true;
        }
    }
}
