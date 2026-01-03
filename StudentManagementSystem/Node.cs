using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    // عقدة في القائمة المزدوجة
    public class Node
    {
        public Student Data;   // بيانات الطالب
        public Node Next;      // العقدة التالية
        public Node Prev;      // العقدة السابقة

        public Node(Student student)
        {
            Data = student;
            Next = null;
            Prev = null;
        }
    }
}
