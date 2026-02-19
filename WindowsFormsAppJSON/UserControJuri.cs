using System;
using System.Windows.Forms;
using WindowsFormsAppJSON.DBCon;

namespace WindowsFormsAppJSON
{
    public partial class UserControJuri : UserControl
    {
        public UserControJuri()
        {
            InitializeComponent();
        }

        public void Fill(User u)
        {
            if (u == null) return;

            userBindingSource.DataSource = u;
            labelName.Text = u.FIO;

            labelIdValue.Text = u.ID.ToString();
            labelDobValue.Text = u.DateOfBirth?.ToShortDateString() ?? "-";
            labelGenderValue.Text = u.GenderID?.ToString() ?? "-";
        }
    }
}
