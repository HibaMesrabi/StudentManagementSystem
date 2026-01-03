using StudentManagementSystem;

namespace StudentManagementSystem
{
    // كلاس يمثل اللائحة الخطية المزدوجة
    public class DoublyLinkedList
    {
        private Node head;   // أول عقدة في اللائحة
        private Node tail;   // آخر عقدة في اللائحة

        // Constructor
        public DoublyLinkedList()
        {
            head = null;
            tail = null;
        }

        // إضافة طالب جديد إلى آخر اللائحة
        public void AddStudent(Student student)
        {
            Node newNode = new Node(student);

            // في حال كانت اللائحة فارغة
            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }
          // عرض جميع الطلاب
         public void DisplayStudents()
        {
            // التحقق إذا كانت اللائحة فارغة
            if (head == null)
            {
                Console.WriteLine("No students to display.");
                return;
            }

            Node current = head;

            // المرور على جميع العقد
            while (current != null)
            {
                Student s = current.Data;

                Console.WriteLine("---------------------------");
                Console.WriteLine($"Student ID   : {s.Id}");
                Console.WriteLine($"Name         : {s.Name}");
                Console.WriteLine($"Governorate  : {s.Governorate}");
                Console.WriteLine($"Exam 1       : {s.Exam1}");
                Console.WriteLine($"Exam 2       : {s.Exam2}");
                Console.WriteLine($"Total        : {s.Total}");
                Console.WriteLine($"Grade        : {s.Grade}");

                current = current.Next;
            }
        }
            // فرز الطلاب حسب الاسم
         public void SortByName(bool ascending)
        {
            // التحقق من عدد عناصر اللائحة
            if (head == null || head.Next == null)
                return;

            // المرور على جميع العقد
            for (Node i = head; i != null; i = i.Next)
            {
                for (Node j = i.Next; j != null; j = j.Next)
                {
                    int compare = string.Compare(
                        i.Data.Name,
                        j.Data.Name,
                        StringComparison.OrdinalIgnoreCase);

                    if ((ascending && compare > 0) ||
                        (!ascending && compare < 0))
                    {
                        Student temp = i.Data;
                        i.Data = j.Data;
                        j.Data = temp;
                    }
                }
            }
        }
 
        // فرز الطلاب حسب المحصلة
         public void SortByTotal(bool ascending)
        {
            // التحقق من عدد عناصر اللائحة
            if (head == null || head.Next == null)
                return;

            // المرور على جميع العقد
            for (Node i = head; i != null; i = i.Next)
            {
                for (Node j = i.Next; j != null; j = j.Next)
                {
                    if ((ascending && i.Data.Total > j.Data.Total) ||
                        (!ascending && i.Data.Total < j.Data.Total))
                    {
                        Student temp = i.Data;
                        i.Data = j.Data;
                        j.Data = temp;
                    }
                }
            }
        }// =================================================
        // البحث عن الطلاب حسب محصلة معينة (بحث عودي)
        // =================================================
        public void SearchByTotalRecursive(double total)
        {
            // التحقق إذا كانت اللائحة فارغة
            if (head == null)
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            bool found = false;

            // بدء البحث من أول عقدة
            SearchRecursive(head, total, ref found);

            // في حال لم يتم العثور على أي طالب
            if (!found)
                Console.WriteLine("No student found with this total.");
        }

        // =================================================
        // الدالة العودية الخاصة بالبحث
        // =================================================
        private void SearchRecursive(Node current, double total, ref bool found)
        {
            // شرط التوقف
            if (current == null)
                return;

            // التحقق من محصلة الطالب
            if (current.Data.Total == total)
            {
                Student s = current.Data;

                Console.WriteLine("Matching student found:");
                Console.WriteLine($"Student ID   : {s.Id}");
                Console.WriteLine($"Name         : {s.Name}");
                Console.WriteLine($"Governorate  : {s.Governorate}");
                Console.WriteLine($"Total        : {s.Total}");
                Console.WriteLine($"Grade        : {s.Grade}");

                found = true;
            }

            // استدعاء عودي للعقدة التالية
            SearchRecursive(current.Next, total, ref found);
        }

        // =================================================
        // حذف طالب حسب رقم الطالب
        // =================================================
        public void DeleteById(int id)
        {
            // التحقق إذا كانت اللائحة فارغة
            if (head == null)
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Node current = head;

            // البحث عن الطالب
            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    // في حال كانت العقدة الأولى
                    if (current == head)
                    {
                        head = current.Next;

                        if (head != null)
                            head.Prev = null;
                    }
                    // في حال كانت العقدة الأخيرة
                    else if (current == tail)
                    {
                        tail = current.Prev;
                        tail.Next = null;
                    }
                    // في حال كانت العقدة وسطية
                    else
                    {
                        current.Prev.Next = current.Next;
                        current.Next.Prev = current.Prev;
                    }

                    Console.WriteLine("Student deleted successfully.");
                    return;
                }

                current = current.Next;
            }

            // في حال لم يتم العثور على الطالب
            Console.WriteLine("Student not found.");
        }
    }
}
 

        