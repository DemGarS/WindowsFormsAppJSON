using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using WindowsFormsAppJSON.DBCon;

namespace WindowsFormsAppJSON
{
    public partial class FormAddActivity : Form
    {
        private readonly List<int> Id_Juri = new List<int>();

        public FormAddActivity()
        {
            InitializeComponent();
        }

        private void FormAddActivity_Load(object sender, EventArgs e)
        {
            eventBindingSource.DataSource = DBConst.model.Event.ToList();
            var users = DBConst.model.User.ToList();

            usersBindingSource.DataSource = users;
            usersBindingSource2.DataSource = users.ToList();

            // Настройка ComboBox (если не делали через "Задачи" в дизайнере)
            eventPlanIDComboBox.DisplayMember = "Title";
            eventPlanIDComboBox.ValueMember = "ID";
            eventPlanIDComboBox.DataSource = eventBindingSource;

            ModeratorComboBox.DisplayMember = "FIO";
            ModeratorComboBox.ValueMember = "ID";
            ModeratorComboBox.DataSource = usersBindingSource;

            juriComboBox.DisplayMember = "FIO";
            juriComboBox.ValueMember = "ID";
            juriComboBox.DataSource = usersBindingSource2;

            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.ShowUpDown = true;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonAddJuri_Click(object sender, EventArgs e)
        {
            if (juriComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите пользователя (жюри).");
                return;
            }

            int id = Convert.ToInt32(juriComboBox.SelectedValue);
            if (Id_Juri.Contains(id))
            {
                MessageBox.Show("Этот пользователь уже добавлен в жюри.");
                return;
            }

            Id_Juri.Add(id);
            labelJuriCount.Text = $"Жюри в списке: {Id_Juri.Count}";
        }

        private void buttonAddActivity_Click(object sender, EventArgs e)
        {
            var title = (titleTextBox.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите Title.");
                return;
            }

            if (!int.TryParse((dayTextBox.Text ?? "").Trim(), out var day) || day <= 0)
            {
                MessageBox.Show("Поле Day должно быть положительным числом.");
                return;
            }

            if (eventPlanIDComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите Event.");
                return;
            }

            if (ModeratorComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите Moderator.");
                return;
            }

            if (Id_Juri.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одного участника жюри (кнопка “Добавить жюри”).");
                return;
            }

            var activity = new Activity
            {
                Title = title,
                Day = day,
                Time = dateTimePicker1.Value.TimeOfDay,
                EventPlanID = Convert.ToInt32(eventPlanIDComboBox.SelectedValue),
                ModeratorID = Convert.ToInt32(ModeratorComboBox.SelectedValue),
                GroupsJury = JsonSerializer.Serialize(Id_Juri)
            };

            DBConst.model.Activity.Add(activity);
            DBConst.model.SaveChanges();

            MessageBox.Show("Активность добавлена!");
            Close();
        }
    }
}
