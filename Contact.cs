using System;
using System.Runtime.Serialization;

namespace LT_B7_OOP2
{
    [Serializable]
    public class Contact : ISerializable
    {
        private string? name;
        private string? phoneNumber;
        private string? email;
        private string? notes;
        public string? Name { get { return name; } set { name = value; } }
        public string? PhoneNumber { get { return phoneNumber; } set { phoneNumber = value; } }
        public string? Email { get { return email; } set { email = value; } }
        public string? Notes { get { return notes; } set { notes = value; } }

        public Contact(string name, string phoneNumber, string email, string notes)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Notes = notes;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Phone: {PhoneNumber}, Email: {Email}, Notes: {Notes}";
        }

        public Contact(SerializationInfo info, StreamingContext context)
        {
            Name = info.GetString("Name");
            PhoneNumber = info.GetString("PhoneNumber");
            Email = info.GetString("Email");
            Notes = info.GetString("Notes");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Name", Name);
            info.AddValue("PhoneNumber", PhoneNumber);
            info.AddValue("Email", Email);
            info.AddValue("Notes", Notes);
        }
    }

}