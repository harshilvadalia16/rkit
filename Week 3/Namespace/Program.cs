using System;
using SchoolTeacher = School.Teacher     //namespace alias

namespace School
{
    namespace Teacher
    {


        class Program
        {
            public void teach()
            {
                //SchoolTeacher scht = new SchoolTeacher();
                Console.WriteLine("(Nested) School Teacher is called");
            }
        }
    }
    class Program
    {
        public void stundents()
        {
            Console.WriteLine("School Stundent is called");
        }
    }
}
namespace College
{
    class Program
    {
        public void stundents()
        {
            Console.WriteLine("College Stundent is called");
        }
    }
}
class MainClass
{
    static void Main(string[] args)
    {
        School.Program schoolProgram = new School.Program();
        College.Program collegeProgram = new College.Program();
        schoolProgram.stundents();
        collegeProgram.stundents();

        SchoolTeacher teacherProgram = new SchoolTeacher.Program();    //nested namespace
        teacherProgram.teach();
    }
}