using System;
using System;

namespace LT_B7_OOP2
{
    public class Program
    {
        public static void Main()
        {
            string fileName = "phone_List.dat";

            Console.WriteLine("=== CHƯƠNG TRÌNH QUẢN LÝ DANH BẠ ===");

            PhoneList phoneList = new PhoneList();

            // Kiểm tra file tồn tại
            if (File.Exists(fileName))
            {
                phoneList.LoadFromFile(fileName);
                Console.WriteLine("Danh bạ đã được tải từ file."); 
                phoneList.DisplayAllContacts();
            }
            else
            {
                Console.WriteLine($"File {fileName} không tồn tại. Tạo danh bạ mới.");
                phoneList.AddContact(new Contact("Nguyen Van A", "0901234567", "a@email.com", "Bạn học"));
                phoneList.AddContact(new Contact("Trần Thị B", "0907654321", "b@email.com", "Đồng nghiệp"));
                phoneList.AddContact(new Contact("Lê Văn C", "0903456789", "c@email.com", "Gia đình"));
                phoneList.AddContact(new Contact("Nguyen Van A", "0901234567", "a2@email.com", "Trùng số")); // Contact trùng

            }


            // tìm kiếm
            Console.WriteLine("\n=== TEST TÌM KIẾM ===");
            List<Contact> results = phoneList.Find("Nguyễn");
            Console.WriteLine($"Kết quả tìm kiếm 'Nguyễn': {results.Count} kết quả");
            foreach (Contact contact in results)
            {
                Console.WriteLine($"- {contact}");
            }

            // loại bỏ trùng lặp
            Console.WriteLine("\n=== TEST LOẠI BỎ TRÙNG LẶP ===");
            int duplicates = phoneList.CheckDuplicate();
            Console.WriteLine($"Đã loại bỏ {duplicates} contact trùng lặp.");
            phoneList.DisplayAllContacts();

            // Thêm contact mới
            Console.WriteLine("\n=== THÊM CONTACT MỚI ===");
            phoneList.AddContact(new Contact("ABC", "0909876543", "d@email.com", "Khách hàng"));
            phoneList.DisplayAllContacts();

            // Lưu vào file
            Console.WriteLine("\n=== LUU VÀO FILE ===");
            phoneList.SaveToFile(fileName);
            // Test đọc lại từ file
            Console.WriteLine("\n=== TEST ĐỌC LẠI TỪ FILE ===");
            phoneList.LoadFromFile(fileName);
            phoneList.DisplayAllContacts();
        }
    }
}
