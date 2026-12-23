using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DentalClinic.Controls;
using Xunit;

namespace DentalClinic.Tests
{
    public class ToothFormulaTests
    {
        [Theory]
        [InlineData("Healthy", "Caries")]
        [InlineData("Caries", "Treated")]
        [InlineData("Treated", "Missing")]
        [InlineData("Missing", "Healthy")]
        public void NextState_CyclesInOrder(string current, string expected)
        {
            Assert.Equal(expected, ToothFormula.NextState(current));
        }

        [Fact]
        public void NextState_UnknownValue_ResetsToHealthy()
        {
            Assert.Equal("Healthy", ToothFormula.NextState("Unknown"));
            Assert.Equal("Healthy", ToothFormula.NextState(""));
            Assert.Equal("Healthy", ToothFormula.NextState("Filling"));
        }

        [Fact]
        public void NextState_FullCycle_ReturnsToStart()
        {
            var state = "Healthy";
            for (int i = 0; i < 4; i++) state = ToothFormula.NextState(state);
            Assert.Equal("Healthy", state);
        }

        [Theory]
        [InlineData("Healthy", "Здоровый")]
        [InlineData("Caries", "Кариес")]
        [InlineData("Treated", "Пролечен")]
        [InlineData("Missing", "Отсутствует")]
        public void TranslateState_ReturnsRussianLabel(string state, string expected)
        {
            Assert.Equal(expected, ToothFormula.TranslateState(state));
        }

        [Fact]
        public void TranslateState_UnknownValue_ReturnsHealthyLabel()
        {
            Assert.Equal("Здоровый", ToothFormula.TranslateState("Unknown"));
        }
    }
}
