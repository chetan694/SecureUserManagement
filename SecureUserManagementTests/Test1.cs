using Microsoft.VisualStudio.TestTools.UnitTesting;
using SecureUserManagement;

namespace SecureUserManagementTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Register_Test()
        {
            AuthenticationService auth = new AuthenticationService();

            bool result = auth.Register("Chetan", "1234");

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Login_Test()
        {
            AuthenticationService auth = new AuthenticationService();

            auth.Register("Chetan", "1234");

            bool result = auth.Login("Chetan", "1234");

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Encryption_Test()
        {
            SecurityService security = new SecurityService();

            string encrypted = security.Encrypt("Hello");

            string decrypted = security.Decrypt(encrypted);

            Assert.AreEqual("Hello", decrypted);
        }

        [TestMethod]
        public void PasswordHash_Test()
        {
            SecurityService security = new SecurityService();

            string hashed = security.HashPassword("1234");

            bool result = security.VerifyPassword("1234", hashed);

            Assert.IsTrue(result);
        }
    }
}