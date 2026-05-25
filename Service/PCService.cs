using Microsoft.EntityFrameworkCore;
using PJATK_APBD_CW4_s30650.DTOs;
using PJATK_APBD_CW4_s30650.Exceptions;
using PJATK_APBD_CW4_s30650.Infrastructure;
using PJATK_APBD_CW4_s30650.Models;

namespace PJATK_APBD_CW4_s30650.Service;

public class PCService(DatabaseContext ctx) : IPCService
{
    public async Task<IEnumerable<PCResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.PCs.Select(st => new PCResponse(
            st.Id,
            st.Name,
            st.Weight,
            st.Warranty,
            st.CreatedAt,
            st.Stock
        )).ToListAsync(cancellationToken);
    }

    public async Task<PCsDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await ctx.PCs
                   .Where(e => e.Id == id)
                   .Select(st => new PCsDetailsResponse(
                       st.Id,
                       st.Name,
                       st.Weight,
                       st.Warranty,
                       st.CreatedAt,
                       st.Stock,
                       st.PcComponents.Select(sc => new PCComponentResponse(
                           sc.ComponentCode,
                           sc.Component.Name,
                           sc.Amount
                       ))
                   ))
                   .FirstOrDefaultAsync(cancellationToken)
               ?? throw new NotFoundException($"PC with id {id} not found");
    }

    public async Task<PCResponse> AddAsync(CreatePCRequest request, CancellationToken cancellationToken)
    {
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock,
        };

        ctx.Add(pc);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PCResponse(pc.Id, pc.Name, pc.Weight, pc.Warranty, pc.CreatedAt, pc.Stock);
    }

    public async Task UpdateAsync(int id, UpdatePCRequest request, CancellationToken cancellationToken)
    {
        var pc = await ctx.PCs.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (pc is null)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;
        await ctx.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await ctx.PCs.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (pc is null)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }

        ctx.PCs.Remove(pc);
        await ctx.SaveChangesAsync(cancellationToken);
    }
}