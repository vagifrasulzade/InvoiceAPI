using AutoMapper;
using Invoicer_API.Data;
using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.MapperProfiles;
using Invoicer_API.Models;
using Invoicer_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Invoicer_API.Services.Implementations;

public class InvoiceRowService : IInvoiceRowService
{
    private readonly AppDbContext _db;
    private IInvoicesService _invoicesService;
    private readonly IMapper _mapper;
    public InvoiceRowService(AppDbContext db,IMapper mapper,IInvoicesService invoicesService)
    {
        _db = db;
        _mapper = mapper;
        _invoicesService = invoicesService;
    }
    public async Task<PaginationListDTO<InvoiceRowDTO>> GetAllAsync(InvoiceRowRequestDTO request)
    {
        var rows = _db.InvoiceRows
            .Include(r => r.Invoice) 
            .Where(r => r.IsDeleted != true)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            rows = rows.Where(r => r.Service != null && r.Service.ToLower().Contains(request.Search));
        }

        if (request.MinSum.HasValue)
        {
            rows = rows.Where(r => r.Sum >= request.MinSum.Value);
        }

        if (request.MaxSum.HasValue)
        {
            rows = rows.Where(r => r.Sum <= request.MaxSum.Value);
        }

        var totalCount = await rows.CountAsync();

        var row = await rows
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PaginationListDTO<InvoiceRowDTO>(
           row.Select(invoice => _mapper.Map<InvoiceRowDTO>(invoice)),
           new PaginationMeta(request.Page, request.PageSize, totalCount)
       );


    }

    public async Task<InvoiceRowDTO?> GetByIdAsync(Guid id)
    {

        var row = await CheckInvoiceRowIdAsync(id, includeRow: true);
        return _mapper.Map<InvoiceRowDTO>(row);
    }

    public async Task<InvoiceRowDTO?> GetAsync(string? search, decimal? minSum, decimal? maxSum)
    {
        IQueryable<InvoiceRow> query = _db.InvoiceRows.Where(i => i.IsDeleted != true);



        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r => r.Service != null && r.Service.ToLower().Contains(search.ToLower()));
        }

        //sum
        if (minSum.HasValue)
        {
            query = query.Where(r => r.Sum >= minSum.Value);
        }

        if (maxSum.HasValue)
        {
            query = query.Where(r => r.Sum <= maxSum.Value);
        }


        var row = await query.FirstOrDefaultAsync();
        if (row == null) return null;

        return _mapper.Map<InvoiceRowDTO?>(row);




    }
    public async Task<InvoiceRowDTO?> CreateAsync(CreateInvoiceRowDTO dto, Guid userId)
    {
        if (dto.InvoiceId == Guid.Empty)
            throw new ArgumentException("InvoiceId is required");

        if(dto is null) throw new ArgumentNullException(nameof(dto));

        var row = _mapper.Map<InvoiceRow>(dto);

        row.CreatedAt = DateTimeOffset.UtcNow;
        row.Sum = row.Amount * row.Quantity; 

        await _db.InvoiceRows.AddAsync(row);
        await _db.SaveChangesAsync();

        await _invoicesService.InvoiceTotalSum(dto.InvoiceId); 

        return _mapper.Map<InvoiceRowDTO>(row);

    }

    public async Task RemoveAsync(Guid id)
    {
        var row = await CheckInvoiceRowIdAsync(id);

        _db.InvoiceRows.Remove(row);
        await _db.SaveChangesAsync();
    }
    public async Task SoftDeleteAsync(Guid id)
    {
        var row = await CheckInvoiceRowIdAsync(id, includeDeleted: false);
        if(row.IsDeleted != false) 
            throw new InvalidOperationException("The Invoice Row had already been Soft Deleted !!");
        row.IsDeleted = true;
        row.DeletedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task RecoverAsync(Guid id)
    {
        var row = await CheckInvoiceRowIdAsync(id, includeDeleted: true);
        if(row.IsDeleted != true) 
            throw new InvalidOperationException("The Invoice Row is not Soft Deleted !!");
        row.IsDeleted = false;
        row.DeletedAt = null;
        await _db.SaveChangesAsync();

    }


    public async Task<InvoiceRowDTO?> UpdateAsync(Guid id, UpdateInvoiceRowDTO dto)
    {
        if(dto is null) 
            throw new ArgumentNullException(nameof(dto));
        var row = await CheckInvoiceRowIdAsync(id);

        row.UpdatedAt = DateTimeOffset.UtcNow;
        _mapper.Map(dto, row);

        row.Sum = row.Amount * row.Quantity;

        await _invoicesService.InvoiceTotalSum(row.InvoiceId);

        _db.Update(row);

        await _db.SaveChangesAsync();

        return _mapper.Map<InvoiceRowDTO>(row);



    }

   private async Task<InvoiceRow> CheckInvoiceRowIdAsync(Guid id , bool includeDeleted = false, bool includeRow = false)
   {
        var query = _db.InvoiceRows.AsQueryable();
        if (includeRow) query = query.Include(r => r.Invoice);

        if (!includeDeleted)  query = query.Where(r => r.IsDeleted != true);

        var row = await query.FirstOrDefaultAsync(r => r.Id == id);

        if (row is null || (!includeDeleted && row.IsDeleted.GetValueOrDefault()))
            throw new KeyNotFoundException($"Invoice Row with id {id} not found!");

        return row;
   }
}
