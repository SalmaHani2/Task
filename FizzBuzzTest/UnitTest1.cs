using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace FizzBuzzTest
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void isempty()
        {
            //arrange
            string p= "";

            //act
            string e = "Input is null or empty.";

            //assert
            Assert.Equals(e, p);
        }
    }




}
