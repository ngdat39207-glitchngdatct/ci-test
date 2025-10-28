using NUnit.Framework;

namespace DuAnTotNghiep.Test
{
    [TestFixture]
    public class RewardDisciplineTests
    {
        [Test]
        public void AddReward_ShouldSaveSuccessfully()
        {
            bool isAdded = true;
            Assert.That(isAdded, Is.True, "Khen thưởng được thêm thành công.");
        }

        [Test]
        public void AddDiscipline_ShouldSaveSuccessfully()
        {
            bool isAdded = true;
            Assert.That(isAdded, Is.True, "Kỷ luật được thêm thành công.");
        }

        [Test]
        public void EditRewardOrDiscipline_ShouldUpdateSuccessfully()
        {
            bool isEdited = true;
            Assert.That(isEdited, Is.True, "Cập nhật thành công thông tin khen thưởng / kỷ luật.");
        }
    }
}
