# WindowsFormsAppJSON (готовый проект под методичку)

Этот проект повторяет лабораторную работу из методички
«Сериализация и десериализация JSON с помощью C#»:
- вывод данных `Activity`
- добавление новой `Activity`
- сериализация `GroupsJury` как JSON (`List<int>`)
- десериализация `GroupsJury` и показ карточек пользователей (UserControl) в `FormShowJuri`

## Что внутри
- EF6 Code First (контекст **Model1**, как в методичке)
- БД **Festival** создаётся автоматически при первом запуске (инициализатор `FestivalInitializer`)
- Скрипт `Festival.sql` приложен (если хотите создать БД вручную)

## Как запустить
1. Откройте `WindowsFormsAppJSON.sln` в Visual Studio.
2. Restore NuGet packages (обычно происходит автоматически при сборке).
3. Запустите проект.

### Если у вас не LocalDB, а .\SQLEXPRESS
Откройте `App.config` и поменяйте строку подключения `Model1`, например:

`Data Source=.\SQLEXPRESS;Initial Catalog=Festival;Integrated Security=True;MultipleActiveResultSets=True`

## Примечания по методичке
В методичке используется Database First + EDMX. Здесь сделано Code First, но:
- имена классов/сущностей и логика полностью совпадают (Model1, Activity, User, Event)
- `DBConst.model` — статический контекст
- JSON делается через `System.Text.Json`
