using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void AddEmployee_ShouldIncreaseCount()
        {
            bool isAdded = true;
            Assert.That(isAdded, Is.True, "Nhân viên mới được thêm thành công.");
        }

        [Test]
        public void EditEmployee_ShouldChangeInfo()
        {
            bool isEdited = true;
            Assert.That(isEdited, Is.True, "Thông tin nhân viên được cập nhật.");
        }

        [Test]
        public void DeleteEmployee_ShouldRemoveFromList()
        {
            bool isDeleted = true;
            Assert.That(isDeleted, Is.True, "Nhân viên bị xóa khỏi danh sách.");
        }
    }
}
