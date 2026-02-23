using System;
using System.Collections.Generic;
using System.Linq;
using ContactManager.Models;
using ContactManager.Interfaces;

namespace ContactManager.Services
{
    public class ContactService
    {
        private List<Contact> _contacts;
        private readonly IFileService _fileService;
        private int _nextId = 1;

        public ContactService(IFileService fileService)
        {
            _fileService = fileService;
            _contacts = _fileService.LoadContacts();
            
            if (_contacts.Any())
            {
                _nextId = _contacts.Max(c => c.Id) + 1;
            }
        }

        public Contact AddContact(string name, string email, string phone)
        {
            var contact = new Contact(name, email, phone)
            {
                Id = _nextId++
            };
            
            _contacts.Add(contact);
            return contact;
        }

        public bool EditContact(int id, string name, string email, string phone)
        {
            var contact = GetContactById(id);
            if (contact == null) return false;

            if (!string.IsNullOrWhiteSpace(name))
                contact.Name = name;
            if (!string.IsNullOrWhiteSpace(email))
                contact.Email = email;
            if (!string.IsNullOrWhiteSpace(phone))
                contact.Phone = phone;

            return true;
        }

        public bool DeleteContact(int id)
        {
            var contact = GetContactById(id);
            if (contact == null) return false;
            
            return _contacts.Remove(contact);
        }

        public Contact? GetContactById(int id)
        {
            return _contacts.FirstOrDefault(c => c.Id == id);
        }

        public List<Contact> GetAllContacts()
        {
            return _contacts.ToList();
        }

        public List<Contact> SearchContacts(string searchTerm)
        {
            searchTerm = searchTerm.ToLower();
            return _contacts.Where(c => 
                c.Name.ToLower().Contains(searchTerm) ||
                c.Email.ToLower().Contains(searchTerm) ||
                c.Phone.Contains(searchTerm))
                .ToList();
        }

        public List<Contact> FilterContacts(Func<Contact, bool> predicate)
        {
            return _contacts.Where(predicate).ToList();
        }

        public void SaveChanges()
        {
            _fileService.SaveContacts(_contacts);
        }
    }
}