using System.ComponentModel;

namespace Lab04.Models;

public class Khoa
{
    public int Id { get; set; }

    [DisplayName("Tên Khoa")]
    public string TenKhoa { get; set; } = "";

    [DisplayName("Năm thành lập")]
    public int? NamThanhLap { get; set; }

    [DisplayName("Tổng số Giảng viên")]
    public int? TongSoGiangVien { get; set; }

    [Browsable(false)]
    public ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();

    public override string ToString()
    {
        return TenKhoa;
    }
}
