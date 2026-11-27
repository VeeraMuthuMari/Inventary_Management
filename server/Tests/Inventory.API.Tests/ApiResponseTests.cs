using Inventory.Core.Responses;

namespace Inventory.API.Tests;

public sealed class ApiResponseTests
{
    [Fact]
    public void Ok_ProducesSuccessfulResponseWithData()
    {
        var response = ApiResponse<int>.Ok(42, "Created", 201);

        Assert.True(response.Success);
        Assert.Equal(201, response.StatusCode);
        Assert.Equal(42, response.Data);
        Assert.Empty(response.Errors);
    }

    [Fact]
    public void Failure_PreservesErrorsAndStatusCode()
    {
        var response = ApiResponse<object>.Failure("Invalid request", ["Name is required"], 422);

        Assert.False(response.Success);
        Assert.Equal(422, response.StatusCode);
        Assert.Contains("Name is required", response.Errors);
    }
}
