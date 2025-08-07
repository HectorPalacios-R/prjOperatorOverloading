using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjOperatorOverloading
{
    public class Students
    {
        int intID, intFinalMarks;
        public Students()
        {
            intID = 0;
            intFinalMarks = 0;
        }
        public Students(int id, int finalMarks)
        {
            intID = id;
            intFinalMarks = finalMarks;
        }
        public String getMarks()
        {
            string strOutput = "Student ID: " + intID + "\n" +
                               "Student Marks: " + intFinalMarks;
            return strOutput;
        }
        public static Students operator +(Students studentA, Students studentB)
        {
            Students studentC = new Students();
            studentC.intID = studentA.intID + studentB.intID;
            studentC.intFinalMarks = studentA.intFinalMarks + studentB.intFinalMarks;
            return studentC;
        }
        public static Students operator +(Students studentA, int marks)
        {
            Students studentD = new Students();
            studentD.intID = studentA.intID;
            studentD.intFinalMarks = studentA.intFinalMarks + marks;
            return studentD;
        }
        public static String operator <(Students studentA, Students studentB)
        {
            if (studentA.intFinalMarks < studentB.intFinalMarks)
            {
                return "Student B has more marks than Student A.";
                
            }
            else if (studentA.intFinalMarks > studentB.intFinalMarks)
            {
                return "Student A has more marks than Student B.";
            }
            else
            {
                return "Both students have equal marks.";
            }
        }
        public static String operator >(Students studentA, Students studentB)
        {
            if (studentA.intFinalMarks < studentB.intFinalMarks)
            {
                return "Student A has less marks than Student B.";

            }
            else if (studentA.intFinalMarks > studentB.intFinalMarks)
            {
                return "Student B has less marks than Student A.";
            }
            else
            {
                return "Both students have equal marks.";
            }
        }
    }
}
