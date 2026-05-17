using NUnit.Framework;
using System.Collections.Generic;
using EatswayMini.Web.Models;
using EatswayMini.Web.Services;

namespace Activity5.test
{
    [TestFixture]
    public class CatalogServiceTests
    {
        private CatalogService _service = null!;

        [SetUp]
        public void Setup()
        {
            _service = new CatalogService();
        }

        [Test]
        public void GetAllItems_WhenCalled_ReturnsDefaultItems()
        {
            // Act
            List<CatalogItem> results = _service.GetAllItems();

            // Assert
            Assert.That(results, Is.Not.Null);
            Assert.That(results.Count, Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void AddItem_ValidInputs_ReturnsTrueAndIncrementsList()
        {
            // Arrange
            var newItem = new CatalogItem { Name = "Mechanical Keyboard", Price = 89.99 };
            int initialCount = _service.GetAllItems().Count;

            // Act
            bool isSuccess = _service.AddItem(newItem);
            int postCount = _service.GetAllItems().Count;

            // Assert
            Assert.That(isSuccess, Is.True);
            Assert.That(postCount, Is.EqualTo(initialCount + 1));
        }

        [Test]
        public void AddItem_InvalidInputs_ReturnsFalseAndDoesNotAdd()
        {
            // Arrange
            var brokenItem = new CatalogItem { Name = "Broken Headset", Price = -5.00 };
            int initialCount = _service.GetAllItems().Count;

            // Act
            bool isSuccess = _service.AddItem(brokenItem);
            int postCount = _service.GetAllItems().Count;

            // Assert
            Assert.That(isSuccess, Is.False);
            Assert.That(postCount, Is.EqualTo(initialCount));
        }

        [Test]
        public void DeleteItem_ExistingId_ReturnsTrueAndRemovesItem()
        {
            // Act
            bool isSuccess = _service.DeleteItem(1);
            var missingItem = _service.GetItemById(1);

            // Assert
            Assert.That(isSuccess, Is.True);
            Assert.That(missingItem, Is.Null);
        }
    }
}