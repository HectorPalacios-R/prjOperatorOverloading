using System.Net.WebSockets;

namespace prjLinq
{
    public class Program
    {
        static void Main(string[] args)
        {
            string[] names = {"John", "James", "Randy", "Austin"};
            var myLinqQuery = from name in names
                              where name.Length > 4
                              select name;
            foreach (var name in names) 
            {
                Console.WriteLine(name + " \n");

            }
            Student[] studentArray = {
                new Student(){studentID = 1, studentName = "John" ,studentAge = 18},
                new Student(){studentID = 2, studentName = "Jake" ,studentAge = 23},
                new Student(){studentID = 3, studentName = "Randy" ,studentAge = 27 },
                new Student() {studentID = 4, studentName = "Austin" ,studentAge = 20},
                new Student() {studentID = 5, studentName = "James" ,studentAge = 22},
                new Student() {studentID = 6, studentName = "Paul" ,studentAge = 19},
                new Student() {studentID = 7, studentName = "George" ,studentAge = 21}
            };
            Student[] teenAgerStudents = studentArray.Where(student => student.studentAge > 12 &&
            student.studentAge  < 20)
                .ToArray();
            foreach (var teen in teenAgerStudents)
            {
                Console.WriteLine(teen.studentID + " " + teen.studentName + " " +
                    teen.studentAge + "\n");
            }
            Student Bill =studentArray.Where(s => s.studentName == "Bill").FirstOrDefault();
            Console.WriteLine(Bill.studentID + " " + Bill.studentName + "" + Bill.studentAge + "\n");
            Student studentID = studentArray.Where(s => s.studentID == 4).FirstOrDefault();
            Console.WriteLine(studentID.studentID +"" + studentID.studentName + " " +
                studentID.studentAge + "\n");
        }
    }
}
