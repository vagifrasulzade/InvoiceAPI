using AutoMapper;
using Invoicer_API.Data;
using Invoicer_API.DTOs.InvoiceDTOs;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.Enums;
using Invoicer_API.Models;
using Invoicer_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Invoicer_API.Services.Implementations;

public class InvoiceService : IInvoicesService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public InvoiceService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<InvoiceDTO?> ChangeStatusAsync(Guid id, InvoiceStatus status)
    {
        var invoice = await CheckInvoiceIdAsync(id);

        if (invoice.Status == InvoiceStatus.Cancelled)
            throw new InvalidOperationException("Invoices with Canceled Status cannot be Edited.");

        invoice.Status = status;
        await _db.SaveChangesAsync();
        return _mapper.Map<InvoiceDTO>(invoice);
    }

    public async Task<InvoiceDTO?> CreateAsync(CreateInvoiceDTO dto, Guid userId)
    {
        if (dto.CustomerId == Guid.Empty)
            throw new ArgumentException("CustomerId is required");

        if (dto is null) throw new ArgumentNullException(nameof(dto));

        var invoice = _mapper.Map<Invoice>(dto);
        invoice.UserId = userId;

        invoice.CreatedAt = DateTimeOffset.UtcNow;

        invoice.Status = InvoiceStatus.Created;

        await _db.AddAsync(invoice);
        await _db.SaveChangesAsync();


        return _mapper.Map<InvoiceDTO>(invoice);
    }



    public async Task<InvoiceDTO?> UpdateAsync(Guid id, UpdateInvoiceDTO dto)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        var invoice = await CheckInvoiceIdAsync(id);

        if (invoice.Status == InvoiceStatus.Cancelled)
            throw new InvalidOperationException("Invoices with Cancelled Status cannot be Edited.");

        invoice.UpdatedAt = DateTimeOffset.UtcNow;
        _mapper.Map(dto, invoice);

        await _db.SaveChangesAsync();
        return _mapper.Map<InvoiceDTO>(invoice);
    }


    public async Task<PaginationListDTO<InvoiceDTO>> GetAllAsync(InvoiceRequestDTO request)
    {
        var invoices = _db.Invoices
            .Include(i => i.Rows.Where(r => r.IsDeleted != true))
            .Where(u => u.IsDeleted != true)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            invoices = invoices.Where(i => i.Comment != null && i.Comment.ToLower().Contains(request.Search.ToLower()));
        }

        if (request.StartDate.HasValue)
        {
            invoices = invoices.Where(i => i.StartDate >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            invoices = invoices.Where(i => i.EndDate <= request.EndDate.Value);
        }

        var totalCount = await invoices.CountAsync();

        var invoiceList = await invoices
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PaginationListDTO<InvoiceDTO>(
            invoiceList.Select(invoice => _mapper.Map<InvoiceDTO>(invoice)),
            new PaginationMeta(request.Page, request.PageSize, totalCount)
        );

    }

    public async Task<InvoiceDTO?> GetAsync(DateTimeOffset? startDate, DateTimeOffset? endDate)
    {
        IQueryable<Invoice> query = _db.Invoices
            .Include(i => i.Rows.Where(r => r.IsDeleted != true))
            .Where(i => i.IsDeleted != true);

        if (startDate.HasValue)
        {
            query = query.Where(i => i.StartDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(i => i.EndDate <= endDate.Value);
        }

        var invoice = await query.FirstOrDefaultAsync();

        if (invoice == null) return null;

        return _mapper.Map<InvoiceDTO>(invoice);
    }



    public async Task<InvoiceDTO?> GetByIdAsync(Guid id)
    {
        var invoice = await CheckInvoiceIdAsync(id, includeInvoices: true);
        return _mapper.Map<InvoiceDTO>(invoice);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        var invoice = await CheckInvoiceIdAsync(id, includeDeleted: false);
        if (invoice.IsDeleted != false)
            throw new InvalidOperationException("The Invoice had already been Soft Deleted !!");

        invoice.IsDeleted = true;
        invoice.DeletedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task RecoverAsync(Guid id)
    {
        var invoice = await CheckInvoiceIdAsync(id, includeDeleted: true);

        if (invoice.IsDeleted != true)
            throw new InvalidOperationException("The Invoice  had not been Soft Deleted!");

        invoice.IsDeleted = false;
        invoice.DeletedAt = null;
        await _db.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid id)
    {
        var invoice = await CheckInvoiceIdAsync(id);


        _db.Invoices.Remove(invoice);
        await _db.SaveChangesAsync();
    }


    private async Task<Invoice> CheckInvoiceIdAsync(Guid id, bool includeDeleted = false, bool includeInvoices = false)
    {
        var query = _db.Invoices.AsQueryable();
        
        if (includeInvoices) query = query.Include(i => i.Rows.Where(r => r.IsDeleted != true));
       
        var invoice = await query.FirstOrDefaultAsync(i => i.Id == id);

        if (invoice is null || (!includeDeleted && invoice.IsDeleted.GetValueOrDefault()))
            throw new KeyNotFoundException($"Invoice with id {id} not found!");

        return invoice;
    }


    public async Task InvoiceTotalSum(Guid id)
    {
        var invoice = await _db.Invoices.Include(i => i.Rows)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice is null)
            throw new KeyNotFoundException($"Invoice {id} not Found!!");

        invoice.TotalSum = invoice.Rows
            .Where(r => r.IsDeleted != true)
            .Sum(r => r.Sum);

        await _db.SaveChangesAsync();
    }

}
