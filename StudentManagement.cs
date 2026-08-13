using System.Runtime.InteropServices;

namespace BasicProgramming
{
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        private int _marks;
        public int Marks {
            get
            {                
                return _marks;
            }

            set
            {
               
                if ((value >= 0 ) && (value <= 100))
                {
                    _marks = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(value),"Marks must be between 0 and 100.");
                }
            }
            
        }
        public Student() : this(0, "unknown", 0)
        {
        }
        public Student(int id,string name,int marks)
        {
            Id = id;
            Name= name;
            Marks = marks;
        }
    }
    public class StudentManagement
    {
        private Student[] _students;
        public StudentManagement(Student[] students)
        {
            _students = students;
        }
        
        private const int PassingMarks = 35;  
       
        public void DisplayDetails()
        {
            foreach(var item in _students)
            {
                Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Marks: {item.Marks}");
            }
            
        }
        public void DisplayResult()
        {
            foreach (var item in _students)
            {
                if (IsPass(item))
                {
                    Console.WriteLine($"{item.Name} is Pass with {item.Marks} marks");
                }
                else
                {
                    Console.WriteLine($"{item.Name} is failed with {item.Marks} marks");
                }
            }
        }

        public bool IsPass(Student student)
        {

            return student.Marks >= PassingMarks;


        }
        public static void Run()
        {
            var students = new Student[]
            {
                new Student(1,"Saroj Lade",34),
                new Student(2,"Nitesh Shinde",90),
                new Student(3,"Jaee Shinde",95)
                                  
            };
              var studentManagement = new StudentManagement(students);
            Console.WriteLine("\n========================Details of Students:===========================");
            studentManagement.DisplayDetails();
            Console.WriteLine("\n===========================Result of Students:==========================");     
           studentManagement.DisplayResult();
            // ==================== Encapsulation Tests ====================
            // Uncomment to test valid/invalid Marks values.
            Student s1 = new Student();
            Student s2 = new Student(4, "Sheetal", 45);
            s2.Marks = -10;
            Console.WriteLine($"{s1.Id},{s1.Name},{s1.Marks}");
            Console.WriteLine($"{s2.Id},{s2.Name},{s2.Marks}");


        }
     }    
}

    


