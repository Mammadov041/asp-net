using AutoMapper;
using Contact.Api.Dtos;
using Contact.Api.Models;
using Contact.Api.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Contact.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ContactController : ControllerBase
{
    private readonly IContactService _contactService;
    private readonly IMapper _mapper;

    public ContactController(IContactService contactService, IMapper mapper)
    {
        _contactService = contactService;
        _mapper = mapper;
    }

    [HttpGet("{id}")]
    public ContactDto Get(int id)
    {
        var item = _contactService.GetContactById(id);
        var dto = _mapper.Map<ContactDto>(item);
        return dto;
    }

    [HttpPut("{id}")]
    public IActionResult Update(ContactDto dto,int id)
    {
        var obj = _mapper.Map<ContactModel>(dto);
        var result = _contactService.Update(id, obj);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet]
    public List<ContactDto> GetAll()
    {
        var items = _contactService.GetAllContacts();
        var dtos = _mapper.Map<List<ContactDto>>(items);
        return dtos;
    }

    [HttpPost]
    public ContactDto Add(ContactDto dto)
    {
        var item = _mapper.Map<ContactModel>(dto);
        var result = _contactService.Add(item);
        var dtoToReturn = _mapper.Map<ContactDto>(item);
        return dtoToReturn;
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var hasDeleted = _contactService.Delete(id);
        if (hasDeleted) 
            return NoContent();
        return BadRequest();
    }
}
