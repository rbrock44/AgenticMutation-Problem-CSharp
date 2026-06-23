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

using System.Text.Json;
using Xunit;

namespace IndustrialLogic.Tests;

public class OrdersWriterTests
{
    private static readonly Product FireTruck =
        new("f1234", "Fire Truck", Color.Red, 8.95m, ProductSize.Medium);

    private static readonly Product ToyConvertible =
        new("p1112", "Toy Porsche Convertible", Color.Pink, 230.0m, ProductSize.NotApplicable);

    [Fact]
    public void NoOrders()
    {
        var orders = new Orders();
        var writer = new OrdersWriter(orders);

        var result = JsonDocument.Parse(writer.GetContents());
        var orderArray = result.RootElement.GetProperty("orders");

        Assert.Equal(0, orderArray.GetArrayLength());
    }

    [Fact]
    public void OneOrderNoProducts()
    {
        var orders = new Orders();
        var order = new Order("321");
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var firstOrder = result.RootElement.GetProperty("orders")[0];

        Assert.Equal("321", firstOrder.GetProperty("id").GetString());
        Assert.Equal(0, firstOrder.GetProperty("products").GetArrayLength());
    }

    [Fact]
    public void OneOrderOneProduct()
    {
        var orders = new Orders();
        var order = new Order("321");
        order.AddProduct(FireTruck);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.Equal("f1234", product.GetProperty("id").GetString());
        Assert.Equal("red", product.GetProperty("color").GetString());
        Assert.Equal("medium", product.GetProperty("size").GetString());
        Assert.Equal("Fire Truck", product.GetProperty("name").GetString());
        Assert.Equal(8.95m, product.GetProperty("price").GetProperty("amount").GetDecimal());
        Assert.Equal("USD", product.GetProperty("price").GetProperty("currency").GetString());
    }

    [Fact]
    public void ProductWithDiscount()
    {
        var orders = new Orders();
        var order = new Order("500");
        var discountedTruck = new Product("f1234", "Fire Truck", Color.Red, 8.95m, ProductSize.Medium, 0.1m);
        order.AddProduct(discountedTruck);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.Equal(8.055m, product.GetProperty("price").GetProperty("amount").GetDecimal());
        Assert.Equal("10%", product.GetProperty("discount").GetString());
    }

    [Fact]
    public void ProductWithNoSizeOmitsSize()
    {
        var orders = new Orders();
        var order = new Order("700");
        order.AddProduct(ToyConvertible);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.False(product.TryGetProperty("size", out _));
    }

    [Fact]
    public void PinkProductHasPinkColor()
    {
        var orders = new Orders();
        var order = new Order("800");
        order.AddProduct(ToyConvertible);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.Equal("pink", product.GetProperty("color").GetString());
    }

    [Fact]
    public void WhiteProductHasWhiteColor()
    {
        var orders = new Orders();
        var order = new Order("801");
        var whiteProduct = new Product("w001", "White Widget", Color.White, 5.0m, ProductSize.Large);
        order.AddProduct(whiteProduct);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.Equal("white", product.GetProperty("color").GetString());
        Assert.Equal("large", product.GetProperty("size").GetString());
    }

    [Fact]
    public void YellowProductHasYellowColor()
    {
        var orders = new Orders();
        var order = new Order("802");
        var yellowProduct = new Product("y001", "Yellow Yo-Yo", Color.Yellow, 3.5m, ProductSize.Small);
        order.AddProduct(yellowProduct);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.Equal("yellow", product.GetProperty("color").GetString());
        Assert.Equal("small", product.GetProperty("size").GetString());
    }

    [Fact]
    public void TwoOrdersAreSeparatedByComma()
    {
        var orders = new Orders();
        orders.AddOrder(new Order("100"));
        orders.AddOrder(new Order("200"));

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var orderArray = result.RootElement.GetProperty("orders");

        Assert.Equal(2, orderArray.GetArrayLength());
        Assert.Equal("100", orderArray[0].GetProperty("id").GetString());
        Assert.Equal("200", orderArray[1].GetProperty("id").GetString());
    }

    [Fact]
    public void TwoProductsInOneOrderBothAppear()
    {
        var orders = new Orders();
        var order = new Order("300");
        order.AddProduct(FireTruck);
        order.AddProduct(ToyConvertible);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var products = result.RootElement.GetProperty("orders")[0].GetProperty("products");

        Assert.Equal(2, products.GetArrayLength());
        Assert.Equal("f1234", products[0].GetProperty("id").GetString());
        Assert.Equal("p1112", products[1].GetProperty("id").GetString());
    }

    [Fact]
    public void ZeroDiscountProductHasNoDiscountField()
    {
        var orders = new Orders();
        var order = new Order("400");
        var zeroDiscountProduct = new Product("z001", "Gadget", Color.Red, 15.0m, ProductSize.Small, 0m);
        order.AddProduct(zeroDiscountProduct);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.False(product.TryGetProperty("discount", out _));
        Assert.Equal(15.0m, product.GetProperty("price").GetProperty("amount").GetDecimal());
    }

    [Fact]
    public void FullDiscountProductHasZeroPrice()
    {
        var orders = new Orders();
        var order = new Order("900");
        var freeProduct = new Product("f001", "Freebie", Color.Red, 20.0m, ProductSize.Medium, 1.0m);
        order.AddProduct(freeProduct);
        orders.AddOrder(order);

        var writer = new OrdersWriter(orders);
        var result = JsonDocument.Parse(writer.GetContents());
        var product = result.RootElement.GetProperty("orders")[0].GetProperty("products")[0];

        Assert.Equal(0m, product.GetProperty("price").GetProperty("amount").GetDecimal());
        Assert.Equal("100%", product.GetProperty("discount").GetString());
    }
}
