using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using ContactManager.Models;
using ContactManager.Interfaces;

namespace ContactManager.Services
{
    public class FileService : IFileService
    {
        private readonly string _filePath;
        
        // Dependency Injection
        public FileService(string filePath = "contacts.json")
        {
            _filePath = filePath;
        }

        public List<Contact> LoadContacts()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<Contact>();
                }

                var json = File.ReadAllText(_filePath);
                return JsonConvert.DeserializeObject<List<Contact>>(json) ?? new List<Contact>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading contacts: {ex.Message}");
                return new List<Contact>();
            }
        }

        public void SaveContacts(List<Contact> contacts)
        {
            try
            {
                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    DateFormatString = "yyyy-MM-dd HH:mm" 
                };

                var json = JsonConvert.SerializeObject(contacts, settings);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving contacts: {ex.Message}");
            }
        }

        public string GetFilePath() => _filePath;
    }
}