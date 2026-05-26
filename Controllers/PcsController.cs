using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw7_s27026.DTOs;
using PJATK_APBD_Cw7_s27026.Services;

namespace PJATK_APBD_Cw7_s27026.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController(IPcService pcService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var pcs = await pcService.GetAllAsync(cancellationToken);
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var pc = await pcService.GetByIdAsync(id, cancellationToken);
        return pc is null ? NotFound() : Ok(pc);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] PcRequest request,
        CancellationToken cancellationToken)
    {
        var createdPc = await pcService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = createdPc.Id }, createdPc);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] PcRequest request,
        CancellationToken cancellationToken)
    {
        var updatedPc = await pcService.UpdateAsync(id, request, cancellationToken);
        return updatedPc is null ? NotFound() : Ok(updatedPc);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await pcService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
