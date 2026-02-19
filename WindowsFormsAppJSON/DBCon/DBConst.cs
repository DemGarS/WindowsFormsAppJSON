using System.Data.Entity;

namespace WindowsFormsAppJSON.DBCon
{
    public static class DBConst
    {
        public static Model1 model;

        static DBConst()
        {
            Database.SetInitializer(new FestivalInitializer());
            model = new Model1();

            // Создаём БД и таблицы при первом запуске
            model.Database.Initialize(false);
        }
    }
}
