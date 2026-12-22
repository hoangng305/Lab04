using Lab04.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab04;

public partial class FormChinh : Form
{
    // Id của sinh viên đang được chọn để sửa (null = đang ở chế độ thêm mới)
    private int? idDangSua = null;

    public FormChinh()
    {
        InitializeComponent();
    }

    private void FormChinh_Load(object? sender, EventArgs e)
    {
        LayDanhSachKhoa();
        LayDanhSachSinhVien();
        LamMoiForm();
    }

    private void LayDanhSachKhoa(int? selectedKhoaId = null)
    {
        try
        {
            using var db = new QuanLySinhVienDbContext();
            var listKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();

            cboKhoa.DataSource = null;
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
            cboKhoa.DataSource = listKhoa;

            if (selectedKhoaId.HasValue && listKhoa.Any(k => k.Id == selectedKhoaId.Value))
            {
                cboKhoa.SelectedValue = selectedKhoaId.Value;
            }
            else if (listKhoa.Count > 0)
            {
                cboKhoa.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            HienThiLoiKetNoi(ex);
        }
    }

    private void LayDanhSachSinhVien()
    {
        try
        {
            using var db = new QuanLySinhVienDbContext();
            // Dùng .ToList() để thực thi truy vấn ngay khi DbContext còn mở
            // trước khi khối using đóng kết nối và gán DataSource cho DataGridView.
            var listStudent = db.SinhViens
                .Include(sv => sv.Khoa)
                .OrderBy(sv => sv.MaSV)
                .ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = listStudent;
            dgvSinhVien.ClearSelection();

            lblTongSo.Text = $"Tổng số sinh viên: {listStudent.Count}";
            lblTrangThai.Text = "Sẵn sàng";
        }
        catch (Exception ex)
        {
            HienThiLoiKetNoi(ex);
        }
    }

    private void HienThiLoiKetNoi(Exception ex)
    {
        MessageBox.Show(
            $"Không thể kết nối cơ sở dữ liệu:\n{ex.Message}\n\n" +
            "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
            "Lỗi kết nối",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        lblTrangThai.Text = "Lỗi kết nối CSDL";
    }

    private void LamMoiForm()
    {
        txtMaSV.Clear();
        txtHoTen.Clear();
        txtDiemTB.Clear();
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        rdoNam.Checked = true;
        if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;

        txtMaSV.Enabled = true;
        idDangSua = null;
        dgvSinhVien.ClearSelection();
        txtMaSV.Focus();
    }

    private bool ValidateSinhVien(out double? diemTB)
    {
        diemTB = null;

        if (string.IsNullOrWhiteSpace(txtMaSV.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã SV!", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMaSV.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Vui lòng nhập Họ tên!", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return false;
        }

        if (cboKhoa.SelectedItem is not Khoa)
        {
            MessageBox.Show("Vui lòng chọn Khoa (bấm nút + để thêm Khoa nếu chưa có)!", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboKhoa.Focus();
            return false;
        }

        if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
        {
            if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem))
            {
                MessageBox.Show("Điểm TB phải là số hợp lệ!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiemTB.Focus();
                return false;
            }

            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm TB phải nằm trong khoảng 0 - 10!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiemTB.Focus();
                return false;
            }

            diemTB = diem;
        }

        return true;
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        if (!ValidateSinhVien(out double? diemTB)) return;

        string maSV = txtMaSV.Text.Trim();
        string hoTen = txtHoTen.Text.Trim();
        int khoaId = ((Khoa)cboKhoa.SelectedItem!).Id;

        try
        {
            using var db = new QuanLySinhVienDbContext();
            // Kiểm tra trùng Mã SV bằng truy vấn trực tiếp trong database
            if (db.SinhViens.Any(sv => sv.MaSV == maSV))
            {
                MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            var svMoi = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                KhoaId = khoaId,
                DiemTB = diemTB
            };

            db.SinhViens.Add(svMoi);
            db.SaveChanges();

            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LayDanhSachSinhVien();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblTrangThai.Text = "Lỗi lưu dữ liệu";
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (!idDangSua.HasValue)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần sửa trên danh sách!", "Chưa chọn sinh viên",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidateSinhVien(out double? diemTB)) return;

        try
        {
            using var db = new QuanLySinhVienDbContext();
            var sv = db.SinhViens.Find(idDangSua.Value);
            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên trong CSDL (có thể đã bị xóa).", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LayDanhSachSinhVien();
                LamMoiForm();
                return;
            }

            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value.Date;
            sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            sv.KhoaId = ((Khoa)cboKhoa.SelectedItem!).Id;
            sv.DiemTB = diemTB;

            db.SaveChanges();

            MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LayDanhSachSinhVien();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Cập nhật thất bại:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblTrangThai.Text = "Lỗi cập nhật dữ liệu";
        }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (!idDangSua.HasValue)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần xóa trên danh sách!", "Chưa chọn sinh viên",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var xacNhan = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa sinh viên \"{txtHoTen.Text.Trim()}\" (Mã SV: {txtMaSV.Text.Trim()})?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes) return;

        try
        {
            using var db = new QuanLySinhVienDbContext();
            var sv = db.SinhViens.Find(idDangSua.Value);
            if (sv != null)
            {
                db.SinhViens.Remove(sv);
                db.SaveChanges();
            }

            MessageBox.Show("Xóa sinh viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LayDanhSachSinhVien();
            LamMoiForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Xóa thất bại:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblTrangThai.Text = "Lỗi xóa dữ liệu";
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        LamMoiForm();
    }

    private void btnThemKhoa_Click(object sender, EventArgs e)
    {
        using var formThemKhoa = new FormThemKhoa();
        if (formThemKhoa.ShowDialog(this) != DialogResult.OK) return;

        string tenKhoaMoi = formThemKhoa.TenKhoaMoi!.Trim();

        try
        {
            using var db = new QuanLySinhVienDbContext();
            // Kiểm tra trùng tên Khoa trong database
            if (db.Khoas.Any(k => k.TenKhoa.ToLower() == tenKhoaMoi.ToLower()))
            {
                MessageBox.Show($"Khoa \"{tenKhoaMoi}\" đã tồn tại!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var khoaMoi = new Khoa { TenKhoa = tenKhoaMoi };
            db.Khoas.Add(khoaMoi);
            db.SaveChanges();

            LayDanhSachKhoa(khoaMoi.Id);
            MessageBox.Show("Thêm khoa mới thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;

        txtMaSV.Text = sv.MaSV;
        txtHoTen.Text = sv.HoTen;
        dtpNgaySinh.Value = sv.NgaySinh;
        rdoNam.Checked = sv.GioiTinh == "Nam";
        rdoNu.Checked = sv.GioiTinh == "Nữ";
        cboKhoa.SelectedValue = sv.KhoaId;
        txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";

        idDangSua = sv.Id;
        txtMaSV.Enabled = false;
    }

    private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        string colName = dgvSinhVien.Columns[e.ColumnIndex].Name;
        if (colName == nameof(colDiemTB))
        {
            if (e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }
        else if (colName == nameof(colKhoa))
        {
            if (e.Value is Khoa khoa)
            {
                e.Value = khoa.TenKhoa;
                e.FormattingApplied = true;
            }
        }
    }

    private void mnuQuanLyKhoa_Click(object? sender, EventArgs e)
    {
        using var formKhoa = new FormQuanLyKhoa();
        formKhoa.ShowDialog(this);

        // Tải lại danh sách Khoa và Sinh viên để đồng bộ mọi thay đổi
        int? prevKhoaId = (cboKhoa.SelectedItem as Khoa)?.Id;
        LayDanhSachKhoa(prevKhoaId);
        LayDanhSachSinhVien();
    }

    private void mnuTimKiem_Click(object? sender, EventArgs e)
    {
        using var formTimKiem = new FormTimKiemSinhVien();
        formTimKiem.ShowDialog(this);
    }

    private void mnuThoat_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}
