using System.Runtime.Serialization;

namespace LT_B7_OOP2
{
    [Serializable]
    public class PhoneList : ISerializable
    {
        private LinkedList<Contact> contacts = new LinkedList<Contact>();
        public LinkedList<Contact> Contacts
        {
            get { return contacts; }
            set { contacts = value; }
        }
        public PhoneList() { }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Contacts", contacts);
        }
        public PhoneList(SerializationInfo info, StreamingContext context)
        {
            contacts = (LinkedList<Contact>)info.GetValue("Contacts", typeof(LinkedList<Contact>))!;
        }

        // Thêm contact mới
        public void AddContact(Contact contact)
        {
            if (contact != null)
            {
                contacts.AddLast(contact);
            }
        }

        // Xóa contact
        public bool RemoveContact(Contact contact)
        {
            return contacts.Remove(contact);
        }

        // Xóa contact theo số điện thoại
        public bool RemoveContactByPhone(string phoneNumber)
        {
            LinkedListNode<Contact> current = contacts.First!;
            while (current != null)
            {
                if (current.Value != null && current.Value.PhoneNumber == phoneNumber)
                {
                    contacts.Remove(current);
                    return true;
                }
                current = current.Next!;
            }
            return false;
        }

        // Tìm kiếm contact theo tên 
        public List<Contact> Find(string name)
        {
            List<Contact> results = new List<Contact>();
            if (string.IsNullOrWhiteSpace(name))
            {
                return results;
            }

            foreach (Contact contact in contacts)
            {
                if (contact != null && contact.Name != null)
                {
                    int idx = contact.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase);
                    if (idx >= 0)
                    {
                        results.Add(contact);
                    }
                }
            }

            return results;
        }

        // Loại bỏ contact trùng lặp theo số điện thoại
        public int CheckDuplicate()
        {
            LinkedList<Contact> uniqueContacts = new LinkedList<Contact>();
            HashSet<string> phoneNumbers = new HashSet<string>();
            int duplicateCount = 0;

            foreach (Contact contact in contacts)
            {
                if (contact.PhoneNumber != null && !phoneNumbers.Contains(contact.PhoneNumber))
                {
                    phoneNumbers.Add(contact.PhoneNumber);
                    uniqueContacts.AddLast(contact);
                }
                else
                {
                    duplicateCount++;
                }
            }

            contacts = uniqueContacts;
            return duplicateCount;
        }

        // Serialize dữ liệu ra file sử dụng DataContractSerializer
        public void SaveToFile(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    DataContractSerializer serializer = new DataContractSerializer(typeof(LinkedList<Contact>));
                    serializer.WriteObject(fs, contacts);

                    //serializer.WriteObject(fs, new List<Contact>(contacts));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
        }

        public void LoadFromFile(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    DataContractSerializer serializer = new DataContractSerializer(typeof(LinkedList<Contact>));
                    LinkedList<Contact> loadedContacts = (LinkedList<Contact>)serializer.ReadObject(fs)!;
                    if (loadedContacts != null)
                    {
                        contacts = loadedContacts;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Cannot read file: " + ex.Message);
            }
        }

        // Hiển thị tất cả contact
        public void DisplayAllContacts()
        {
            if (contacts.Count == 0)
            {
                Console.WriteLine("Danh bạ trống.");
                return;
            }

            Console.WriteLine($"\n=== DANH BẠ ({contacts.Count} liên hệ) ===");
            int index = 1;
            foreach (Contact contact in contacts)
            {
                Console.WriteLine($"{index++}. {contact}");
            }
            Console.WriteLine("=====================================");
        }

        // Lấy số lượng contact
        public int Count
        {
            get { return contacts.Count; }
        }
    }
}