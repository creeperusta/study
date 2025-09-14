using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace study
{
   public class teacherclasses
    {
        public string teachername;
        public string teachersurname;
        public string teachercity;
        public int teacherage;
        public teacherclasses(string name, string city, int age, string surname)
        {
            teachername = name;
            teachercity = city;
            teacherage = age;
            teachersurname = surname;
        }
    }
}
