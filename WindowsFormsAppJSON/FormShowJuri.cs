using System.Linq;
using System.Windows.Forms;
using WindowsFormsAppJSON.DBCon;

namespace WindowsFormsAppJSON
{
    public partial class FormShowJuri : Form
    {
        public FormShowJuri()
        {
            InitializeComponent();
        }

        private void FormShowJuri_Load(object sender, System.EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            var ids = MainForm.JuriList;
            if (ids == null || ids.Count == 0)
            {
                MessageBox.Show("Список жюри пуст.");
                return;
            }

            // Можно одной выборкой
            var users = DBConst.model.User.Where(u => ids.Contains(u.ID)).ToList();

            foreach (var id in ids)
            {
                var u = users.FirstOrDefault(x => x.ID == id);
                if (u == null) continue;

                var uc = new UserControJuri();
                uc.Fill(u);
                flowLayoutPanel1.Controls.Add(uc);
            }
        }
    }
}
