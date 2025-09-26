using Invoicer_API.Data;
using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Invoicer_API.Services.InvoiceRowServices;

public class InvoiceRowService : IInvoiceRowService
{
    private readonly AppDbContext _db;
    public InvoiceRowService(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<InvoiceRowDTO>> GetAllInvoiceRowsAsync(string? search)
    {
        var query = _db.InvoiceRows.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r => r.Service.Contains(search));
        }
        var rows = await query.ToListAsync();
        return rows.Select(InvoiceRow).ToList();
    }
    public async Task<InvoiceRowDTO?> GetInvoiceRowByIdAsync(Guid id)
    {
        var row = await _db.InvoiceRows.FindAsync(id);
        if (row == null) return null;
        return InvoiceRow(row);
    }
    public async Task<InvoiceRowDTO?> CreateInvoiceRowAsync(CreateInvoiceRowDTO dto)
    {
        if (dto.InvoiceId == Guid.Empty)
            throw new ArgumentException("InvoiceId is required");

        var invoice = await _db.Invoices.FindAsync(dto.InvoiceId);
        if (invoice is null) return null; 
                                          

        var row = new InvoiceRow
        {
            Id = Guid.NewGuid(),
            InvoiceId = dto.InvoiceId,
            Service = dto.Service,
            Quantity = dto.Quantity,
            Amount = dto.Amount,
            Sum = dto.Quantity * dto.Amount
        };

        _db.InvoiceRows.Add(row);

        invoice.TotalSum = await _db.InvoiceRows
            .Where(r => r.InvoiceId == dto.InvoiceId)
            .SumAsync(r => r.Sum)+row.Sum;
        //invoice .TotalSum += row.Sum;

        invoice.UpdatedAt = DateTimeOffset.UtcNow;
        
        await _db.SaveChangesAsync();
        return InvoiceRow(row);

    }

    public async Task<bool> DeleteInvoiceRowAsync(Guid id)
    {
        var row = await _db.InvoiceRows.FindAsync(id);
        if (row == null) return false;
        _db.InvoiceRows.Remove(row);
        await _db.SaveChangesAsync();
        var invoice = await _db.Invoices.FindAsync(row.InvoiceId);
        if (invoice != null)
        {
            invoice.TotalSum = await _db.InvoiceRows
                .Where(r => r.InvoiceId == row.InvoiceId)
                .SumAsync(r => r.Sum);
            invoice.UpdatedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync();
        }
        return true;
    }

    public async Task<InvoiceRowDTO?> UpdateInvoiceRowAsync(Guid id, UpdateInvoiceRowDTO dto)
    {
        var row = await _db.InvoiceRows.FindAsync(id);
        if (row == null) return null;
        row.Service = dto.Service;
        row.Quantity = dto.Quantity;
        row.Amount = dto.Amount;
        row.Sum = dto.Quantity * dto.Amount;
        await _db.SaveChangesAsync();
        var invoice = await _db.Invoices.FindAsync(row.InvoiceId);
        if (invoice != null)
        {
            invoice.TotalSum = await _db.InvoiceRows
                .Where(r => r.InvoiceId == row.InvoiceId)
                .SumAsync(r => r.Sum);
            invoice.UpdatedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync();
        }
        return InvoiceRow(row);
    }

    private InvoiceRowDTO InvoiceRow(InvoiceRow row)
    {
        return new InvoiceRowDTO
        {
            Id = row.Id,
            InvoiceId = row.InvoiceId,
            Service = row.Service,
            Quantity = row.Quantity,
            Amount = row.Amount,
            Sum = row.Sum
        };
    }

    
}
