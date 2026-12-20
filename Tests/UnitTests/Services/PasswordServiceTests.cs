using Service;

namespace UnitTests.Services
{
    // No mock here: PasswordService has no dependencies, so it is tested with the real zxcvbn library.
    public class PasswordServiceTests
    {
        private const int MinScore = 0;
        private const int MaxScore = 4;
        private const int WeakScoreLimit = 1;
        private const int StrongScoreMinimum = 3;

        private readonly PasswordService _passwordService = new();

        [Theory]
        [InlineData("123")]
        [InlineData("password")]
        [InlineData("aaaaaa")]
        public void CheckPasswordStrength_WeakPassword_ReturnsLowScore(string password)
        {
            int score = _passwordService.CheckPasswordStrength(password);

            Assert.InRange(score, MinScore, WeakScoreLimit);
        }

        [Theory]
        [InlineData("Tr0mbone!Galaxy#Pickle42")]
        [InlineData("correct-horse-battery-staple-91")]
        public void CheckPasswordStrength_StrongPassword_ReturnsHighScore(string password)
        {
            int score = _passwordService.CheckPasswordStrength(password);

            Assert.InRange(score, StrongScoreMinimum, MaxScore);
        }
    }
}
