namespace GroupProject1
{
//необходимо было скрыть предупреждения с этого файла, так как мешает смотреть предупреждения в других файлах. В будующем заккоментируй, если захочешь предупреждения исправить
#pragma warning disable CS8618 // Поле, не допускающее значения NULL, должно содержать значение, отличное от NULL, при выходе из конструктора. Рассмотрите возможность добавления модификатора "required" или объявления значения, допускающего значение NULL.

    class Article : IRateAndCopy
    {
        private Person author;
        /// <summary>
        /// Данные автора статьи
        /// </summary>
        /// <exception cref="ArgumentNullException">Если значение равно null</exception>
        public Person Author 
        {
            get => author;
            set=> author = value ?? throw new ArgumentNullException(nameof(value),"Автор не может быть пустышкой(ака Null-ик)");
        }
        private string title;
        /// <summary>
        /// Название статьи
        /// </summary>
        public string Title 
        { 
            get=> title;
            set => title = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Название статьи не может быть empty/hollow(пустой типо)")
                : value;

        }
        private double rating;
        /// <summary>
        /// Рейтинг статьи
        /// </summary>
        /// <value>Принимает значения от 0 до 10</value>
        /// <exception cref="ArgumentOutOfRangeException">Если рейтинг меньше 0 или больше 10</exception>
       
        public double Rating 
        {
            get => rating;
            set => rating = (value >= 0 && value <= 10)
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value),"Рейтинг от 0 до 10");

        }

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
   
        /// <returns>Полная копия объекта Article</returns>
        public object DeepCopy()
        {
            return new Article(
                (Person)Author.DeepCopy(),
                Title,
                Rating
            );
        }
    }
}
#pragma warning restore CS8618 // Поле, не допускающее значения NULL, должно содержать значение, отличное от NULL, при выходе из конструктора. Рассмотрите возможность добавления модификатора "required" или объявления значения, допускающего значение NULL.