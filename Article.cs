using System;

namespace GroupProject1
{
    class Article
    {
        public Person Author { get; set; }

        /// <summary>
        /// Название статьи
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Рейтинг статьи
        /// </summary>
        public double Rating { get; set; }

        /// <summary>
        /// Конструктор без параметров, инициализирующий все свойства класса некоторыми значениями по умолчанию
        /// </summary>
        public Article()
        {
            Author = new Person();
            Title = "Новая статья";
            Rating = 0.0;
        }

        /// <summary>
        /// Конструктор с параметрами для инициализации всех свойств класса
        /// </summary>
        public Article(Person author, string title, double rating)
        {
            Author = author;
            Title = title;
            Rating = rating;
        }

        /// <summary>
        /// Перегруженная версия метода для формирования строки со значениями всех свойств
        /// </summary>
        /// <returns>Строка с данными автор названием и рейтингом</returns>
        public override string ToString()
        {
            return $"Автор: {Author.ToShortString()}, Название: \"{Title}\", Рейтинг: {Rating:F1}";
        }
    }
}
// Рейтинг от 0 до 10, имя валидацию на Null/пустую строку, 