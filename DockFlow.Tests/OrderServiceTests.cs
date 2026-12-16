using DockFlow.Application.Common.Exceptions;
using DockFlow.Application.Features.Orders.Models;
using DockFlow.Application.Features.Orders.Services;
using DockFlow.Tests.Fakes;
using Xunit;

namespace DockFlow.Tests;

public class OrderServiceTests
{
    private static OrderListFilterModel Filter(string? search = null, int page = 1, int pageSize = 6) =>
        new(search, null, null, null, null, OrderTab.All, page, pageSize);

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(3, 3)]
    [InlineData(999_999_999, 100_000)]
    public async Task GetListAsync_ClampsPage(int page, int expected)
    {
        var repository = new FakeOrderRepository();

        await new OrderService(repository).GetListAsync(Filter(page: page), CancellationToken.None);

        Assert.Equal(expected, repository.ReceivedFilter!.Page);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(20, 20)]
    [InlineData(10_000, 50)]
    public async Task GetListAsync_ClampsPageSize(int pageSize, int expected)
    {
        var repository = new FakeOrderRepository();

        await new OrderService(repository).GetListAsync(Filter(pageSize: pageSize), CancellationToken.None);

        Assert.Equal(expected, repository.ReceivedFilter!.PageSize);
    }

    [Theory]
    [InlineData("  FR0016  ", "FR0016")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public async Task GetListAsync_NormalizesSearch(string? search, string? expected)
    {
        var repository = new FakeOrderRepository();

        await new OrderService(repository).GetListAsync(Filter(search), CancellationToken.None);

        Assert.Equal(expected, repository.ReceivedFilter!.Search);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-3, 1)]
    [InlineData(4, 4)]
    [InlineData(10_000, 50)]
    public async Task GetRecentAsync_ClampsCount(int count, int expected)
    {
        var repository = new FakeOrderRepository();

        await new OrderService(repository).GetRecentAsync(count, CancellationToken.None);

        Assert.Equal(expected, repository.ReceivedRecentCount!.Value);
    }

    [Fact]
    public async Task GetTabCountsAsync_NormalizesFilter()
    {
        var repository = new FakeOrderRepository();

        await new OrderService(repository).GetTabCountsAsync(Filter("  abc "), CancellationToken.None);

        Assert.Equal("abc", repository.ReceivedFilter!.Search);
    }

    [Fact]
    public async Task GetDetailAsync_ThrowsNotFound_WhenOrderMissing()
    {
        var service = new OrderService(new FakeOrderRepository { Detail = null });

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetDetailAsync(99, CancellationToken.None));
    }

    [Fact]
    public async Task GetDetailAsync_ReturnsOrder_WhenFound()
    {
        var detail = new OrderDetailModel { Id = 7, Number = "FR001383" };
        var service = new OrderService(new FakeOrderRepository { Detail = detail });

        var result = await service.GetDetailAsync(7, CancellationToken.None);

        Assert.Same(detail, result);
    }
}
