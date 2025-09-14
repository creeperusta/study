using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace study
{
    public partial class studying : Form
    {
        public studying()
        {
            InitializeComponent();
        }
        Random random = new Random();
        private void randomteacher_Click(object sender, EventArgs e)
        {
            int randomnumber = random.Next(1, 6);
            if (randomnumber == 1)
            {
                teacherclasses teacherclasses = new teacherclasses("John", "New York", 45, "Doe");
                nametxt.Text = teacherclasses.teachername;
                surnametxt.Text = teacherclasses.teachersurname;
                citytxt.Text = teacherclasses.teachercity;
                age.Text = teacherclasses.teacherage.ToString();
                classtxt.Text = "Math";
            }
            else if (randomnumber == 2)
            {
                teacherclasses teacherclasses = new teacherclasses("Jane", "Los Angeles", 38, "Smith");
                nametxt.Text = teacherclasses.teachername;
                surnametxt.Text = teacherclasses.teachersurname;
                citytxt.Text = teacherclasses.teachercity;
                age.Text = teacherclasses.teacherage.ToString();
                classtxt.Text = "Science";
            }
            else if (randomnumber == 3)
            {
                teacherclasses teacherclasses = new teacherclasses("Emily", "Chicago", 29, "Johnson");
                nametxt.Text = teacherclasses.teachername;
                surnametxt.Text = teacherclasses.teachersurname;
                citytxt.Text = teacherclasses.teachercity;
                age.Text = teacherclasses.teacherage.ToString();
                classtxt.Text = "History";
            }
            else if (randomnumber == 4)
            {
                teacherclasses teacherclasses = new teacherclasses("Michael", "Houston", 50, "Brown");
                nametxt.Text = teacherclasses.teachername;
                surnametxt.Text = teacherclasses.teachersurname;
                citytxt.Text = teacherclasses.teachercity;
                age.Text = teacherclasses.teacherage.ToString();
                classtxt.Text = "English";
            }
            else if (randomnumber == 5)
            {
                teacherclasses teacherclasses = new teacherclasses("Sarah", "Phoenix", 33, "Davis");
                nametxt.Text = teacherclasses.teachername;
                surnametxt.Text = teacherclasses.teachersurname;
                citytxt.Text = teacherclasses.teachercity;
                age.Text = teacherclasses.teacherage.ToString();
                classtxt.Text = "Art";
            }
            else
            {
                teacherclasses teacherclasses = new teacherclasses("David", "Philadelphia", 41, "Miller");
                nametxt.Text = teacherclasses.teachername;
                surnametxt.Text = teacherclasses.teachersurname;
                citytxt.Text = teacherclasses.teachercity;
                age.Text = teacherclasses.teacherage.ToString();
                classtxt.Text = "Physical Education";
            }
        }
    }
}
