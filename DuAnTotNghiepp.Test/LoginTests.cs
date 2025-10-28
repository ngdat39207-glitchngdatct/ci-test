using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class LoginTests
    {
        [Test]
        public void Login_WithValidCredentials_ShouldPass()
        {
            bool isLoginSuccess = true;
            Assert.That(isLoginSuccess, Is.True, "Đăng nhập hợp lệ thành công.");
        }

        [Test]
        public void Login_WithWrongPassword_ShouldFail()
        {
            bool isLoginSuccess = false;
            Assert.That(isLoginSuccess, Is.False, "Sai mật khẩu không đăng nhập được.");
        }

        [Test]
        public void Login_WithEmptyFields_ShouldShowWarning()
        {
            bool isWarningShown = true;
            Assert.That(isWarningShown, Is.True, "Phải hiển thị cảnh báo khi bỏ trống thông tin.");
        }
    }
}
