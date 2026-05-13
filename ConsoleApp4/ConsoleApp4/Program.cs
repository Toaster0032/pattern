using ConsoleApp4;
using System.Xml.Serialization;
Subscriptions subscriptions = new Subscriptions(SubState.FREE);
Movie movie1 = new MovieBuilder()
    .SetName("Грозовой Перевал")
    .SetGenre("Драма")
    .SetYear("2020")
    .SetRating("1")
    .SetQuality("4320")
    .Build();
Movie movie2 = new MovieBuilder()
    .SetName("Шепот Сердца")
    .SetGenre("Романтика")
    .SetYear("2007")
    .SetRating("5")
    .SetQuality("2160")
    .Build();
Movie movie3 = new MovieBuilder()
    .SetName("Молчание Ягнят")
    .SetGenre("Ужасы")
    .SetYear("2000")
    .SetRating("3")
    .SetQuality("1080")
    .Build();
Movie movie4 = new MovieBuilder()
    .SetName("Три Богатыря")
    .SetGenre("Комедия")
    .SetYear("2010")
    .SetRating("4")
    .SetQuality("1080")
    .Build();
Movie movie5 = new MovieBuilder()
    .SetName("Грозовой Перевал (1990)")
    .SetGenre("Драма")
    .SetYear("1990")
    .SetRating("5")
    .SetQuality("720")
    .Build();
Movie movie6 = new MovieBuilder()
    .SetName("Ходячий замок Хаула")
    .SetGenre("Романтика")
    .SetYear("2008")
    .SetRating("5")
    .SetQuality("1080")
    .Build();
List<Movie> movies = new List<Movie> { movie1, movie2, movie3, movie4, movie5, movie6 };
Console.WriteLine("Название Жанр Год выпуска Оценка Качество");
Console.WriteLine();
foreach (Movie movie in movies)
{
    Console.WriteLine(movie);
}
choice:
Console.WriteLine();
Console.WriteLine(@"Что хотите сделать?
1 - Выбрать фильм
2 - Отсортировать
3 - Изменить подписку");
var cc = Console.ReadLine();
switch (cc)
{
    case "1":
        Console.WriteLine("Напишите название фильма");
        string mv = Console.ReadLine();
        if ((movies.Where(x => x.Name == mv).First().Quality != "720") && subscriptions.Sub == SubState.FREE)
        {
            Console.WriteLine("Ошибка! Ваш уровень подписки не достаточен чтобы смотреть кино в таком качестве");
        }
        else if ((movies.Where(x => x.Name == mv).First().Quality == "4320") && subscriptions.Sub != SubState.PREMIUM)
        {
            Console.WriteLine("Ошибка! Ваш уровень подписки не достаточен чтобы смотреть кино в таком качестве");
        }
        else
        {
            movies.Where(x => x.Name == mv).First().MoviePrint();
        }
        break;
    case "2":
        var catalog = new MovieCatalog();
        Console.WriteLine(@"Функции фильтра:
1 - в  алфавитном порядке
2 - в обратном алфавитном порядке
3 - сначала старые
4 - сначала новые
5 - сначала хорошие
6 - сначала плохие");
        var c = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Название Жанр Год выпуска Оценка Качество");
        Console.WriteLine();
        switch (c)
        {
            case "1":
                catalog.SetSortStrategy(new SortByNamesAsc());
                var bna = catalog.GetSortedProducts(movies);
                foreach (Movie movie in bna)
                {
                    Console.WriteLine(movie);
                }
                break;
            case "2":
                catalog.SetSortStrategy(new SortByNamesDesc());
                var bnd = catalog.GetSortedProducts(movies);
                foreach (Movie movie in bnd)
                {
                    Console.WriteLine(movie);
                }
                break;
            case "3":
                catalog.SetSortStrategy(new SortByYearAsc());
                var bya = catalog.GetSortedProducts(movies);
                foreach (Movie movie in bya)
                {
                    Console.WriteLine(movie);
                }
                break;
            case "4":
                catalog.SetSortStrategy(new SortByYearDesc());
                var byd = catalog.GetSortedProducts(movies);
                foreach (Movie movie in byd)
                {
                    Console.WriteLine(movie);
                }
                break;
            case "5":
                catalog.SetSortStrategy(new SortByQualityAsc());
                var bqa = catalog.GetSortedProducts(movies);
                foreach (Movie movie in bqa)
                {
                    Console.WriteLine(movie);
                }
                break;
            case "6":
                catalog.SetSortStrategy(new SortByQualityDesc());
                var bqd = catalog.GetSortedProducts(movies);
                foreach (Movie movie in bqd)
                {
                    Console.WriteLine(movie);
                }
                break;
        
        
        }
        goto choice;
    case "3":
        Console.WriteLine(@"Выберите подписку
1 - Бесплатная
2 - Стандартная
3 - Премиальная");
        var sub = Console.ReadLine();
        switch (sub)
        {
            case "1":
                if (subscriptions.Sub == SubState.FREE)
                {
                    Console.WriteLine("Ошибка! Ваш уровень подписки уже является таковым.");
                }
                else
                {
                    subscriptions.Sub = SubState.FREE;
                }
                goto choice;
            case "2":
                if (subscriptions.Sub == SubState.STANDARD)
                {
                    Console.WriteLine("Ошибка! Ваш уровень подписки уже является таковым.");
                }
                else
                {
                    subscriptions.Sub = SubState.STANDARD;
                }
                goto choice;
            case "3":
                if (subscriptions.Sub == SubState.PREMIUM)
                {
                    Console.WriteLine("Ошибка! Ваш уровень подписки уже является таковым.");
                }
                else
                {
                    subscriptions.Sub = SubState.PREMIUM;
                }
                goto choice;
        }
        goto choice;
    default: goto choice;
}
