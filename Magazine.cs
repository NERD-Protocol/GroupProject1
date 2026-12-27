using System.Collections;

namespace GroupProject1
{
    class Magazine : Edition, IRateAndCopy, IEnumerable
    {
        private double rating = 0;
        private Frequency frequency = Frequency.Weekly;
        private ArrayList editorsList = new();
        private ArrayList articlesList = new();

        #region свойства

        /// <summary>
        /// Показывает частоту выхода журнала
        /// <para>
        /// Виды: <br/>
        /// <see cref="Frequency.Weekly"/> - еженедельно <br/>
        /// <see cref="Frequency.Monthly"/> - ежемесячно <br/>
        /// <see cref="Frequency.Yearly"/> - ежегодно
        /// </para>
        /// </summary>
        public Frequency Frequency { get => frequency; set => frequency = value; }

        /// <summary>
        /// Выдаёт ссылку на список статей в журнале
        /// </summary>
        /// <value>Любая не <see langword="null"/> ссылка</value>
        /// <exception cref="ArgumentNullException"></exception>
        //Распять это недорозумение на кресте в знак покаяния за такой грех и пускай данный позор будет смыт его кровью.
        public ArrayList Articles
        {
            get => articlesList;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value), "null недопустим для присвоение массиву");
                articlesList = value;
            }
        }

        /// <summary>
        /// Выдаёт ссылку на список редакторов в журнале
        /// </summary>
        /// <value>Любая не <see langword="null"/> ссылка</value>
        /// <exception cref="ArgumentNullException"></exception>
        //О, а это тоже распять надо
        public ArrayList Editors
        {
            get => editorsList;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value), "null недопустим для присвоение массиву");
                editorsList = value;
            }
        }

        /// <summary>
        /// Возвращает средний рейтинг всех статей
        /// </summary>
        public double AverageRating
        {
            get
            {
                if (articlesList.Count == 0)
                    return 0;

                double AvRating = 0;
                for (int i = 0; i < articlesList.Count; i++)
                {
                    if (articlesList[i] is not Article || articlesList[i] is null) continue;
                    Article buf = (Article)articlesList[i]!;
                    AvRating += buf.Rating;
                }

                return AvRating / articlesList.Count;
            }
        }

        /// <summary>
        /// Возвращает рейтинг журнала
        /// </summary>
        /// <value>Принимает <see langword="double"/> значения от 0 до 10</value>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public double Rating
        {
            get => rating;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentOutOfRangeException(nameof(value), "Рейтинг имеет диапазон от 0 до 10");
                rating = value;
            }
        }

        /// <summary>
        /// Свойство для возврата или записи объекта Edition внутрь Magazine <br/>
        /// При введении Edition объект перезапишет все поля, которые были в Edition
        /// </summary>
        /// <returns>Объект Edition с данными Magazine</returns>
        /// <exception cref="ArgumentNullException"></exception>
        public Edition Edition
        {
            get => new(Name, ReleaseDate, ReleaseNum);
            set
            {
                if(value is null) throw new ArgumentNullException(nameof(value), "Не допускается null в запись edition");
                Name = value.Name;
                ReleaseDate = value.ReleaseDate;
                ReleaseNum = value.ReleaseNum;
            }
        }

        private string FrequencyToString => frequency switch
        {
            Frequency.Weekly => "еженедельная",
            Frequency.Monthly => "ежемесячная",
            Frequency.Yearly => "ежегодная",
            _ => "null"
        };
        #endregion //Конец свойств//

        /// <summary>
        /// Инициализирует поля значениями по умолчанию
        /// </summary>
        /// <returns>Журнал с именем unknowns, еженедельной частотой выхода, вышедший сегодня, с рейтингом 0, не создав ни единого журнала и не имея статей внутри его</returns>
        public Magazine() : base() { }

        /// <summary>
        /// Создаёт журнал с параметрами
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public Magazine(string name, Frequency frequency, DateTime releaseDate, int releaseNum, double rating) : base(name, releaseDate, releaseNum)
        {
            Frequency = frequency;
            Rating = rating;
        }

        /// <summary>
        /// Сравнивает текущую частоту с частотой, которую ввели как индекс
        /// </summary>
        /// <returns><see langword="true"/>, если совпадают, иначе <see langword="false"/></returns>
        public bool this[Frequency other] => frequency == other;

        /// <summary>
        /// Добавляет статьи в текущий массив
        /// </summary>
        public void AddArticles(params Article[] articles)
        {
            if (articles is null) return;
            foreach (Article article in articles)
                articlesList.Add(article);
        }

        /// <summary>
        /// Добавляет людей в текущий массив
        /// </summary>
        public void AddEditors(params Person[] editors)
        {
            if (editors is null) return;
            foreach (Person editor in editors)
                editorsList.Add(editor);
        }

        /// <summary>
        /// Метод создания строки со всеми данными полей
        /// </summary>
        /// <returns>Полная строка с именем, частотой выхода, датой выхода, тиражом и списком статей в журнале и её редакторов</returns>
        public override string ToString()
        {
            string result = base.ToString() + $", частота выхода {FrequencyToString}.\nСписок статей в журнале:\n";

            foreach (Article i in articlesList)
                result += i.ToString() + '\n';

            result += "\nСписок редакторов журнала:\n";

            foreach (Person i in editorsList)
                result += i.ToString() + '\n';

            return result;
        }

        /// <summary>
        /// Сокращённый метод вывода строки с информацией о полях
        /// </summary>
        /// <returns>Строка с именем, частотой выхода, датой выхода, тиражом и средним рейтингом</returns>
        public virtual string ToShortString() => base.ToString() + $", частота выхода {FrequencyToString}, средняя оценка: {AverageRating}";

        /// <summary>
        /// Создаёт объект, копирующий всю информацию этого объекта
        /// </summary>
        public override object DeepCopy()
        {
            Magazine copy = new Magazine(Name, Frequency, ReleaseDate, ReleaseNum, Rating);

            foreach (Article i in articlesList)
                copy.articlesList.Add(i.DeepCopy());

            foreach (Person i in editorsList)
                copy.editorsList.Add(i.DeepCopy());

            return copy;
        }

        public IEnumerator GetEnumerator() => new MagazineNumerator(this);
        
        /// <summary>
        /// Метод, перебирающий рейтинги через итератор с определённым условием
        /// </summary>
        /// <returns>Все рейтинги, которые больше введённого числа <paramref name="rating"/></returns>
        public IEnumerable<Article> RatingGreaterThan(double rating)
        {
            foreach (Article i in articlesList)
                if (i.Rating > rating)
                    yield return i;
        }


        /// <summary>
        /// Метод, перебирающий имена статей через итератор с определённым условием
        /// </summary>
        /// <returns>Все статьи, которые которые имеют подстроку <paramref name="substring"/></returns>
        public IEnumerable<Article> ContainsSubstring(string substring)
        {
            foreach (Article i in articlesList)
                if (i.Title.Contains(substring))
                    yield return i;
        }

        /// <summary>
        /// Метод, выдающий перечисление только тех статей, редакторы которых равны с редакторами журнала
        /// </summary>
        /// <returns>Всех редакторов, которые являются редакторами из статей</returns>
        public IEnumerable ArticlesByEditors()
        {
            foreach (Article article in articlesList)
                foreach (Person editor in editorsList)
                    if (article.Author == editor)
                    {
                        yield return article;
                        break;
                    }
        }

        /// <summary>
        /// Метод, выдающий перечисление только тех статей, редакторы которых не равны с редакторами журнала
        /// </summary>
        /// <returns>Всех редакторов, которые не являются редакторами из статей</returns>
        public IEnumerable EditorsWithoutArticles()
        {
            foreach(Person editor in editorsList)
            {
                bool hasArticle = false;
                foreach(Article article in articlesList)
                    if(article.Author == editor)
                    {
                        hasArticle = true;
                        break;
                    }
                if (!hasArticle)
                    yield return editor;
            }
        }
    }
}