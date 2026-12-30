using System.ComponentModel.DataAnnotations;
using KtTrading.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace KtTrading.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CompanyController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCompanies(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            @"SELECT company_id, company_code, company_name, company_address, city, state, country, 
                    pincode, gst_number, pan_number, cin_number, email, contact_number, 
                    alternate_contact_number, website, remarks, created_by, created_date, 
                    modified_by, modified_date, is_active 
             FROM tbl_companies WHERE is_active = true ORDER BY company_id ",
            connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var companies = new List<CompanyResponse>();
        while (await reader.ReadAsync(cancellationToken))
        {
            companies.Add(MapToCompanyResponse(reader));
        }

        return Ok(companies);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCompany(int id, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            @"SELECT company_id, company_code, company_name, company_address, city, state, country, 
                    pincode, gst_number, pan_number, cin_number, email, contact_number, 
                    alternate_contact_number, website, remarks, created_by, created_date, 
                    modified_by, modified_date, is_active 
             FROM tbl_companies WHERE company_id = @id",
            connection);
        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return NotFound();
        }

        return Ok(MapToCompanyResponse(reader));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCompany(
        [FromBody] CompanyRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        var now = DateTime.UtcNow;

        await using var command = new NpgsqlCommand(
            @"INSERT INTO tbl_companies (company_code, company_name, company_address, city, state, country, 
                    pincode, gst_number, pan_number, cin_number, email, contact_number, 
                    alternate_contact_number, website, remarks, created_by, created_date, is_active) 
             VALUES (@companyCode, @companyName, @companyAddress, @city, @state, @country, 
                    @pincode, @gstNumber, @panNumber, @cinNumber, @email, @contactNumber, 
                    @alternateContactNumber, @website, @remarks, @createdBy, @createdDate, @isActive) 
             RETURNING company_id",
            connection);

        command.Parameters.AddWithValue("@companyCode", request.CompanyCode ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@companyName", request.CompanyName);
        command.Parameters.AddWithValue("@companyAddress", request.CompanyAddress ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@city", request.City ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@state", request.State ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@country", request.Country ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@pincode", request.Pincode ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@gstNumber", request.GstNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@panNumber", request.PanNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@cinNumber", request.CinNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@email", request.Email ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@contactNumber", request.ContactNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@alternateContactNumber", request.AlternateContactNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@website", request.Website ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@remarks", request.Remarks ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@createdBy", request.CreatedBy ?? "System");
        command.Parameters.AddWithValue("@createdDate", now);
        command.Parameters.AddWithValue("@isActive", true);

        var id = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)
            ?? throw new InvalidOperationException("The inserted company did not return an ID."));

        return CreatedAtAction(nameof(GetCompany), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCompany(
        int id,
        [FromBody] CompanyRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        var now = DateTime.UtcNow;

        await using var command = new NpgsqlCommand(
            @"UPDATE tbl_companies SET 
                company_code = @companyCode,
                company_name = @companyName,
                company_address = @companyAddress,
                city = @city,
                state = @state,
                country = @country,
                pincode = @pincode,
                gst_number = @gstNumber,
                pan_number = @panNumber,
                cin_number = @cinNumber,
                email = @email,
                contact_number = @contactNumber,
                alternate_contact_number = @alternateContactNumber,
                website = @website,
                remarks = @remarks,
                modified_by = @modifiedBy,
                modified_date = @modifiedDate,
                is_active = @isActive
             WHERE company_id = @id",
            connection);

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@companyCode", request.CompanyCode ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@companyName", request.CompanyName);
        command.Parameters.AddWithValue("@companyAddress", request.CompanyAddress ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@city", request.City ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@state", request.State ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@country", request.Country ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@pincode", request.Pincode ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@gstNumber", request.GstNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@panNumber", request.PanNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@cinNumber", request.CinNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@email", request.Email ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@contactNumber", request.ContactNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@alternateContactNumber", request.AlternateContactNumber ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@website", request.Website ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@remarks", request.Remarks ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@modifiedBy", request.ModifiedBy ?? "System");
        command.Parameters.AddWithValue("@modifiedDate", now);
        command.Parameters.AddWithValue("@isActive", request.IsActive);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCompany(int id, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            DatabaseConnectionFactory.GetConnectionString(configuration));
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            "Update tbl_companies SET is_active = false WHERE company_id = @id",
            connection);
        command.Parameters.AddWithValue("id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected == 0 ? NotFound() : NoContent();
    }

    private static CompanyResponse MapToCompanyResponse(NpgsqlDataReader reader)
    {
        return new CompanyResponse(
            CompanyId: reader.GetInt32(0),
            CompanyCode: reader.IsDBNull(1) ? null : reader.GetString(1),
            CompanyName: reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
            CompanyAddress: reader.IsDBNull(3) ? null : reader.GetString(3),
            City: reader.IsDBNull(4) ? null : reader.GetString(4),
            State: reader.IsDBNull(5) ? null : reader.GetString(5),
            Country: reader.IsDBNull(6) ? null : reader.GetString(6),
            Pincode: reader.IsDBNull(7) ? null : reader.GetString(7),
            GstNumber: reader.IsDBNull(8) ? null : reader.GetString(8),
            PanNumber: reader.IsDBNull(9) ? null : reader.GetString(9),
            CinNumber: reader.IsDBNull(10) ? null : reader.GetString(10),
            Email: reader.IsDBNull(11) ? null : reader.GetString(11),
            ContactNumber: reader.IsDBNull(12) ? null : reader.GetString(12),
            AlternateContactNumber: reader.IsDBNull(13) ? null : reader.GetString(13),
            Website: reader.IsDBNull(14) ? null : reader.GetString(14),
            Remarks: reader.IsDBNull(15) ? null : reader.GetString(15),
            CreatedBy: reader.IsDBNull(16) ? null : reader.GetString(16),
            CreatedDate: reader.IsDBNull(17) ? null : reader.GetDateTime(17),
            ModifiedBy: reader.IsDBNull(18) ? null : reader.GetString(18),
            ModifiedDate: reader.IsDBNull(19) ? null : reader.GetDateTime(19),
            IsActive: reader.IsDBNull(20) ? false : reader.GetBoolean(20)
        );
    }

    public sealed record CompanyResponse(
        int CompanyId,
        string? CompanyCode,
        string CompanyName,
        string? CompanyAddress,
        string? City,
        string? State,
        string? Country,
        string? Pincode,
        string? GstNumber,
        string? PanNumber,
        string? CinNumber,
        string? Email,
        string? ContactNumber,
        string? AlternateContactNumber,
        string? Website,
        string? Remarks,
        string? CreatedBy,
        DateTime? CreatedDate,
        string? ModifiedBy,
        DateTime? ModifiedDate,
        bool IsActive
    );

    public sealed class CompanyRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string CompanyName { get; init; } = string.Empty;

        [StringLength(50)]
        public string? CompanyCode { get; init; }

        [StringLength(500)]
        public string? CompanyAddress { get; init; }

        [StringLength(100)]
        public string? City { get; init; }

        [StringLength(100)]
        public string? State { get; init; }

        [StringLength(100)]
        public string? Country { get; init; }

        [StringLength(20)]
        public string? Pincode { get; init; }

        [StringLength(50)]
        public string? GstNumber { get; init; }

        [StringLength(50)]
        public string? PanNumber { get; init; }

        [StringLength(50)]
        public string? CinNumber { get; init; }

        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; init; }

        [StringLength(20)]
        public string? ContactNumber { get; init; }

        [StringLength(20)]
        public string? AlternateContactNumber { get; init; }

        [StringLength(100)]
        public string? Website { get; init; }

        public string? Remarks { get; init; }

        public string? CreatedBy { get; init; }

        public string? ModifiedBy { get; init; }

        public bool IsActive { get; init; } = true;
    }
}
