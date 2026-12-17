using EmsApi.Dtos;
using EmsApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmsApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _svc;
    public ProjectsController(IProjectService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll() => Ok(await _svc.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id) => Ok(await _svc.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ProjectDto>> Create(ProjectSaveDto dto)
    {
        var created = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ProjectDto>> Update(int id, ProjectSaveDto dto) => Ok(await _svc.UpdateAsync(id, dto));

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id:int}/employees/{employeeId:int}"), Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ProjectDto>> Assign(int id, int employeeId) => Ok(await _svc.AssignEmployeeAsync(id, employeeId));

    [HttpDelete("{id:int}/employees/{employeeId:int}"), Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ProjectDto>> Unassign(int id, int employeeId) => Ok(await _svc.UnassignEmployeeAsync(id, employeeId));
}
