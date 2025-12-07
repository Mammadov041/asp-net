using AutoMapper;
using Contact.Api.Dtos;
using Contact.Api.Models;

namespace Contact.Api.Mappers;
public class AutoMapper : Profile
{
	public AutoMapper()
	{
		CreateMap<ContactModel, ContactDto>().ReverseMap();
	}
}
