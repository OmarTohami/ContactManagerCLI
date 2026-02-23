using System.Collections.Generic;
using ContactManager.Models;

namespace ContactManager.Interfaces
{
    public interface IFileService
    {
        List<Contact> LoadContacts();
        void SaveContacts(List<Contact> contacts);
        string GetFilePath();
    }
}