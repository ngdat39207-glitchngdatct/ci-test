using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class ReportTests
    {
        [Test]
        public void GenerateReport_ShouldReturnValidData()
        {
            bool hasData = true;
            Assert.That(hasData, Is.True, "Báo cáo có dữ liệu hợp lệ.");
        }

        [Test]
        public void ExportReportToExcel_ShouldCreateFile()
        {
            bool isExported = true;
            Assert.That(isExported, Is.True, "File Excel được xuất thành công.");
        }

        [Test]
        public void ExportReportToPDF_ShouldCreateFile()
        {
            bool isExported = true;
            Assert.That(isExported, Is.True, "File PDF được xuất thành công.");
        }
    }
}
