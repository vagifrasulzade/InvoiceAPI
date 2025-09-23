using Invoicer_API.Data;
using Invoicer_API.DTOs;
using Invoicer_API.DTOs.Invoice;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.Enums;
using Invoicer_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Invoicer_API.Services.Invoice;

public class InvoicesService : IInvoicesService
{
    private readonly AppDbContext _db;
    public InvoicesService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<InvoiceDTO?> ChangeStatusAsync(Guid id, InvoiceStatus status)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(x => x.Id == id);
        if (invoice == null)
            throw new KeyNotFoundException($"{id} not found!");

        invoice.Status = status;
        await _db.SaveChangesAsync();
        return ConvertInvoiceDTO(invoice);
    }

    public async Task<InvoiceDTO?> CreateAsync(CreateInvoiceDTO dto)
    {
        
        if(dto.UserId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        

        var now = DateTimeOffset.UtcNow;
        var invoice = new Models.Invoice
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Comment = dto.Comment,
            TotalSum = 0m,
            Status = dto.Status ,
            CreatedAt = now,
            IsDeleted = false,
            Rows = new List<Models.InvoiceRow>()
        };



        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();
        
        return ConvertInvoiceDTO(invoice);
    }

    

    public async Task<InvoiceDTO?> EditAsync(Guid id, UpdateInvoiceDTO dto)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id);
        if (invoice == null)
            throw new KeyNotFoundException($"{id} not found!");
    
        invoice.StartDate = dto.StartDate;
        invoice.EndDate = dto.EndDate;
        invoice.Comment = dto.Comment;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;
    
        await _db.SaveChangesAsync();
        return ConvertInvoiceDTO(invoice);
    }

    public async Task<PaginationListDTO<InvoiceDTO>> GetAllAsync(
        Guid userId,
        int page,
        int pageSize,
        string? search,
        InvoiceStatus? status,
        DateTimeOffset? startDate,
        DateTimeOffset? endDate,
        decimal? minAmount,
        decimal? maxAmount,
        string? sortBy,
        bool isDescending,
        bool includeDeleted,
        bool includeRows
        )
    {
        IQueryable<Models.Invoice> query= _db.Invoices.Where(i => i.UserId == userId);


        var invoice = await query
             .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        
        //search
        if(!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(invoice => invoice.Comment.ToLower().Contains(search));
        }
        //status
        if (status.HasValue)
        {
            query = query.Where(i => i.Status == status.Value);
        }

        //Start
        if (startDate.HasValue)
        {
            query = query.Where(i => i.StartDate >= startDate.Value);
        }
        //end
        if(endDate.HasValue) {
            query = query.Where(i => i.EndDate <= endDate.Value);
        }
        


        return new PaginationListDTO<InvoiceDTO>(
           invoice.Select(invoice => ConvertInvoiceDTO(invoice)),
           new PaginationMeta(page, pageSize, query.Count())
           );
    }

    

    public async Task<InvoiceDTO?> GetByIdAsync(Guid id)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id);
        
        if (invoice == null)
            return null;
            
        return ConvertInvoiceDTO(invoice);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        var invoice = _db.Invoices.FirstOrDefault(i => i.Id == id);
        if (invoice != null)
        {
            invoice.IsDeleted = true;
            invoice.DeletedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task RecoverAsync(Guid id)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id);
        if (invoice != null)
        {
            invoice.IsDeleted = false;
            invoice.DeletedAt = null;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<bool> HardDeleteAsync(Guid id)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id);
        if (invoice == null)
            return false;

        _db.Invoices.Remove(invoice);
        await _db.SaveChangesAsync();
        return true;
    }

    //public async Task<bool> DeleteAsync(Guid id)
    //{
    //    var invoice = _db.Invoices.FirstOrDefault(i => i.Id == id);
    //    if (invoice == null)
    //        return false;
    //    _db.Invoices.Remove(invoice);
    //    return true;
    //}

    private InvoiceDTO ConvertInvoiceDTO(Models.Invoice invoice)
    {
        InvoiceDTO invoiceItem = new InvoiceDTO
        {
            Id = invoice.Id,
            UserId = invoice.UserId,
            StartDate = invoice.StartDate,
            EndDate = invoice.EndDate,
            Comment = invoice.Comment,
            Status = (InvoiceStatus)invoice.Status,
            TotalSum = invoice.TotalSum
        };
        return invoiceItem;
    }

    
}
