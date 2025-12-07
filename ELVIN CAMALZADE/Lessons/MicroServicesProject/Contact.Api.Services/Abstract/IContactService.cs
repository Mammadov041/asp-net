using Contact.Api.Models;

namespace Contact.Api.Services.Abstract;
public interface IContactService
{
    ContactModel GetContactById(int id);
    List<ContactModel> GetAllContacts();
    ContactModel ? Add(ContactModel contact);
    ContactModel ? Update(int id , ContactModel contact);
    bool Delete(int contactId);

}
