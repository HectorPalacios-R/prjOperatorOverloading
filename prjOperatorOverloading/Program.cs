namespace prjOperatorOverloading
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Operator overloadinhg allows you to overload the way operators work, + = >< etc.
            //You can define what the operators should do when used with the objects of your class
            Students studentA = new Students(101, 50);
            Students studentB = new Students(102, 60);
            studentA = studentA + studentB; // Adding two students
            Console.WriteLine(studentA.getMarks());
            string strOutput = studentA > studentB; // Comparing students
            Console.WriteLine(strOutput);
            //Financial Transactions System -
            //and Image Processing System -  "+" is used to blend two images and "-" is used to find the difference between 2 images
        }
    }
}
