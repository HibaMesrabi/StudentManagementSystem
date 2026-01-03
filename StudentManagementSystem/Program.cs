using StudentManagementSystem;

class Program
{
    static void Main(string[] args)
    {
        // إنشاء لائحة خطية مزدوجة لتخزين الطلاب
        DoublyLinkedList list = new DoublyLinkedList();

        while (true)
        {
            Console.WriteLine("\n* Student Management System *");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Display Students");
            Console.WriteLine("3. Sort by Name");
            Console.WriteLine("4. Sort by Total");
            Console.WriteLine("5. Search by Total");
            Console.WriteLine("6. Delete Student by ID");    
            Console.WriteLine("0. Exit"); 
            Console.Write("Choose an option: ");  

            string choice = Console.ReadLine();

            switch (choice) 
            {
                case "1":
                    AddStudentUI(list);
                    break;

                case "2": 
                    list.DisplayStudents();
                    break;

                case "3":
                    SortByNameUI(list);
                    break;

                case "4":
                    SortByTotalUI(list);
                    break;

                case "5":
                    SearchUI(list);
                    break;

                case "6":
                    DeleteUI(list);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    //  إدخال بيانات طالب جديد
    
    static void AddStudentUI(DoublyLinkedList list)
    {
        Console.Write("Student ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Governorate: ");
        string governorate = Console.ReadLine();

        Console.Write("Exam 1: ");
        double e1 = double.Parse(Console.ReadLine());

        Console.Write("Exam 2: ");
        double e2 = double.Parse(Console.ReadLine());

        // إنشاء طالب جديد وإضافته إلى آخر اللائحة
        list.AddStudent(new Student(id, name, governorate, e1, e2));

        Console.WriteLine("Student added successfully."); // تم إضافة الطالب بنجاح
    }

    //  فرز الطلاب حسب الاسم
   static void SortByNameUI(DoublyLinkedList list)
    {
        Console.Write("1. Ascending   2. Descending: ");
        bool ascending = Console.ReadLine() == "1";

        list.SortByName(ascending);
        Console.WriteLine("Sorting completed."); // اكتمل الفرز
    }

     //  فرز الطلاب حسب المحصلة
    static void SortByTotalUI(DoublyLinkedList list)
    {
        Console.Write("1. Low to High   2. High to Low: ");
        bool ascending = Console.ReadLine() == "1";

        list.SortByTotal(ascending);
        Console.WriteLine("Sorting completed.");
    }

    //  البحث عن الطلاب حسب المحصلة بحث عودي
    static void SearchUI(DoublyLinkedList list)
    {
        Console.Write("Enter total to search: "); // إدخال المحصلة للبحث
        double total = double.Parse(Console.ReadLine());

        // استدعاء البحث بطريقة عودية
        list.SearchByTotalRecursive(total);
    }
      //  حذف طالب حسب رقم 
    static void DeleteUI(DoublyLinkedList list)
    {
        Console.Write("Enter student ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        list.DeleteById(id);
    }
}