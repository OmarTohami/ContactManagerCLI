using System.Text.Json.Serialization;

namespace ContactManager.Models
{
    public class Contact
    {
        private int _id;
        private string _name = string.Empty;
        private string _email = string.Empty;
        private string _phone = string.Empty;
        private DateTime _creationDate;

        public int Id 
        { 
            get => _id;
            set => _id = value > 0 ? value : throw new ArgumentException("Id must be positive");
        }

        public string Name
        {
            get => _name;
            set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name cannot be empty") : value;
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty");
                
                if (!IsValidEmail(value))
                    throw new ArgumentException("Email must be a valid format (e.g., name@domain.com)");
                
                _email = value;
            }
        }

        public string Phone
        {
            get => _phone;
            set => _phone = value ?? string.Empty;
        }

        public DateTime CreationDate 
        { 
            get => _creationDate;
            set => _creationDate = value == DateTime.MinValue ? DateTime.Now : value;
        }

        public Contact()
        {
            CreationDate = DateTime.Now;
        }

        public Contact(string name, string email, string phone) : this()
        {
            Name = name;
            Email = email;
            Phone = phone;
        }
        
        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Email: {Email}, Phone: {Phone}, Created: {CreationDate:yyyy-MM-dd HH:mm}";
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                if (!email.Contains('@')) return false;
                
                var parts = email.Split('@');
                if (parts.Length != 2) return false;
                
                var local = parts[0];
                var domain = parts[1];
                
                if (string.IsNullOrWhiteSpace(local)) return false;
                
                if (!domain.Contains('.') || 
                    domain.StartsWith('.') || 
                    domain.EndsWith('.')) return false;
                
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}