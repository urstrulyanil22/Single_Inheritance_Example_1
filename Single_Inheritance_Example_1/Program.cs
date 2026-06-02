using Single_Inheritance_Example_1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Single_Inheritance_Example_1
{
    class Student
    {
        int sid;
        string sname;
        string college;

        public Student(int sid, string sname, string college)
        {
            this.sid = sid;
            this.sname = sname;
            this.college = college;
        }

        public void StudentDisplay()
        {
            Console.WriteLine("Student Id is: " + sid);
            Console.WriteLine("Student Name is: " + sname);
            Console.WriteLine("Student College is: " + college);
        }
    }

    class College : Student
    {
        int cid;
        string caddress;
        long cnum;

        public College(int cid, string caddress, long cnum)
            : base(1, "Anil Kumar", "Andhra University")
        {
            this.cid = cid;
            this.caddress = caddress;
            this.cnum = cnum;
        }

        public void CollegeDisplay()
        {
            Console.WriteLine("College Id is: " + cid);
            Console.WriteLine("College Address is: " + caddress);
            Console.WriteLine("College Number is: " + cnum);

            base.StudentDisplay();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            College c = new College(1231, "Vishakhapatnam", 12345678);

            c.CollegeDisplay();

            Console.ReadLine();
        }
    }
}
