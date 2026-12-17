using EmsApi.Dtos;
using EmsApi.Models;
using EmsApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmsApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _svc;
    public TasksController(ITaskService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<List<TaskDto>>> GetAll([FromQuery] int? projectId, [FromQuery] int? employeeId, [FromQuery] TaskState? status) =>
        Ok(await _svc.GetAllAsync(projectId, employeeId, status));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDto>> GetById(int id) => Ok(await _svc.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<TaskDto>> Create(TaskSaveDto dto)
    {
        var created = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<TaskDto>> Update(int id, TaskSaveDto dto) => Ok(await _svc.UpdateAsync(id, dto));

    // Any logged-in user (including Employee) can move a task through Todo -> InProgress -> Done.
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TaskDto>> UpdateStatus(int id, StatusUpdateDto dto) => Ok(await _svc.UpdateStatusAsync(id, dto.Status));

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }
}
