using Bumbo.BusinessLogic;
using Bumbo.DataAccess.Models;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BumboTests
{
	public class NormTests
	{
		private NormLogic NormLogic;

		[SetUp]
		public void SetUp()
		{
			NormLogic = new NormLogic();
		}

		[Test]
		public void NormLogicCreateTest() {
			//Arrange
			Norm expectedNorm = NormLogic.GetNorm(0,0); //null

			//Act
			Norm testNorm = NormLogic.GetNorm(0,0); //null

			//Assert
			Assert.AreEqual(expectedNorm, testNorm);
		}

		[TearDown]
		public void TearDown() {
			NormLogic = null;
		}
	}
}
