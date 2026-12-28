using System.Collections;

namespace GroupProject1
{
    internal class Program
    {
        static void Main()
        {
            Magazine magazinept1 = new Magazine("Слонярский", Frequency.Weekly, new DateTime(2026, 12, 24), 1000, 9.1);
            Console.WriteLine(magazinept1.ToShortString());

            Console.WriteLine($"magazine.Weekly  = {magazinept1[Frequency.Weekly]}");
            Console.WriteLine($"magazine.Monthly = {magazinept1[Frequency.Monthly]}");
            Console.WriteLine($"magazine.Yearly  = {magazinept1[Frequency.Yearly]}");

            magazinept1.Name = "Верблад месяц";
            magazinept1.Frequency = Frequency.Monthly;
            magazinept1.ReleaseDate = new DateTime(2026, 1, 1);
            magazinept1.ReleaseNum = 5000;
            magazinept1.Rating = 7.5;
            magazinept1.Articles = new ArrayList
            {
                new Article(new Person("Бичи", "Сонов", new DateTime(2004, 5, 15)), "Фантомные боли в области подозрительно широких дыр", 8.5),
                new Article(new Person("Биг", "Бобов", new DateTime(2001, 8, 22)), "Искусственный интелект", 9.2)
            };
            magazinept1.Editors = new ArrayList
            {
                new Person("Биг", "Бобов", new DateTime(2001, 8, 22))
            };
            Console.WriteLine(magazinept1.ToString());


            magazinept1.AddArticles(
                new Article(new Person("Чарли", "Крик", new DateTime(1995, 3, 10)), "Пиф-Паф", 7.8),
                new Article(new Person("Усама", "Ладен", new DateTime(1988, 11, 30)), "Бам-бим", 8.0),
                new Article(new Person("Иван", "Золо", new DateTime(1992, 7, 4)), "Инструкция по ловле снарядов на сцене", 9.5)
            );
            Console.WriteLine(magazinept1.ToString());

            Edition edition1 = new Edition("Наука", new DateTime(2026, 12, 1), 1000);
            Edition edition2 = new Edition("Наука", new DateTime(2026, 12, 1), 1000);
            Console.WriteLine($"Ссылки равны: {ReferenceEquals(edition1, edition2)}");
            Console.WriteLine($"Объекты равны: {edition1 == edition2}");
            Console.WriteLine($"Хэш-код первого объекта: {edition1.GetHashCode()}");
            Console.WriteLine($"Хэш-код второго объекта: {edition2.GetHashCode()}");

            try
            {
                edition1.ReleaseNum = -5;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Magazine magazine = new Magazine("Мир технологий", Frequency.Monthly, new DateTime(2026, 12, 24), 5000, 8.5);

            Person author1 = new Person("Иван", "Петров", new DateTime(1992, 7, 4));
            Person author2 = new Person("Анна", "Смирнова", new DateTime(2001, 8, 22));
            Person editor = new Person("Олег", "Сидоров", new DateTime(1988, 11, 30));

            magazine.AddArticles(
                new Article(author1, "Искусственный интеллект", 9.2),
                new Article(author2, "Квантовые компьютеры", 7.8),
                new Article(editor, "Интеллект роботов", 6.5)
            );
            magazine.AddEditors(
                editor,
                new Person("Мария", "Козлова", new DateTime(1995, 3, 10))
            );
            Console.WriteLine(magazine.ToString());
            Console.WriteLine(magazine.Edition);

            Magazine copy = (Magazine)magazine.DeepCopy();

            magazine.Name = "Новое название";
            magazine.ReleaseNum = 100;
            magazine.Frequency = Frequency.Yearly;

            Article firstArticle = (Article)magazine.Articles[0]!;
            firstArticle.Title = "Изменённая статья";
            firstArticle.Rating = 3.0;
            firstArticle.Author.Name = "Пётр";

            Person firstEditor = (Person)magazine.Editors[0]!;
            firstEditor.SurName = "Новиков";

            Console.WriteLine("Копия:");
            Console.WriteLine(copy.ToString());
            Console.WriteLine("Исходный объект:");
            Console.WriteLine(magazine.ToString());

            double minRating = 7.0;
            Console.WriteLine($"Статьи с рейтингом больше {minRating}:");
            foreach (Article article in copy.RatingGreaterThan(minRating))
                Console.WriteLine(article);

            string substring = "нтеллект";
            Console.WriteLine($"Статьи, в названии которых есть \"{substring}\":");
            foreach (Article article in copy.ContainsSubstring(substring))
                Console.WriteLine(article);
        }
    }
}
