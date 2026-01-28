using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3._3
{

    enum Monthofadmission
    {
        Jan =1,
        Feb,
        March ,
        April ,
        May,
        June,
        July ,
        August,
        September ,
        October ,
        November ,
        December,
    }

   
    internal class Student
    {
        public int StudentID {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }

        public double GPA {  get; set; }

        public Monthofadmission Monthofadmission { get; set; }
    }
}
