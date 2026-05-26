using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw7_s27026.Data;
using PJATK_APBD_Cw7_s27026.DTOs;
using PJATK_APBD_Cw7_s27026.Entities;

namespace PJATK_APBD_Cw7_s27026.Services;

public class PcService(AppDbContext dbContext) : IPcService
{
    public async Task<IEnumerable<PcResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.PCs
            .OrderBy(pc => pc.Id)
            .Select(pc => new PcResponse(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock))
            .ToListAsync(cancellationToken);
    }

    public async Task<PcDetailsResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.PCs
            .Where(pc => pc.Id == id)
            .Select(pc => new PcDetailsResponse(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock,
                pc.PcComponents
                    .OrderBy(pcComponent => pcComponent.ComponentCode)
                    .Select(pcComponent => new PcComponentResponse(
                        pcComponent.Amount,
                        new ComponentResponse(
                            pcComponent.Component.Code,
                            pcComponent.Component.Name,
                            pcComponent.Component.Description,
                            new ComponentManufacturerResponse(
                                pcComponent.Component.Manufacturer.Id,
                                pcComponent.Component.Manufacturer.Abbreviation,
                                pcComponent.Component.Manufacturer.FullName,
                                pcComponent.Component.Manufacturer.FoundationDate),
                            new ComponentTypeResponse(
                                pcComponent.Component.Type.Id,
                                pcComponent.Component.Type.Abbreviation,
                                pcComponent.Component.Type.Name))))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PcResponse> CreateAsync(PcRequest request, CancellationToken cancellationToken)
    {
        var pc = new Pc
        {
            Name = request.Name!.Trim(),
            Weight = request.Weight!.Value,
            Warranty = request.Warranty!.Value,
            CreatedAt = request.CreatedAt!.Value,
            Stock = request.Stock!.Value
        };

        dbContext.PCs.Add(pc);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapPc(pc);
    }

    public async Task<PcResponse?> UpdateAsync(int id, PcRequest request, CancellationToken cancellationToken)
    {
        var pc = await dbContext.PCs.FirstOrDefaultAsync(pc => pc.Id == id, cancellationToken);
        if (pc is null)
        {
            return null;
        }

        pc.Name = request.Name!.Trim();
        pc.Weight = request.Weight!.Value;
        pc.Warranty = request.Warranty!.Value;
        pc.CreatedAt = request.CreatedAt!.Value;
        pc.Stock = request.Stock!.Value;

        await dbContext.SaveChangesAsync(cancellationToken);

        return MapPc(pc);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await dbContext.PCs.FirstOrDefaultAsync(pc => pc.Id == id, cancellationToken);
        if (pc is null)
        {
            return false;
        }

        dbContext.PCs.Remove(pc);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static PcResponse MapPc(Pc pc)
    {
        return new PcResponse(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock);
    }
}
