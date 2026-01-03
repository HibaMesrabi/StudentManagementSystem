using StudentManagementSystem;

namespace StudentManagementSystem
{
    // كلاس يمثل الطالب
    public class Student
    {
        public int Id { get; set; }  // رقم الطالب
        public string Name { get; set; } // اسم الطالب
         public string Governorate { get; set; }// المحافظة
        public double Exam1 { get; set; } // علامة الاختبار الأول
        public double Exam2 { get; set; }  // علامة الاختبار الثاني
        public double Total { get; set; }  // المحصلة
        public Grade Grade { get; set; }  // التقدير

        // Constructor
        public Student(int id, string name, string governorate, double exam1, double exam2)
        {
            Id = id;
            Name = name;
            Governorate = governorate;
            Exam1 = exam1;
            Exam2 = exam2;

            // حساب المحصلة والتقدير تلقائياً
            CalculateTotal();
            CalculateGrade();
        }

        // حساب المحصلة
        private void CalculateTotal()
        {
            Total = (Exam1 + Exam2) / 2;
        }

        // تحديد التقدير حسب المحصلة
        private void CalculateGrade()
        {
            if (Total >= 85)
                Grade = Grade.Excellent;
            else if (Total >= 75)
                Grade = Grade.VeryGood;
            else if (Total >= 60)
                Grade = Grade.Good;
            else
                Grade = Grade.Fail;
        }
    }
}