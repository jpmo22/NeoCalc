using NeoCalc;

namespace NeoCalcTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            string result; 
            bool success;
            string errorMessage;
            NeoCalc.NeoCalc o = new();
            INeoCalc o1 = o;
            o1.Evaluate("2+2", out result, out success, out errorMessage);
            Assert.AreEqual("", errorMessage);
            Assert.AreEqual(true, success);
            Assert.AreEqual("4", result);
        }
    }
}
