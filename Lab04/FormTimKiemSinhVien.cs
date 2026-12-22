using Lab04.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab04;

public partial class FormTimKiemSinhVien : Form
{
    private bool dangKhoiTao = true;

    public FormTimKiemSinhVien()
    {
        InitializeComponent();
    }

    private void FormTimKiemSinhVien_Load(object? sender, EventArgs e)
    {
        dangKhoiTao = true;
        NapDanhSachKhoa();
        dangKhoiTao = false;
        ThucHienTimKiem();
    }

    private void NapDanhSachKhoa()
    {
        try
        {
            using var db = new QuanLySinhVienDbContext();
            var listKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();
            listKhoa.Insert(0, new Khoa { Id = 0, TenKhoa = "-- Tất cả Khoa --" });

            cboKhoa.DataSource = null;
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
            cboKhoa.DataSource = listKhoa;
            cboKhoa.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể tải danh sách Khoa:\n{ex.Message}",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BoLoc_Changed(object? sender, EventArgs e)
    {
        if (dangKhoiTao) return;
        ThucHienTimKiem();
    }

    private void ThucHienTimKiem()
    {
        double diemTu = (double)numDiemTu.Value;
        double diemDen = (double)numDiemDen.Value;

        if (diemTu > diemDen)
        {
            lblKetQua.Text = "Khoảng điểm không hợp lệ (Điểm từ phải ≤ Điểm đến)";
            dgvKetQua.DataSource = null;
            return;
        }

        string tuKhoa = txtTuKhoa.Text.Trim();
        int khoaId = (cboKhoa.SelectedItem as Khoa)?.Id ?? 0;
        bool baoGomChuaCoDiem = chkBaoGomChuaCoDiem.Checked;

        try
        {
            using var db = new QuanLySinhVienDbContext();

            IQueryable<SinhVien> truyVan = db.SinhViens.Include(sv => sv.Khoa);

            if (khoaId > 0)
            {
                truyVan = truyVan.Where(sv => sv.KhoaId == khoaId);
            }

            // Đưa dữ liệu ra bộ nhớ trước khi lọc không phân biệt hoa/thường
            // (hỗ trợ đầy đủ tiếng Việt có dấu) và lọc khoảng điểm nullable
            var ketQua = truyVan.ToList();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                ketQua = ketQua.Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ketQua = ketQua.Where(sv =>
                (!sv.DiemTB.HasValue && baoGomChuaCoDiem) ||
                (sv.DiemTB.HasValue && sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen))
                .OrderBy(sv => sv.MaSV)
                .ToList();

            dgvKetQua.DataSource = null;
            dgvKetQua.DataSource = ketQua;
            dgvKetQua.ClearSelection();

            lblKetQua.Text = $"Tìm thấy: {ketQua.Count} sinh viên";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể tra cứu dữ liệu:\n{ex.Message}",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnXoaBoLoc_Click(object? sender, EventArgs e)
    {
        dangKhoiTao = true;
        txtTuKhoa.Clear();
        if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
        numDiemTu.Value = 0;
        numDiemDen.Value = 10;
        chkBaoGomChuaCoDiem.Checked = true;
        dangKhoiTao = false;

        ThucHienTimKiem();
        txtTuKhoa.Focus();
    }

    private void dgvKetQua_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        string colName = dgvKetQua.Columns[e.ColumnIndex].Name;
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
}
