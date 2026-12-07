using Dapper;
using Inventory.Core.Models;
using Inventory.DAL.Database;
using Inventory.DAL.Interfaces;

namespace Inventory.DAL.Repositories;

public sealed class ErpDashboardRepository(IDatabaseContext databaseContext) : IErpDashboardRepository
{
    public async Task<ErpDashboardDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;

        var totals = await db.QuerySingleAsync<DashboardTotals>(
            new CommandDefinition("""
                SELECT
                    COALESCE((SELECT SUM(grand_total) FROM inventory.sales_document
                              WHERE document_type = 'SalesInvoice' AND is_posted), 0) AS totalsales,
                    COALESCE((SELECT SUM(grand_total) FROM inventory.purchase_document
                              WHERE document_type = 'PurchaseInvoice' AND is_posted), 0) AS totalpurchases,
                    COALESCE((SELECT SUM(quantity * weighted_average_cost)
                              FROM inventory.stock_balance), 0) AS stockvalue,
                    COALESCE((SELECT SUM(grand_total - received_amount)
                              FROM inventory.sales_document
                              WHERE document_type = 'SalesInvoice' AND is_posted), 0) AS customeroutstanding,
                    COALESCE((SELECT SUM(grand_total - paid_amount)
                              FROM inventory.purchase_document
                              WHERE document_type = 'PurchaseInvoice' AND is_posted), 0) AS supplieroutstanding,
                    COALESCE((SELECT SUM(grand_total) FROM inventory.sales_document
                              WHERE document_type = 'SalesInvoice' AND is_posted
                                AND document_date = CURRENT_DATE), 0) AS todaysales,
                    COALESCE((SELECT SUM(grand_total) FROM inventory.purchase_document
                              WHERE document_type = 'PurchaseInvoice' AND is_posted
                                AND document_date = CURRENT_DATE), 0) AS todaypurchases,
                    (SELECT COUNT(*) FROM inventory.product WHERE is_active) AS totalitems,
                    (SELECT COUNT(*) FROM inventory.stock_balance sb
                     JOIN inventory.product_reorder_level rl
                       ON rl.product_id = sb.product_id AND rl.warehouse_id = sb.warehouse_id
                     WHERE sb.quantity <= rl.minimum_quantity) AS lowstockitems,
                    (SELECT COUNT(*) FROM inventory.stock_balance WHERE quantity <= 0) AS outofstockitems;
                """,
                cancellationToken: cancellationToken));

        var monthlySalesRows = await db.QueryAsync<MonthlyAmountDto>(
            new CommandDefinition("""
                SELECT to_char(document_date, 'Mon') AS Month,
                       SUM(grand_total) AS Amount
                FROM inventory.sales_document
                WHERE document_type = 'SalesInvoice' AND is_posted
                  AND document_date >= date_trunc('year', CURRENT_DATE)
                GROUP BY date_trunc('month', document_date), to_char(document_date, 'Mon')
                ORDER BY date_trunc('month', document_date);
                """,
                cancellationToken: cancellationToken));

        var monthlyPurchaseRows = await db.QueryAsync<MonthlyAmountDto>(
            new CommandDefinition("""
                SELECT to_char(document_date, 'Mon') AS Month,
                       SUM(grand_total) AS Amount
                FROM inventory.purchase_document
                WHERE document_type = 'PurchaseInvoice' AND is_posted
                  AND document_date >= date_trunc('year', CURRENT_DATE)
                GROUP BY date_trunc('month', document_date), to_char(document_date, 'Mon')
                ORDER BY date_trunc('month', document_date);
                """,
                cancellationToken: cancellationToken));

        var topSelling = await db.QueryAsync<TopSellingItemDto>(
            new CommandDefinition("""
                SELECT sd.product_id AS ProductId,
                       COALESCE(p.name, 'Item #' || sd.product_id) AS ProductName,
                       SUM(sd.invoiced_quantity) AS Quantity,
                       SUM(sd.line_amount) AS Amount
                FROM inventory.sales_document_detail sd
                JOIN inventory.sales_document s ON s.id = sd.document_id
                LEFT JOIN inventory.product p ON p.id = sd.product_id
                WHERE s.document_type = 'SalesInvoice' AND s.is_posted
                GROUP BY sd.product_id, p.name
                ORDER BY Quantity DESC
                LIMIT 5;
                """,
                cancellationToken: cancellationToken));

        var stockCategories = await db.QueryAsync<StockCategoryDto>(
            new CommandDefinition("""
                SELECT COALESCE(c.name, 'Uncategorized') AS CategoryName,
                       SUM(sb.quantity * sb.weighted_average_cost) AS StockValue
                FROM inventory.stock_balance sb
                JOIN inventory.product p ON p.id = sb.product_id
                LEFT JOIN inventory.category c ON c.id = ((p.extra_data->>'categoryId')::bigint)
                GROUP BY c.name
                ORDER BY StockValue DESC
                LIMIT 10;
                """,
                cancellationToken: cancellationToken));

        var totalSales = totals.TotalSales;
        var totalPurchases = totals.TotalPurchases;
        return new ErpDashboardDto
        {
            TotalSales = totalSales,
            TotalPurchases = totalPurchases,
            StockValue = totals.StockValue,
            NetProfit = totalSales - totalPurchases,
            CustomerOutstanding = totals.CustomerOutstanding,
            SupplierOutstanding = totals.SupplierOutstanding,
            TodaySales = totals.TodaySales,
            TodayPurchases = totals.TodayPurchases,
            TotalItems = totals.TotalItems,
            LowStockItems = totals.LowStockItems,
            OutOfStockItems = totals.OutOfStockItems,
            MonthlySales = monthlySalesRows.ToArray(),
            MonthlyPurchases = monthlyPurchaseRows.ToArray(),
            TopSellingItems = topSelling.ToArray(),
            StockCategories = stockCategories.ToArray()
        };
    }

    private sealed class DashboardTotals
    {
        public decimal TotalSales { get; init; }
        public decimal TotalPurchases { get; init; }
        public decimal StockValue { get; init; }
        public decimal CustomerOutstanding { get; init; }
        public decimal SupplierOutstanding { get; init; }
        public decimal TodaySales { get; init; }
        public decimal TodayPurchases { get; init; }
        public long TotalItems { get; init; }
        public long LowStockItems { get; init; }
        public long OutOfStockItems { get; init; }
    }
}
