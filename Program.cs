namespace GroupProject1
{
    internal class Program
    {
        static void Main()
        {
            Magazine magazine = new Magazine("Слонярский", Frequency.Weekly, new DateTime(2026, 12, 24), 1000);
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine($"magazine.Weekly  = {magazine[Frequency.Weekly]}");
            Console.WriteLine($"magazine.Monthly = {magazine[Frequency.Monthly]}");
            Console.WriteLine($"magazine.Yearly  = {magazine[Frequency.Yearly]}");

            magazine.Name = "Верблад месяц";
            magazine.Frequency = Frequency.Monthly;
            magazine.ReleaseDate = new DateTime(2026, 1, 1);
            magazine.ReleaseNum = 5000;
            magazine.Articles = new Article[]
            {
                new Article(new Person("Бичи", "Сонов", new DateTime(2004, 5, 15)), "Фантомные боли в области подозрительно широких дыр", 8.5),
                new Article(new Person("Биг", "Бобов", new DateTime(2001, 8, 22)), "Искусственный интелект", 9.2)
            };
            Console.WriteLine(magazine.ToString());


            magazine.AddArticles(
                new Article(new Person("Чарли", "Крик", new DateTime(1995, 3, 10)), "Пиф-Паф", 7.8),
                new Article(new Person("Усама", "Ладен", new DateTime(1988, 11, 30)), "Бам-бим", 8.0),
                new Article(new Person("Иван", "Золо", new DateTime(1992, 7, 4)), "Инструкция по ловле снарядов на сцене", 9.5)
            );
            Console.WriteLine(magazine.ToString());
        }
    }
}
