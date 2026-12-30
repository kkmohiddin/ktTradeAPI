using System.ComponentModel.DataAnnotations;
using KtTrading.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace KtTrading.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PurchaseController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPurchaseOrders(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            @"SELECT id, po_number, company_name, invoice_number, po_date, material_name, 
                     quantity_tonnes, price_per_tonne, gst_rate, subtotal, gst_amount, total_amount, 
                     created_at, updated_at, created_by, created_date, modified_by, modified_date, is_active 
              FROM public.tbl_purchase_orders WHERE is_active = true ORDER BY id",
            connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var purchaseOrders = new List<PurchaseOrderResponse>();
        while (await reader.ReadAsync(cancellationToken))
        {
            purchaseOrders.Add(MapToPurchaseOrderResponse(reader));
        }

        return Ok(purchaseOrders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPurchaseOrder(int id, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            @"SELECT id, po_number, company_name, invoice_number, po_date, material_name, 
                     quantity_tonnes, price_per_tonne, gst_rate, subtotal, gst_amount, total_amount, 
                     created_at, updated_at, created_by, created_date, modified_by, modified_date, is_active 
              FROM public.tbl_purchase_orders WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return NotFound();
        }

        return Ok(MapToPurchaseOrderResponse(reader));
    }

    [HttpPost]
    public async Task<IActionResult> CreatePurchaseOrder(
        [FromBody] PurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        var now = DateTime.UtcNow;

        await using var command = new NpgsqlCommand(
            @"INSERT INTO public.tbl_purchase_orders (po_number, company_name, invoice_number, po_date, 
                     material_name, quantity_tonnes, price_per_tonne, gst_rate, created_by, created_date, is_active) 
              VALUES (@poNumber, @companyName, @invoiceNumber, @poDate, @materialName, @quantityTonnes, 
                     @pricePerTonne, @gstRate, @createdBy, @createdDate, @isActive) 
              RETURNING id",
            connection);

        command.Parameters.AddWithValue("@poNumber", request.PoNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@companyName", request.CompanyName);
        command.Parameters.AddWithValue("@invoiceNumber", request.InvoiceNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@poDate", request.PoDate ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@materialName", request.MaterialName ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@quantityTonnes", request.QuantityTonnes ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@pricePerTonne", request.PricePerTonne ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@gstRate", request.GstRate ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@createdBy", request.CreatedBy ?? "System");
        command.Parameters.AddWithValue("@createdDate", now);
        command.Parameters.AddWithValue("@isActive", true);

        var id = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)
            ?? throw new InvalidOperationException("The inserted purchase order did not return an ID."));

        return CreatedAtAction(nameof(GetPurchaseOrder), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePurchaseOrder(
        int id,
        [FromBody] PurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        var now = DateTime.UtcNow;

        await using var command = new NpgsqlCommand(
            @"UPDATE public.tbl_purchase_orders SET 
                po_number = @poNumber,
                company_name = @companyName,
                invoice_number = @invoiceNumber,
                po_date = @poDate,
                material_name = @materialName,
                quantity_tonnes = @quantityTonnes,
                price_per_tonne = @pricePerTonne,
                gst_rate = @gstRate,
                modified_by = @modifiedBy,
                modified_date = @modifiedDate,
                is_active = @isActive
              WHERE id = @id",
            connection);

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@poNumber", request.PoNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@companyName", request.CompanyName);
        command.Parameters.AddWithValue("@invoiceNumber", request.InvoiceNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@poDate", request.PoDate ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@materialName", request.MaterialName ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@quantityTonnes", request.QuantityTonnes ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@pricePerTonne", request.PricePerTonne ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@gstRate", request.GstRate ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@modifiedBy", request.ModifiedBy ?? "System");
        command.Parameters.AddWithValue("@modifiedDate", now);
        command.Parameters.AddWithValue("@isActive", request.IsActive);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePurchaseOrder(int id, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            "UPDATE public.tbl_purchase_orders SET is_active = false WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected == 0 ? NotFound() : NoContent();
    }

    private static PurchaseOrderResponse MapToPurchaseOrderResponse(NpgsqlDataReader reader)
    {
        return new PurchaseOrderResponse(
            Id: reader.GetInt32(0),
            PoNumber: reader.IsDBNull(1) ? null : reader.GetString(1),
            CompanyName: reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
            InvoiceNumber: reader.IsDBNull(3) ? null : reader.GetString(3),
            PoDate: reader.IsDBNull(4) ? null : reader.GetDateTime(4),
            MaterialName: reader.IsDBNull(5) ? null : reader.GetString(5),
            QuantityTonnes: reader.IsDBNull(6) ? null : reader.GetDecimal(6),
            PricePerTonne: reader.IsDBNull(7) ? null : reader.GetDecimal(7),
            GstRate: reader.IsDBNull(8) ? null : reader.GetDecimal(8),
            Subtotal: reader.IsDBNull(9) ? null : reader.GetDecimal(9),
            GstAmount: reader.IsDBNull(10) ? null : reader.GetDecimal(10),
            TotalAmount: reader.IsDBNull(11) ? null : reader.GetDecimal(11),
            CreatedAt: reader.IsDBNull(12) ? null : reader.GetDateTime(12),
            UpdatedAt: reader.IsDBNull(13) ? null : reader.GetDateTime(13),
            CreatedBy: reader.IsDBNull(14) ? null : reader.GetString(14),
            CreatedDate: reader.IsDBNull(15) ? null : reader.GetDateTime(15),
            ModifiedBy: reader.IsDBNull(16) ? null : reader.GetString(16),
            ModifiedDate: reader.IsDBNull(17) ? null : reader.GetDateTime(17),
            IsActive: reader.IsDBNull(18) ? false : reader.GetBoolean(18)
        );
    }

    public sealed record PurchaseOrderResponse(
        int Id,
        string? PoNumber,
        string CompanyName,
        string? InvoiceNumber,
        DateTime? PoDate,
        string? MaterialName,
        decimal? QuantityTonnes,
        decimal? PricePerTonne,
        decimal? GstRate,
        decimal? Subtotal,
        decimal? GstAmount,
        decimal? TotalAmount,
        DateTime? CreatedAt,
        DateTime? UpdatedAt,
        string? CreatedBy,
        DateTime? CreatedDate,
        string? ModifiedBy,
        DateTime? ModifiedDate,
        bool IsActive
    );

    public sealed class PurchaseOrderRequest
    {
        [StringLength(100)]
        public string? PoNumber { get; init; }

        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string CompanyName { get; init; } = string.Empty;

        [StringLength(100)]
        public string? InvoiceNumber { get; init; }

        public DateTime? PoDate { get; init; }

        [StringLength(200)]
        public string? MaterialName { get; init; }

        public decimal? QuantityTonnes { get; init; }

        public decimal? PricePerTonne { get; init; }

        public decimal? GstRate { get; init; }

        public decimal? Subtotal { get; init; }

        public decimal? GstAmount { get; init; }

        public decimal? TotalAmount { get; init; }

        [StringLength(100)]
        public string? CreatedBy { get; init; }

        [StringLength(100)]
        public string? ModifiedBy { get; init; }

        public bool IsActive { get; init; } = true;
    }
}
