using Microsoft.AspNetCore.Mvc;
using USER_CRUD_ONLY.DTOS;
using USER_CRUD_ONLY.Interfaces;

namespace USER_CRUD_ONLY.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService service) : ControllerBase
{
    private readonly IUserService _service=service;

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetbyId(int id)
    {
        var user= _service.GetById(id);

        if (user==null) return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public IActionResult Create(CreateUserDto dto)
    {
        return Ok (_service.Create(dto));
    }
    [HttpPut("{id}")]
    public IActionResult Update(int id,UpdateUserDto dto)
    {
        var result= _service.Update(id,dto);
        if (result==null) return NotFound();
        
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        bool isDeleted= _service.Delete(id);
        if (isDeleted==false) return NotFound();
        return Ok("Deleted");
    }

    [HttpGet("Search")]
    public IActionResult Search(String name)
    {
        var searchedUser= _service.Search(name);

        return Ok(searchedUser);
    }
}