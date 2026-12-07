using Dapper;
using Inventory.DAL.Database;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Inventory.DAL.Seeding;

public sealed class DemoDataSeeder(
    IDbConnectionFactory connectionFactory,
    IOptions<DemoDataOptions> options,
    ILogger<DemoDataSeeder> logger) : IDemoDataSeeder
{
    private const string DemoDescription = "DEMO DATA - replace before production use.";
    private const long SeedLockId = 762394120149;
    private readonly DemoDataOptions _options = options.Value;

    public async Task SeedAsync(bool isDevelopment, CancellationToken cancellationToken = default)
    {
        if (!isDevelopment || !_options.Enabled)
            return;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            "SELECT pg_advisory_xact_lock(@LockId);",
            new { LockId = SeedLockId },
            transaction,
            cancellationToken: cancellationToken));

        var alreadySeeded = await connection.ExecuteScalarAsync<bool>(new CommandDefinition("""
            SELECT EXISTS (
                SELECT 1
                FROM inventory.company
                WHERE code = 'DEMO-CIGARETTE'
            );
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));

        if (alreadySeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogInformation("Demo seed skipped because the demo company is already present.");
            return;
        }

        try
        {
            await SeedAllAsync(connection, transaction, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("Development demo data was seeded for {CompanyName}.", _options.CompanyName);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task SeedAllAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        CancellationToken cancellationToken)
    {
        var companyId = await connection.QuerySingleAsync<long>(new CommandDefinition("""
            INSERT INTO inventory.company
                (code, name, description, address, phone_number, email, currency, tax_configuration)
            VALUES
                ('DEMO-CIGARETTE', @CompanyName, @Description, 'Demo address - replace with business address',
                 '0000000000', 'demo@example.invalid', 'INR',
                 '{"configured":false,"note":"Set your applicable tax and cess rates before use."}'::jsonb)
            RETURNING id;
            """,
            new { CompanyName = _options.CompanyName, Description = DemoDescription },
            transaction,
            cancellationToken: cancellationToken));

        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.branch
                (code, name, description, company_id, address, phone_number, email)
            VALUES
                ('DEMO-HO', 'Demo Head Office', @Description, @CompanyId,
                 'Demo address - replace with business address', '0000000000', 'demo@example.invalid')
            ON CONFLICT (code) DO NOTHING;
            """,
            new { CompanyId = companyId, Description = DemoDescription },
            cancellationToken);
        var branchId = await QueryIdByCodeAsync(connection, transaction, "branch", "DEMO-HO", cancellationToken);

        var categoryId = await SeedMasterAsync(connection, transaction, "category",
            "DEMO-CIGARETTES", "Cigarettes", "Demo product category.", null, cancellationToken);
        var accessoryCategoryId = await SeedMasterAsync(connection, transaction, "category",
            "DEMO-ACCESSORIES", "Smoking Accessories", "Demo accessories category.", null, cancellationToken);
        var subCategoryId = await SeedMasterAsync(connection, transaction, "sub_category",
            "DEMO-FILTER", "Filter Cigarettes", DemoDescription, null, cancellationToken);
        var groupId = await SeedMasterAsync(connection, transaction, "product_group",
            "DEMO-PACKS", "Retail Packs", DemoDescription, null, cancellationToken);
        var brandId = await SeedMasterAsync(connection, transaction, "brand",
            "DEMO-HOUSE", "Demo House Brand", "Fictional brand for sample records.", null, cancellationToken);
        var packUnitId = await SeedMasterAsync(connection, transaction, "unit",
            "DEMO-PACK", "Pack", DemoDescription, null, cancellationToken);
        var cartonUnitId = await SeedMasterAsync(connection, transaction, "unit",
            "DEMO-CARTON", "Carton", DemoDescription, null, cancellationToken);
        var eachUnitId = await SeedMasterAsync(connection, transaction, "unit",
            "DEMO-EACH", "Each", DemoDescription, null, cancellationToken);

        var products = new[]
        {
            new DemoProduct("DEMO-CIG-10", "Demo Filter Cigarette Pack 10s", "DEMO-BAR-1001", 100m, 150m, 20m),
            new DemoProduct("DEMO-CIG-20", "Demo Filter Cigarette Pack 20s", "DEMO-BAR-1002", 180m, 260m, 10m),
            new DemoProduct("DEMO-LIGHTER", "Demo Pocket Lighter", "DEMO-BAR-2001", 25m, 40m, 15m)
        };
        var productIds = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var product in products)
        {
            var productCategoryId = product.Code == "DEMO-LIGHTER" ? accessoryCategoryId : categoryId;
            var productExtraData = new
            {
                categoryId = productCategoryId,
                subCategoryId = product.Code == "DEMO-LIGHTER" ? (long?)null : subCategoryId,
                brandId,
                productGroupId = groupId,
                unitId = product.Code == "DEMO-LIGHTER" ? eachUnitId : packUnitId,
                demoData = true
            };
            var productId = await SeedMasterAsync(connection, transaction, "product",
                product.Code, product.Name, DemoDescription, productExtraData, cancellationToken);
            await ExecuteAsync(connection, transaction, """
                UPDATE inventory.product
                SET barcode = @Barcode,
                    purchase_price = @PurchasePrice,
                    selling_price = @SellingPrice,
                    wholesale_price = @SellingPrice,
                    retail_price = @SellingPrice,
                    minimum_stock = @MinimumStock,
                    reorder_level = @MinimumStock,
                    extra_data = CAST(@ExtraData AS jsonb)
                WHERE id = @ProductId;
                """,
                new
                {
                    product.Barcode,
                    product.PurchasePrice,
                    product.SellingPrice,
                    product.MinimumStock,
                    ProductId = productId,
                    ExtraData = System.Text.Json.JsonSerializer.Serialize(productExtraData)
                },
                cancellationToken);
            productIds.Add(product.Code, productId);
        }

        var warehouseId = await SeedMasterAsync(connection, transaction, "warehouse",
            "DEMO-MAIN-WH", "Demo Main Warehouse", DemoDescription, new { branchId }, cancellationToken);
        var returnsWarehouseId = await SeedMasterAsync(connection, transaction, "warehouse",
            "DEMO-RET-WH", "Demo Returns Area", DemoDescription, new { branchId, purpose = "returns" }, cancellationToken);
        var locationId = await SeedMasterAsync(connection, transaction, "location",
            "DEMO-FLOOR-1", "Demo Storage Floor 1", DemoDescription, new { warehouseId }, cancellationToken);
        var rackId = await SeedMasterAsync(connection, transaction, "rack",
            "DEMO-RACK-A", "Demo Rack A", DemoDescription, new { locationId }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "bin",
            "DEMO-BIN-A01", "Demo Bin A01", DemoDescription, new { rackId }, cancellationToken);

        await SeedMasterAsync(connection, transaction, "unit_conversion",
            "DEMO-PACK-CARTON", "10 Packs per Carton", DemoDescription,
            new { fromUnitId = packUnitId, toUnitId = cartonUnitId, factor = 10 }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "unit_conversion",
            "DEMO-EACH-PACK", "10 Each per Pack", DemoDescription,
            new { fromUnitId = eachUnitId, toUnitId = packUnitId, factor = 10 }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "hsn_sac",
            "DEMO-HSN-REVIEW", "Verify tobacco HSN/SAC", "Placeholder only; confirm the correct code before use.", null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "tax",
            "DEMO-TAX-REVIEW", "Tax setup requires review", "No tax rate is configured in demo data.", new { configured = false }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "tax_configuration",
            "DEMO-TAX-CONFIG", "Tax and cess setup review", "Configure applicable tax and cess rates before use.", new { configured = false }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "price_list",
            "DEMO-WHOLESALE", "Demo Wholesale Price List", DemoDescription, new { currency = "INR" }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "price_list",
            "DEMO-RETAIL", "Demo Retail Price List", DemoDescription, new { currency = "INR" }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "discount",
            "DEMO-INTRO", "Demo Introductory Discount", "Illustrative only; not applied automatically.", new { percent = 0, demoData = true }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "stock_category",
            "DEMO-SELLABLE", "Sellable Stock", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "stock_category",
            "DEMO-DAMAGED", "Damaged Stock", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "stock_type",
            "DEMO-INWARD", "Stock Inward", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "stock_type",
            "DEMO-OUTWARD", "Stock Outward", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "country",
            "DEMO-IN", "India - demo", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "state",
            "DEMO-TN", "Tamil Nadu - demo", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "city",
            "DEMO-CITY", "Demo City", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "currency",
            "DEMO-INR", "Indian Rupee (INR)", DemoDescription, new { symbol = "₹" }, cancellationToken);
        await SeedMasterAsync(connection, transaction, "payment_mode",
            "DEMO-CASH", "Cash", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "payment_mode",
            "DEMO-UPI", "UPI - demo", DemoDescription, null, cancellationToken);
        await SeedMasterAsync(connection, transaction, "payment_mode",
            "DEMO-BANK", "Bank Transfer - demo", DemoDescription, null, cancellationToken);
        foreach (var (code, name) in new[]
                 {
                     ("DEMO-DOC-PO", "PurchaseOrder"),
                     ("DEMO-DOC-GRN", "GoodsReceiptNote"),
                     ("DEMO-DOC-PI", "PurchaseInvoice"),
                     ("DEMO-DOC-PR", "PurchaseReturn"),
                     ("DEMO-DOC-SO", "SalesOrder"),
                     ("DEMO-DOC-SI", "SalesInvoice"),
                     ("DEMO-DOC-SR", "SalesReturn"),
                     ("DEMO-DOC-ST", "StockTransfer"),
                     ("DEMO-DOC-OS", "OpeningStock"),
                     ("DEMO-DOC-SA", "StockAdjustment")
                 })
        {
            await SeedMasterAsync(connection, transaction, "document_type",
                code, name, DemoDescription, new { demoData = true }, cancellationToken);
        }

        var supplierId = await SeedPartyAsync(connection, transaction, "supplier",
            "DEMO-SUP-001", "Demo Tobacco Supply Co.", "9000000001", cancellationToken);
        await SeedPartyAsync(connection, transaction, "supplier",
            "DEMO-SUP-002", "Demo Packaging Supplier", "9000000002", cancellationToken);
        var customerId = await SeedPartyAsync(connection, transaction, "customer",
            "DEMO-CUS-001", "Demo Corner Retailer", "9000000003", cancellationToken);
        await SeedPartyAsync(connection, transaction, "customer",
            "DEMO-CUS-002", "Demo Neighbourhood Store", "9000000004", cancellationToken);

        var expenseCategoryId = await SeedExpenseCategoryAsync(connection, transaction, cancellationToken);
        await SeedRoleAndPermissionsAsync(connection, transaction, cancellationToken);
        await SeedExpenseAsync(connection, transaction, expenseCategoryId, branchId, cancellationToken);

        await SeedTransactionsAsync(
            connection,
            transaction,
            branchId,
            warehouseId,
            returnsWarehouseId,
            supplierId,
            customerId,
            productIds["DEMO-CIG-10"],
            productIds["DEMO-CIG-20"],
            cancellationToken);
    }

    private static async Task<long> SeedMasterAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        string table,
        string code,
        string name,
        string description,
        object? extraData,
        CancellationToken cancellationToken)
    {
        await ExecuteAsync(connection, transaction, $"""
            INSERT INTO inventory.{table} (code, name, description, extra_data)
            VALUES (@Code, @Name, @Description, CAST(@ExtraData AS jsonb))
            ON CONFLICT (code) DO NOTHING;
            """,
            new
            {
                Code = code,
                Name = name,
                Description = description,
                ExtraData = System.Text.Json.JsonSerializer.Serialize(extraData ?? new { demoData = true })
            },
            cancellationToken);

        return await QueryIdByCodeAsync(connection, transaction, table, code, cancellationToken);
    }

    private static async Task<long> QueryIdByCodeAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        string table,
        string code,
        CancellationToken cancellationToken) =>
        await connection.QuerySingleAsync<long>(new CommandDefinition(
            $"SELECT id FROM inventory.{table} WHERE code = @Code;",
            new { Code = code },
            transaction,
            cancellationToken: cancellationToken));

    private static async Task<long> SeedPartyAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        string table,
        string code,
        string name,
        string phone,
        CancellationToken cancellationToken)
    {
        await ExecuteAsync(connection, transaction, $"""
            INSERT INTO inventory.{table}
                (code, name, mobile_number, email, address, tax_number, gstin,
                 credit_limit, opening_balance, payment_terms, is_active, extra_data)
            SELECT
                @Code, @Name, @Phone, 'demo@example.invalid', @Address, NULL, NULL,
                0, 0, 'Demo only', TRUE, CAST(@ExtraData AS jsonb)
            WHERE NOT EXISTS (
                SELECT 1 FROM inventory.{table} WHERE code = @Code
            );
            """,
            new
            {
                Code = code,
                Name = name,
                Phone = phone,
                Address = DemoDescription,
                ExtraData = "{\"demoData\":true}"
            },
            cancellationToken);
        return await QueryIdByCodeAsync(connection, transaction, table, code, cancellationToken);
    }

    private static async Task<long> SeedExpenseCategoryAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        CancellationToken cancellationToken)
    {
        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.expense_category (code, name, description, extra_data)
            VALUES ('DEMO-EXP-OPS', 'Demo Operations', @Description, '{"demoData":true}'::jsonb)
            ON CONFLICT (code) DO NOTHING;
            """,
            new { Description = DemoDescription },
            cancellationToken);
        return await connection.QuerySingleAsync<long>(new CommandDefinition(
            "SELECT id FROM inventory.expense_category WHERE code = 'DEMO-EXP-OPS';",
            transaction: transaction,
            cancellationToken: cancellationToken));
    }

    private static async Task<long> SeedRoleAndPermissionsAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        CancellationToken cancellationToken)
    {
        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.role (code, name, description, extra_data)
            VALUES ('DEMO-ADMIN', 'Demo Administrator', @Description, '{"demoData":true}'::jsonb)
            ON CONFLICT (code) DO NOTHING;
            """,
            new { Description = DemoDescription },
            cancellationToken);
        var roleId = await connection.QuerySingleAsync<long>(new CommandDefinition(
            "SELECT id FROM inventory.role WHERE code = 'DEMO-ADMIN';",
            transaction: transaction,
            cancellationToken: cancellationToken));

        var permissions = new[]
        {
            ("DEMO-MASTERS-READ", "View demo masters", "Masters", "Read"),
            ("DEMO-SALES-READ", "View demo sales", "Sales", "Read"),
            ("DEMO-PURCHASE-READ", "View demo purchases", "Purchase", "Read"),
            ("DEMO-INVENTORY-READ", "View demo inventory", "Inventory", "Read"),
            ("DEMO-ACCOUNTS-READ", "View demo accounts", "Accounts", "Read")
        };
        foreach (var (code, name, module, action) in permissions)
        {
            await ExecuteAsync(connection, transaction, """
                INSERT INTO inventory.permission (code, name, module, action)
                VALUES (@Code, @Name, @Module, @Action)
                ON CONFLICT (code) DO NOTHING;
                """,
                new { Code = code, Name = name, Module = module, Action = action },
                cancellationToken);
            await ExecuteAsync(connection, transaction, """
                INSERT INTO inventory.role_permission (role_id, permission_id)
                SELECT @RoleId, id FROM inventory.permission WHERE code = @Code
                ON CONFLICT (role_id, permission_id) DO NOTHING;
                """,
                new { RoleId = roleId, Code = code },
                cancellationToken);
        }

        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.app_user_role (user_id, role_id)
            SELECT id, @RoleId
            FROM inventory.app_user
            WHERE is_active
            ORDER BY id
            LIMIT 1
            ON CONFLICT (user_id, role_id) DO NOTHING;
            """,
            new { RoleId = roleId },
            cancellationToken);
        return roleId;
    }

    private static async Task SeedExpenseAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        long categoryId,
        long branchId,
        CancellationToken cancellationToken) =>
        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.expense
                (expense_number, expense_date, category_id, branch_id, description,
                 amount, payment_mode, reference_number, status)
            VALUES
                ('DEMO-EXP-0001', CURRENT_DATE - 1, @CategoryId, @BranchId,
                 'Demo local delivery expense', 250.00, 'Cash', 'DEMO-EXP-REF-01', 'Posted')
            ON CONFLICT (expense_number) DO NOTHING;
            """,
            new { CategoryId = categoryId, BranchId = branchId },
            cancellationToken);

    private static async Task SeedTransactionsAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        long branchId,
        long warehouseId,
        long returnsWarehouseId,
        long supplierId,
        long customerId,
        long productId,
        long secondProductId,
        CancellationToken cancellationToken)
    {
        var purchaseOrderId = await connection.QuerySingleAsync<long>(new CommandDefinition("""
            INSERT INTO inventory.purchase_document
                (document_type, document_number, document_date, supplier_id, branch_id, warehouse_id,
                 status, subtotal, discount_amount, tax_amount, additional_charges, grand_total,
                 paid_amount, balance_amount, notes, is_posted)
            VALUES
                ('PurchaseOrder', 'DEMO-PO-0001', CURRENT_DATE - 4, @SupplierId, @BranchId, @WarehouseId,
                 'Approved', 10000, 0, 0, 0, 10000, 0, 10000,
                 'DEMO DATA - illustrative purchase order.', FALSE)
            RETURNING id;
            """,
            new { SupplierId = supplierId, BranchId = branchId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.purchase_document_detail
                (document_id, line_number, product_id, warehouse_id, ordered_quantity, received_quantity,
                 invoiced_quantity, unit_price, discount_percent, tax_percent, line_amount,
                 accepted_quantity, rejected_quantity)
            VALUES (@PurchaseOrderId, 1, @ProductId, @WarehouseId, 100, 100, 100, 100, 0, 0, 10000, 100, 0);
            """,
            new { PurchaseOrderId = purchaseOrderId, ProductId = productId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));

        var purchaseId = await connection.QuerySingleAsync<long>(new CommandDefinition("""
            INSERT INTO inventory.purchase_document
                (document_type, document_number, document_date, supplier_id, reference_document_id, branch_id, warehouse_id,
                 status, subtotal, discount_amount, tax_amount, additional_charges, grand_total,
                 paid_amount, balance_amount, notes, is_posted, posted_date, supplier_invoice_number)
            VALUES
                ('PurchaseInvoice', 'DEMO-PI-0001', CURRENT_DATE - 3, @SupplierId, @PurchaseOrderId, @BranchId, @WarehouseId,
                 'Posted', 10000, 0, 0, 0, 10000, 5000, 5000,
                 'DEMO DATA - illustrative purchase only; no tax rate applied.', TRUE, now(), 'DEMO-SUP-INV-01')
            ON CONFLICT (document_type, document_number) DO NOTHING
            RETURNING id;
            """,
            new { SupplierId = supplierId, PurchaseOrderId = purchaseOrderId, BranchId = branchId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));

        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.purchase_document_detail
                (document_id, line_number, product_id, warehouse_id, ordered_quantity, received_quantity,
                 invoiced_quantity, unit_price, discount_percent, tax_percent, line_amount,
                 accepted_quantity, rejected_quantity)
            VALUES (@PurchaseId, 1, @ProductId, @WarehouseId, 100, 100, 100, 100, 0, 0, 10000, 100, 0)
            ON CONFLICT DO NOTHING;
            """,
            new { PurchaseId = purchaseId, ProductId = productId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.purchase_document_post (document_id, posting_key)
            VALUES (@PurchaseId, 'DEMO-SEED')
            ON CONFLICT (document_id, posting_key) DO NOTHING;
            """,
            new { PurchaseId = purchaseId },
            transaction,
            cancellationToken: cancellationToken));

        var salesOrderId = await connection.QuerySingleAsync<long>(new CommandDefinition("""
            INSERT INTO inventory.sales_document
                (document_type, document_number, document_date, customer_id, branch_id, warehouse_id,
                 status, subtotal, discount_amount, tax_amount, additional_charges, grand_total,
                 received_amount, balance_amount, notes, is_posted)
            VALUES
                ('SalesOrder', 'DEMO-SO-0001', CURRENT_DATE - 1, @CustomerId, @BranchId, @WarehouseId,
                 'Confirmed', 300, 0, 0, 0, 300, 0, 300,
                 'DEMO DATA - illustrative sales order.', FALSE)
            RETURNING id;
            """,
            new { CustomerId = customerId, BranchId = branchId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.sales_document_detail
                (document_id, line_number, product_id, warehouse_id, ordered_quantity, delivered_quantity,
                 invoiced_quantity, returned_quantity, unit_price, discount_percent, tax_percent, line_amount)
            VALUES (@SalesOrderId, 1, @ProductId, @WarehouseId, 2, 0, 0, 0, 150, 0, 0, 300);
            """,
            new { SalesOrderId = salesOrderId, ProductId = productId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));

        var salesId = await connection.QuerySingleAsync<long>(new CommandDefinition("""
            INSERT INTO inventory.sales_document
                (document_type, document_number, document_date, customer_id, reference_document_id, branch_id, warehouse_id,
                 status, subtotal, discount_amount, tax_amount, additional_charges, grand_total,
                 received_amount, balance_amount, payment_mode, notes, is_posted, posted_date)
            VALUES
                ('SalesInvoice', 'DEMO-SI-0001', CURRENT_DATE, @CustomerId, @SalesOrderId, @BranchId, @WarehouseId,
                 'Posted', 13500, 0, 0, 0, 13500, 5000, 8500, 'Cash',
                 'DEMO DATA - illustrative sale only; no tax rate applied.', TRUE, now())
            ON CONFLICT (document_type, document_number) DO NOTHING
            RETURNING id;
            """,
            new { CustomerId = customerId, SalesOrderId = salesOrderId, BranchId = branchId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.sales_document_detail
                (document_id, line_number, product_id, warehouse_id, ordered_quantity, delivered_quantity,
                 invoiced_quantity, returned_quantity, unit_price, discount_percent, tax_percent, line_amount)
            VALUES (@SalesId, 1, @ProductId, @WarehouseId, 90, 90, 90, 0, 150, 0, 0, 13500)
            ON CONFLICT DO NOTHING;
            """,
            new { SalesId = salesId, ProductId = productId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.sales_document_post (document_id, posting_key)
            VALUES (@SalesId, 'DEMO-SEED')
            ON CONFLICT (document_id, posting_key) DO NOTHING;
            """,
            new { SalesId = salesId },
            transaction,
            cancellationToken: cancellationToken));

        var movementId = await connection.QuerySingleAsync<long>(new CommandDefinition("""
            INSERT INTO inventory.inventory_movement
                (document_number, movement_type, movement_date, destination_warehouse_id,
                 branch_id, status, notes, is_posted)
            VALUES
                ('DEMO-GRN-0001', 'StockInward', CURRENT_DATE - 3, @WarehouseId,
                 @BranchId, 'Posted', 'DEMO DATA - receipt against DEMO-PI-0001.', TRUE)
            RETURNING id;
            """,
            new { WarehouseId = warehouseId, BranchId = branchId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.inventory_movement_detail
                (document_id, line_number, product_id, warehouse_id, quantity, unit_cost)
            VALUES (@MovementId, 1, @ProductId, @WarehouseId, 100, 100);
            """,
            new { MovementId = movementId, ProductId = productId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));

        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.stock_post (reference_type, reference_id, posting_key)
            VALUES ('GRN', @MovementId, 'DEMO-SEED')
            ON CONFLICT (reference_type, reference_id, posting_key) DO NOTHING;
            """,
            new { MovementId = movementId },
            cancellationToken);
        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.stock_post (reference_type, reference_id, posting_key)
            VALUES ('SalesDelivery', @SalesId, 'DEMO-SEED')
            ON CONFLICT (reference_type, reference_id, posting_key) DO NOTHING;
            """,
            new { SalesId = salesId },
            cancellationToken);
        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.stock_ledger
                (product_id, warehouse_id, movement_type, quantity, unit_cost, reference_type, reference_id)
            VALUES
                (@ProductId, @WarehouseId, 'Inward', 100, 100, 'GRN', @MovementId),
                (@ProductId, @WarehouseId, 'Outward', -90, 100, 'SalesDelivery', @SalesId);
            """,
            new { MovementId = movementId, SalesId = salesId, ProductId = productId, WarehouseId = warehouseId },
            cancellationToken);
        await ExecuteAsync(connection, transaction, """
            INSERT INTO inventory.stock_balance
                (product_id, warehouse_id, branch_id, quantity, weighted_average_cost)
            VALUES (@ProductId, @WarehouseId, @BranchId, 10, 100);
            """,
            new { ProductId = productId, WarehouseId = warehouseId, BranchId = branchId },
            cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.product_reorder_level
                (product_id, warehouse_id, minimum_quantity, reorder_quantity, maximum_quantity)
            VALUES (@ProductId, @WarehouseId, 20, 50, 200),
                   (@SecondProductId, @WarehouseId, 10, 30, 100)
            ON CONFLICT (product_id, warehouse_id) DO NOTHING;
            """,
            new { ProductId = productId, SecondProductId = secondProductId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.stock_reservation
                (product_id, warehouse_id, quantity, reference_type, reference_id, status)
            VALUES (@ProductId, @WarehouseId, 2, 'SalesOrder', @SalesOrderId, 'Reserved')
            ON CONFLICT (reference_type, reference_id, product_id, warehouse_id) DO NOTHING;
            """,
            new { ProductId = productId, WarehouseId = warehouseId, SalesOrderId = salesOrderId },
            transaction,
            cancellationToken: cancellationToken));

        var verificationMovementId = await connection.QuerySingleAsync<long>(new CommandDefinition("""
            INSERT INTO inventory.inventory_movement
                (document_number, movement_type, movement_date, source_warehouse_id,
                 branch_id, status, notes, is_posted)
            VALUES
                ('DEMO-STOCK-CHECK-0001', 'StockReconciliation', CURRENT_DATE - 1, @WarehouseId,
                 @BranchId, 'Posted', 'DEMO DATA - illustrative physical stock check.', TRUE)
            RETURNING id;
            """,
            new { WarehouseId = warehouseId, BranchId = branchId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.inventory_movement_detail
                (document_id, line_number, product_id, warehouse_id, quantity, unit_cost)
            VALUES (@MovementId, 1, @ProductId, @WarehouseId, 0, 100);
            """,
            new { MovementId = verificationMovementId, ProductId = productId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.stock_reconciliation
                (movement_id, product_id, warehouse_id, book_quantity, physical_quantity, difference_quantity)
            VALUES (@MovementId, @ProductId, @WarehouseId, 10, 10, 0);
            """,
            new { MovementId = verificationMovementId, ProductId = productId, WarehouseId = warehouseId },
            transaction,
            cancellationToken: cancellationToken));

        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.customer_ledger
                (customer_id, document_id, entry_type, debit_amount, credit_amount, description, entry_date)
            VALUES
                (@CustomerId, @SalesId, 'Invoice', 13500, 0, 'DEMO DATA - sample sales invoice', now()),
                (@CustomerId, @SalesId, 'Payment', 0, 5000, 'DEMO DATA - sample customer receipt', now());
            """,
            new { CustomerId = customerId, SalesId = salesId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.supplier_ledger
                (supplier_id, document_id, entry_type, debit_amount, credit_amount, description, entry_date)
            VALUES
                (@SupplierId, @PurchaseId, 'Invoice', 0, 10000, 'DEMO DATA - sample purchase invoice', now()),
                (@SupplierId, @PurchaseId, 'Payment', 5000, 0, 'DEMO DATA - sample supplier payment', now());
            """,
            new { SupplierId = supplierId, PurchaseId = purchaseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.payment
                (payment_number, party_type, party_id, document_id, payment_date,
                 payment_mode, transaction_reference, amount, remarks, status)
            VALUES
                ('DEMO-REC-0001', 'Customer', @CustomerId, @SalesId, CURRENT_DATE, 'Cash',
                 'DEMO-RECEIPT-01', 5000, 'DEMO DATA - sample customer receipt', 'Posted'),
                ('DEMO-PAY-0001', 'Supplier', @SupplierId, @PurchaseId, CURRENT_DATE, 'Bank Transfer',
                 'DEMO-PAYMENT-01', 5000, 'DEMO DATA - sample supplier payment', 'Posted');
            """,
            new { CustomerId = customerId, SalesId = salesId, SupplierId = supplierId, PurchaseId = purchaseId },
            transaction,
            cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.notification
                (title, message, notification_type, reference_type, reference_id, is_read)
            VALUES
                ('Demo data loaded', 'Replace DEMO records and configure applicable taxes before live use.',
                 'Info', 'DemoSeed', @SalesId, FALSE);
            """,
            new { SalesId = salesId },
            transaction,
            cancellationToken: cancellationToken));

        await connection.ExecuteAsync(new CommandDefinition("""
            INSERT INTO inventory.stock_balance
                (product_id, warehouse_id, branch_id, quantity, weighted_average_cost)
            VALUES (@SecondProductId, @ReturnsWarehouseId, @BranchId, 0, 180)
            ON CONFLICT (product_id, warehouse_id) DO NOTHING;
            """,
            new { SecondProductId = secondProductId, ReturnsWarehouseId = returnsWarehouseId, BranchId = branchId },
            transaction,
            cancellationToken: cancellationToken));

    }

    private static Task<int> ExecuteAsync(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        string sql,
        object? parameters,
        CancellationToken cancellationToken) =>
        connection.ExecuteAsync(new CommandDefinition(
            sql,
            parameters,
            transaction,
            cancellationToken: cancellationToken));

    private sealed record DemoProduct(
        string Code,
        string Name,
        string Barcode,
        decimal PurchasePrice,
        decimal SellingPrice,
        decimal MinimumStock);
}
