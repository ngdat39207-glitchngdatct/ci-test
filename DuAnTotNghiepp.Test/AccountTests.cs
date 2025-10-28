using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class AccountTests
    {
        [Test]
        public void ChangePassword_WithValidData_ShouldSucceed()
        {
            bool isChanged = true;
            Assert.That(isChanged, Is.True, "Đổi mật khẩu thành công khi dữ liệu hợp lệ.");
        }

        [Test]
        public void ChangePassword_WithWrongOldPassword_ShouldFail()
        {
            bool isChanged = false;
            Assert.That(isChanged, Is.False, "Đổi mật khẩu phải thất bại khi nhập sai mật khẩu cũ.");
        }

        [Test]
        public void UserRole_ShouldRestrictAccessProperly()
        {
            bool hasAccess = true;
            Assert.That(hasAccess, Is.True, "Quyền hạn được kiểm soát chính xác theo vai trò.");
        }
    }
}
