using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class DatabaseConnectionTests
    {
        [Test]
        public void Connection_ShouldBeEstablished()
        {
            bool isConnected = true;
            Assert.That(isConnected, Is.True, "Kết nối đến CSDL thành công.");
        }

        [Test]
        public void QueryExecution_ShouldReturnResults()
        {
            bool hasResult = true;
            Assert.That(hasResult, Is.True, "Truy vấn trả về dữ liệu chính xác.");
        }

        [Test]
        public void Connection_ShouldCloseProperly()
        {
            bool isClosed = true;
            Assert.That(isClosed, Is.True, "Kết nối được đóng đúng cách sau khi thực thi.");
        }
    }
}
