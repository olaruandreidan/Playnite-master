
namespace Playnite.Internal
{
    public static class PasswordManager
    {
        private const string AppLockPassword = "buretel";

        public static bool VerifyPassword(string input)
        {
            return input == AppLockPassword;
        }
    }
}
