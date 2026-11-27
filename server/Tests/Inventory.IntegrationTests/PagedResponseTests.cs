using Inventory.Core.Pagination;

namespace Inventory.IntegrationTests;

public sealed class PagedResponseTests
{
    [Fact]
    public void TotalPages_IsCeilingOfCountDividedByPageSize()
    {
        var response = new PagedResponse<string>
        {
            Items = Array.Empty<string>(),
            TotalCount = 41,
            PageNumber = 1,
            PageSize = 20
        };

        Assert.Equal(3, response.TotalPages);
    }
}
