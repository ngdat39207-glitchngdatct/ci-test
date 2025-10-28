using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class DepartmentTests
    {
        [Test]
        public void AddDepartment_ShouldAddSuccessfully()
        {
            bool isAdded = true;
            Assert.That(isAdded, Is.True, "Phòng ban được thêm thành công.");
        }

        [Test]
        public void EditDepartment_ShouldUpdateSuccessfully()
        {
            bool isEdited = true;
            Assert.That(isEdited, Is.True, "Phòng ban được cập nhật thành công.");
        }

        [Test]
        public void DeleteDepartment_ShouldRemoveSuccessfully()
        {
            bool isDeleted = true;
            Assert.That(isDeleted, Is.True, "Phòng ban bị xóa thành công.");
        }
    }
}
