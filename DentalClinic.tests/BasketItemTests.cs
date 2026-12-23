using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DentalClinic.Models;
using DentalClinic.Views;
using Xunit;

namespace DentalClinic.tests
{
    public class BasketItemTests
    {
        [Fact]
        public void Sum_EqualsPriceTimesQuantity()
        {
            var item = new BasketItem
            {
                Service = new Service { Price = 1000m },
                Quantity = 3
            };

            Assert.Equal(3000m, item.Sum);
        }

        [Theory]
        [InlineData(1, 500, 500)]
        [InlineData(2, 500, 1000)]
        [InlineData(10, 300, 3000)]
        [InlineData(1, 0, 0)]
        public void Sum_VariousCombinations(int qty, decimal price, decimal expected)
        {
            var item = new BasketItem
            {
                Service = new Service { Price = price },
                Quantity = qty
            };

            Assert.Equal(expected, item.Sum);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(-1, 1)]
        [InlineData(-100, 1)]
        [InlineData(1, 1)]
        [InlineData(5, 5)]
        public void Quantity_ClampsToOne_Minimum(int input, int expected)
        {
            var item = new BasketItem { Service = new Service { Price = 100 } };
            item.Quantity = input;

            Assert.Equal(expected, item.Quantity);
        }

        [Fact]
        public void Quantity_Change_RaisesPropertyChanged_ForQuantityAndSum()
        {
            var item = new BasketItem { Service = new Service { Price = 100 } };
            var raised = new List<string?>();
            item.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

            item.Quantity = 5;

            Assert.Contains(nameof(BasketItem.Quantity), raised);
            Assert.Contains(nameof(BasketItem.Sum), raised);
        }

        [Fact]
        public void Quantity_Change_RecalculatesSum()
        {
            var item = new BasketItem
            {
                Service = new Service { Price = 200 },
                Quantity = 1
            };
            Assert.Equal(200m, item.Sum);

            item.Quantity = 4;
            Assert.Equal(800m, item.Sum);
        }
    }
}
