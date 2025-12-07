using Contact.Api.Models;
using Contact.Api.Services.Abstract;

namespace Contact.Api.Services.Concrete;
public class ContactService : IContactService
{
    public static List<ContactModel> ? AllContacts { get; set; } = new List<ContactModel>()
    {
        new ContactModel
        {
            Id = new Random().Next(1,100000),
            Firstname = "Fatima",
            Lastname = "Aleskerova",
        },
        new ContactModel
        {
            Id = new Random().Next(1,100000),
            Firstname = "Seid",
            Lastname = "Mamedov",
        },
        new ContactModel
        {
            Id = new Random().Next(1,100000),
            Firstname = "Ulfat",
            Lastname = "Mamedov",
        },
        new ContactModel
        {
            Id = new Random().Next(1,100000),
            Firstname = "Senan",
            Lastname = "Mamedov",
        },
    };
    public ContactModel ? Add(ContactModel contact)
    {
        contact.Id = new Random().Next(1, 10000);
        AllContacts.Add(contact);
        return contact;
    }

    public bool Delete(int contactId)
    {
        var contact = AllContacts.FirstOrDefault(x => x.Id == contactId);
        if (contact != null) 
            return AllContacts.Remove(contact);
        return false;
    }

    public List<ContactModel> GetAllContacts()
    {
        return AllContacts;
    }

    public ContactModel GetContactById(int id)
    {
        return AllContacts.FirstOrDefault(c => c.Id == id);
    }

    public ContactModel ? Update(int id ,ContactModel  model)
    {
        var contact = GetContactById(id);
        if(contact != null)
        {
            contact.Firstname = model.Firstname;
            contact.Lastname = model.Lastname;
        }
        return contact;
    }
}
