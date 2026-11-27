using System.Data;
using System.Text.Json;
using Dapper;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Database;
using Inventory.DAL.Interfaces;

namespace Inventory.DAL.Repositories;

public sealed class MasterRepository : IMasterRepository
{
    private static readonly IReadOnlyDictionary<string, string> Tables =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["category"] = "category",
            ["sub-category"] = "sub_category",
            ["product"] = "product",
            ["product-group"] = "product_group",
            ["brand"] = "brand",
            ["unit"] = "unit",
            ["unit-conversion"] = "unit_conversion",
            ["hsn-sac"] = "hsn_sac",
            ["tax"] = "tax",
            ["price-list"] = "price_list",
            ["discount"] = "discount",
            ["warehouse"] = "warehouse",
            ["location"] = "location",
            ["rack"] = "rack",
            ["bin"] = "bin",
            ["stock-category"] = "stock_category",
            ["stock-type"] = "stock_type",
            ["country"] = "country",
            ["state"] = "state",
            ["city"] = "city",
            ["currency"] = "currency",
            ["payment-mode"] = "payment_mode",
            ["tax-configuration"] = "tax_configuration",
            ["document-type"] = "document_type"
        };

    private readonly IDbConnectionFactory _connectionFactory;

    public MasterRepository(IDbConnectionFactory connectionFactory) =>
        _connectionFactory = connectionFactory;

    private static string ResolveTable(string masterKey)
    {
        if (!Tables.TryGetValue(masterKey, out var table))
            throw new ArgumentException("Unknown master type.", nameof(masterKey));
        return table;
    }

    public async Task<PagedResponse<MasterDto>> GetPagedAsync(
        string masterKey,
        PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        var table = ResolveTable(masterKey);
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : $"%{request.Search.Trim()}%";
        var sortColumn = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "code" => "code",
            "name" => "name",
            "isactive" or "is_active" => "is_active",
            "createddate" or "created_date" => "created_date",
            _ => "id"
        };
        var sortDirection = request.SortDirection.Equals("DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
        var offset = (request.PageNumber - 1) * request.PageSize;

        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var dbConnection = (IDbConnection)connection;

        var countSql = $"""
            SELECT COUNT(*)
            FROM inventory.{table}
            WHERE (@search IS NULL OR code ILIKE @search OR name ILIKE @search);
            """;
        var total = await dbConnection.ExecuteScalarAsync<long>(
            new CommandDefinition(countSql, new { search }, cancellationToken: cancellationToken));

        var listSql = $"""
            SELECT id, code, name, description,
                   extra_data::text AS extra_data,
                   created_date AS createddate,
                   updated_date AS updateddate,
                   is_active AS isactive
            FROM inventory.{table}
            WHERE (@search IS NULL OR code ILIKE @search OR name ILIKE @search)
            ORDER BY {sortColumn} {sortDirection}, id DESC
            LIMIT @pageSize OFFSET @offset;
            """;
        var rows = await dbConnection.QueryAsync<MasterRow>(
            new CommandDefinition(
                listSql,
                new { search, pageSize = request.PageSize, offset },
                cancellationToken: cancellationToken));

        return new PagedResponse<MasterDto>
        {
            Items = rows.Select(Map).ToArray(),
            TotalCount = total,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<MasterDto?> GetByIdAsync(
        string masterKey,
        long id,
        CancellationToken cancellationToken = default)
    {
        var table = ResolveTable(masterKey);
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var dbConnection = (IDbConnection)connection;
        var sql = $"""
            SELECT id, code, name, description,
                   extra_data::text AS extra_data,
                   created_date AS createddate,
                   updated_date AS updateddate,
                   is_active AS isactive
            FROM inventory.{table}
            WHERE id = @id;
            """;
        var row = await dbConnection.QueryFirstOrDefaultAsync<MasterRow>(
            new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
        return row is null ? null : Map(row);
    }

    public async Task<long> CreateAsync(
        string masterKey,
        MasterRequest request,
        long? userId,
        CancellationToken cancellationToken = default)
    {
        var table = ResolveTable(masterKey);
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var dbConnection = (IDbConnection)connection;
        var extraData = JsonSerializer.Serialize(request.ExtraData);
        var sql = $"""
            INSERT INTO inventory.{table}
                (code, name, description, extra_data, created_by, created_date, is_active)
            VALUES
                (@code, @name, @description, CAST(@extraData AS jsonb), @userId, timezone('utc', now()), @isActive)
            RETURNING id;
            """;
        return await dbConnection.ExecuteScalarAsync<long>(
            new CommandDefinition(
                sql,
                new
                {
                    code = request.Code.Trim(),
                    name = request.Name.Trim(),
                    description = request.Description,
                    extraData,
                    userId,
                    isActive = request.IsActive
                },
                cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateAsync(
        string masterKey,
        long id,
        MasterRequest request,
        long? userId,
        CancellationToken cancellationToken = default)
    {
        var table = ResolveTable(masterKey);
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var dbConnection = (IDbConnection)connection;
        var extraData = JsonSerializer.Serialize(request.ExtraData);
        var sql = $"""
            UPDATE inventory.{table}
            SET code = @code,
                name = @name,
                description = @description,
                extra_data = CAST(@extraData AS jsonb),
                updated_by = @userId,
                updated_date = timezone('utc', now()),
                is_active = @isActive
            WHERE id = @id;
            """;
        var affected = await dbConnection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    id,
                    code = request.Code.Trim(),
                    name = request.Name.Trim(),
                    description = request.Description,
                    extraData,
                    userId,
                    isActive = request.IsActive
                },
                cancellationToken: cancellationToken));
        return affected == 1;
    }

    public async Task<bool> DeleteAsync(
        string masterKey,
        long id,
        CancellationToken cancellationToken = default)
    {
        var table = ResolveTable(masterKey);
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var dbConnection = (IDbConnection)connection;
        var affected = await dbConnection.ExecuteAsync(
            new CommandDefinition(
                $"UPDATE inventory.{table} SET is_active = FALSE, updated_date = timezone('utc', now()) WHERE id = @id;",
                new { id },
                cancellationToken: cancellationToken));
        return affected == 1;
    }

    private static MasterDto Map(MasterRow row) =>
        new()
        {
            Id = row.Id,
            Code = row.Code,
            Name = row.Name,
            Description = row.Description,
            ExtraData = string.IsNullOrWhiteSpace(row.ExtraData)
                ? new Dictionary<string, object?>()
                : JsonSerializer.Deserialize<Dictionary<string, object?>>(row.ExtraData)
                  ?? new Dictionary<string, object?>(),
            CreatedDate = row.CreatedDate,
            UpdatedDate = row.UpdatedDate,
            IsActive = row.IsActive
        };

    private sealed class MasterRow
    {
        public long Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string? ExtraData { get; init; }
        public DateTimeOffset CreatedDate { get; init; }
        public DateTimeOffset? UpdatedDate { get; init; }
        public bool IsActive { get; init; }
    }
}
