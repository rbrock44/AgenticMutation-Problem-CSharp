// ***************************************************************************
// Copyright (c) 2026, Industrial Logic, Inc., All Rights Reserved.
//
// This code is the exclusive property of Industrial Logic, Inc. It may ONLY be
// used by students during Industrial Logic's workshops or by individuals
// who are being coached by Industrial Logic on a project.
//
// This code may NOT be copied or used for any other purpose without the prior
// written consent of Industrial Logic, Inc.
// ****************************************************************************

using Xunit;

namespace IndustrialLogic.Tests;

public class DiscountCalculatorTests
{
    private static readonly Product BaseProduct =
        new("x001", "Widget", Color.Red, 100.0m, ProductSize.Medium);

    [Fact]
    public void ZeroDiscountReturnsFullPrice()
    {
        var product = new Product("x001", "Widget", Color.Red, 100.0m, ProductSize.Medium, 0m);
        Assert.Equal(100.0m, DiscountCalculator.ApplyDiscount(product));
    }

    [Fact]
    public void PartialDiscountReducesPrice()
    {
        var product = new Product("x001", "Widget", Color.Red, 100.0m, ProductSize.Medium, 0.25m);
        Assert.Equal(75.0m, DiscountCalculator.ApplyDiscount(product));
    }

    [Fact]
    public void FullDiscountReturnsZeroPrice()
    {
        var product = new Product("x001", "Widget", Color.Red, 100.0m, ProductSize.Medium, 1.0m);
        Assert.Equal(0m, DiscountCalculator.ApplyDiscount(product));
    }

    [Fact]
    public void NegativeDiscountReturnsFullPrice()
    {
        var product = new Product("x001", "Widget", Color.Red, 100.0m, ProductSize.Medium, -0.1m);
        Assert.Equal(100.0m, DiscountCalculator.ApplyDiscount(product));
    }

    [Fact]
    public void FormatDiscountShowsPercentage()
    {
        Assert.Equal("10%", DiscountCalculator.FormatDiscount(0.1m));
    }

    [Fact]
    public void FormatDiscountZeroShowsZeroPercent()
    {
        Assert.Equal("0%", DiscountCalculator.FormatDiscount(0m));
    }

    [Fact]
    public void FormatDiscountHundredPercent()
    {
        Assert.Equal("100%", DiscountCalculator.FormatDiscount(1.0m));
    }
}
