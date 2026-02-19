using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using WindowsFormsAppJSON.DBCon;

namespace WindowsFormsAppJSON
{
    public partial class MainForm : Form
    {
        public static List<int> JuriList = new List<int>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ReloadActivityGrid();
        }

        private void ReloadActivityGrid()
        {
            activityBindingSource.DataSource = DBConst.model.Activity.ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var f = new FormAddActivity())
            {
                f.ShowDialog();
            }

            ReloadActivityGrid();
        }

        private void buttonShowJuri_Click(object sender, EventArgs e)
        {
            var selected = activityBindingSource.Current as Activity;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись в таблице Activity.");
                return;
            }

            if (string.IsNullOrWhiteSpace(selected.GroupsJury))
            {
                MessageBox.Show("Поле GroupsJury пустое.");
                return;
            }

            try
            {
                JuriList = JsonSerializer.Deserialize<List<int>>(selected.GroupsJury) ?? new List<int>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка десериализации GroupsJury:\n" + ex.Message);
                return;
            }

            using (var f = new FormShowJuri())
            {
                f.ShowDialog();
            }
        }
    }
}
