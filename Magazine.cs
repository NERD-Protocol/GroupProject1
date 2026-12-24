using System.Diagnostics.Contracts;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace GroupProject1
{
    class Magazine
    {
        private string name = "unknown";
        private Frequency frequency = Frequency.Weekly;
        private DateTime releaseDate = DateTime.Now.Date;
        private int releaseNum = 0;
        private Article[] articleList = Array.Empty<Article>();

        #region свойства

        /// <summary>
        /// Принимает любое строковое значение, кроме null или если строка пустая
        /// </summary>
        /// <returns>Строку с именем журнала</returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        public string Name
        {
            get => name;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value), "Значение равно null");
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Вводимое значение является пустой строкой");
                name = value;
            }
        }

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
        /// Показывает дату выхода журнала
        /// </summary>
        public DateTime ReleaseDate
        {
            get => releaseDate;
            set => releaseDate = value.Date;
        }

        /// <summary>
        /// Показывает тираж журнала
        /// </summary>
        /// <value>Любое <see cref="int"/> положительное число, включая ноль</value>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public int ReleaseNum
        {
            get => releaseNum;
            set
            {
                if (value >= 0)
                    releaseNum = value;
                else
                    throw new ArgumentOutOfRangeException(nameof(value),"Тираж не может быть отрицательным");
            }
        }


        /// <summary>
        /// Выдаёт ссылку на массив статей в журнале
        /// </summary>
        /// <value>Любая не null ссылка</value>
        /// <exception cref="ArgumentNullException"></exception>
        //Распять это недорозумение на кресте в знак покаяния за такой грех и пускай данный позор будет смыт его кровью.
        public Article[] Articles
        {
            get => articleList;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value), "null недопустим для присвоение массиву");
                articleList = value;
            }
        }

        /// <summary>
        /// Возвращает средний рейтинг всех статей
        /// </summary>
        public double AverageRating
        {
            get
            {
                if (articleList.Length == 0)
                    return 0;

                double AvRating = 0;
                for (int i = 0; i < articleList.Length; i++)
                    AvRating += articleList[i].Rating;
                return AvRating / articleList.Length;
            }
        }
        
        private string FriquencyToString => frequency switch
        {
            Frequency.Weekly => "еженедельная",
            Frequency.Monthly => "ежемесячная",
            Frequency.Yearly => "ежегодная",
            _ => "null"
        };
        #endregion

        /// <summary>
        /// Инициализирует поля значениями по умолчанию
        /// </summary>
        /// <returns>Журнал с именем unknowns, еженедельной частотой выхода, вышедший сегодня, не создав ни единого журнала и не имея статей внутри его</returns>
        public Magazine() { }

        /// <summary>
        /// Создаёт журнал с параметрами
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public Magazine(string name, Frequency frequency, DateTime releaseDate, int releaseNum)
        {
            Name = name;
            Frequency = frequency;
            ReleaseDate = releaseDate;
            ReleaseNum = releaseNum;
        }

        /// <summary>
        /// Сравнивает текущую частоту с частотой, которую ввели как индекс
        /// </summary>
        /// <returns>true, если совпадают, иначе false</returns>
        public bool this[Frequency other] => frequency == other;

        /// <summary>
        /// Добавляет статьи в текущий массив
        /// </summary>
        public void AddArticles(params Article[] articles)
        {
            int bufLength = articleList.Length;

            Array.Resize(ref articleList, bufLength + articles.Length);
            Array.Copy(articles, 0, articleList, bufLength, articles.Length);
        }

        /// <summary>
        /// Метод создания строки со всеми данными полей
        /// </summary>
        /// <returns>Полная строка с именем, частотой выхода, датой выхода, тиражом и списком статей в журнале</returns>
        public override string ToString()
        {
            string result = $"Имя журнала: {name}, частота выхода {FriquencyToString}, дата выхода: {releaseDate.Date}, тираж: {releaseNum}.\nСписок статей в журнале:\n";

            foreach (Article i in articleList)
                result += i.ToString() + '\n';

            return result;
        }

        /// <summary>
        /// Сокращённый метод вывода строки с информацией о полях
        /// </summary>
        /// <returns>Строка с именем, частотой выхода, датой выхода, тиражом и средним рейтингом</returns>
        public virtual string ToShortString() => $"Имя журнала: {name}, частота выхода {FriquencyToString}, дата выхода: {releaseDate.Date}, тираж: {releaseNum}, средняя оценка: {AverageRating}";
    }
}