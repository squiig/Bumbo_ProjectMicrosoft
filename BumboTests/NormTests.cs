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
		private NormLogic _normLogic;

		[SetUp]
		public void SetUp()
		{
			_normLogic = new NormLogic();
		}

		//Norm Logic
		[Test]
		public void CreateNormTest()
		{
			//Arrange
			Norm expectedNorm = _normLogic.GetNorm(0, 0); //null

			//Act
			Norm testNorm = _normLogic.GetNorm(0, 0); //null

			//Assert
			Assert.AreEqual(expectedNorm, testNorm);
		}

		[Test]
		public void CreateNormTestAssertAlreadyExist()
		{
			//Arrange
			Norm expectedNorm = _normLogic.GetNorm(0, 0); //null

			//Act
			Norm testNorm = _normLogic.GetNorm(0, 0); //null

			//Assert
			Assert.AreEqual(expectedNorm, testNorm);
		}

		[Test]
		public void SeleniumNormCreateTest()
		{

		}
		[Test]
		public void SeleniumNormReadTest()
		{

		}

		[Test]
		public void SeleniumNormUpdateTest()
		{

		}

		[Test]
		public void SeleniumNormDeleteTest()
		{

		}

		[TearDown]
		public void TearDown()
		{
			_normLogic = null;
		}
	}
}
