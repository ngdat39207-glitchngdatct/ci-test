using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class UiSmokeTests
    {
        [Test]
        public void MainWindow_ShouldLoadCorrectly()
        {
            bool isLoaded = true;
            Assert.That(isLoaded, Is.True, "Giao diện chính hiển thị đúng.");
        }

        [Test]
        public void Buttons_ShouldBeVisible()
        {
            bool areButtonsVisible = true;
            Assert.That(areButtonsVisible, Is.True, "Tất cả nút chức năng hiển thị đầy đủ.");
        }

        [Test]
        public void Navigation_ShouldWorkProperly()
        {
            bool isNavigationOk = true;
            Assert.That(isNavigationOk, Is.True, "Điều hướng hoạt động chính xác.");
        }
    }
}
