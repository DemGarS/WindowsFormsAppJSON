using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text.Json;

namespace WindowsFormsAppJSON.DBCon
{
    // Создаёт БД Festival при первом запуске + добавляет тестовые данные,
    // чтобы приложение сразу было удобно проверять.
    public class FestivalInitializer : CreateDatabaseIfNotExists<Model1>
    {
        protected override void Seed(Model1 context)
        {
            var ev = new Event { Title = "Festival 2026" };
            context.Event.Add(ev);

            var users = new List<User>
            {
                new User { SurName="Иванов", FirstName="Иван", Patronymic="Иванович", DateOfBirth=new DateTime(2000,1,1), GenderID=1 },
                new User { SurName="Петрова", FirstName="Анна", Patronymic="Сергеевна", DateOfBirth=new DateTime(2001,5,12), GenderID=2 },
                new User { SurName="Сидоров", FirstName="Павел", Patronymic="Алексеевич", DateOfBirth=new DateTime(1999,11,3), GenderID=1 },
                new User { SurName="Кузнецова", FirstName="Мария", Patronymic="Игоревна", DateOfBirth=new DateTime(2002,8,20), GenderID=2 },
            };
            context.User.AddRange(users);
            context.SaveChanges();

            // 1 активность по умолчанию (жюри: 2 человека)
            var juriIds = new List<int> { users[1].ID, users[2].ID };
            var activity = new Activity
            {
                Title = "Открытие",
                Day = 1,
                Time = new TimeSpan(10, 0, 0),
                EventPlanID = ev.ID,
                ModeratorID = users[0].ID,
                GroupsJury = JsonSerializer.Serialize(juriIds)
            };
            context.Activity.Add(activity);

            context.SaveChanges();
            base.Seed(context);
        }
    }
}
