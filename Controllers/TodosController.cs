using DotnetApiLearn.Models;
using DotnetApiLearn.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotnetApiLearn.Controllers;

// [ApiController]  → tự bind JSON body, validate model, format lỗi 400
// [Route("api/[controller]")] → URL = /api/todos  ([controller] = tên class bỏ đuôi "Controller")
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly TodoStore _store;

    // Constructor injection — ASP.NET tự truyền TodoStore (giống require service trong Express)
    public TodosController(TodoStore store)
    {
        _store = store;
    }

    // GET /api/todos
    [HttpGet]
    public ActionResult<IEnumerable<Todo>> GetAll()
    {
        return Ok(_store.GetAll());
    }

    // GET /api/todos/1
    [HttpGet("{id:int}")]
    public ActionResult<Todo> GetById(int id)
    {
        var todo = _store.GetById(id);
        if (todo is null) return NotFound();
        return Ok(todo);
    }

    // POST /api/todos
    // Body JSON: { "title": "Học .NET" }
    [HttpPost]
    public ActionResult<Todo> Create([FromBody] CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Title is required" });
        }

        var todo = _store.Add(request.Title.Trim());
        // 201 + header Location → /api/todos/{id}
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    // PUT /api/todos/1
    [HttpPut("{id:int}")]
    public ActionResult<Todo> Update(int id, [FromBody] UpdateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Title is required" });
        }

        var todo = _store.Update(id, request.Title.Trim(), request.IsDone);
        if (todo is null) return NotFound();
        return Ok(todo);
    }

    // DELETE /api/todos/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _store.Delete(id);
        if (!deleted) return NotFound();
        return NoContent(); // 204
    }
}
