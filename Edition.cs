namespace GroupProject1
{
    class Edition
    {
        protected string name = "unknown";
        protected DateTime releaseDate = DateTime.Now.Date;
        protected int releaseNum = 0;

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
                    throw new ArgumentOutOfRangeException(nameof(value), "Тираж не может быть отрицательным");
            }
        }

        #endregion

        /// <summary>
        /// Создаёт пустой объект издания
        /// </summary>
        /// <returns>Объект с именем unknown, сегоднегшнего выхода, не создав ни единого издания</returns>
        public Edition() { }

        /// <summary>
        /// Создаёт издание с параметрами
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public Edition(string name, DateTime releaseDate, int releaseNum)
        {
            Name = name;
            ReleaseDate = releaseDate;
            ReleaseNum = releaseNum;
        }

        /// <summary>
        /// Создаёт объект, копирующий всю информацию этого объекта
        /// </summary>
        public virtual object DeepCopy() => new Edition(name, releaseDate, releaseNum);

        /// <summary>
        /// Сравнивает текущий обхект с вводимым по всем своим полям (имени, даты выпуска и количество выпущенных копий)
        /// </summary>
        /// <returns><see langword="true"/> если все поля одинаковы по значению, иначе <see langword="false"/></returns>
        public override bool Equals(object? obj)
        {
            if (obj is null || obj is not Edition) return false;
            Edition buf = (Edition)obj;
            return buf.Name == Name && buf.ReleaseDate == ReleaseDate && buf.ReleaseNum == ReleaseNum;
        }

        /// <summary>
        /// Оператор. Сравнивает текущий обхект с вводимым по всем своим полям (имени, даты выпуска и количество выпущенных копий)
        /// </summary>
        /// <returns><see langword="true"/> если все поля одинаковы по значению, иначе <see langword="false"/></returns>
        public static bool operator ==(Edition x, Edition y) => x.Equals(y);

        /// <summary>
        /// Оператор. Сравнивает текущий обхект с вводимым по всем своим полям (имени, даты выпуска и количество выпущенных копий)
        /// </summary>
        /// <returns><see langword="false"/> если все поля одинаковы по значению, иначе <see langword="true"/></returns>
        public static bool operator !=(Edition x, Edition y) => !x.Equals(y);

        /// <summary>
        /// Метод возврата хэша объекта
        /// </summary>
        public override int GetHashCode() => HashCode.Combine(Name, ReleaseDate, ReleaseNum);

        /// <summary>
        /// Метод создания строки со всеми данными полей
        /// </summary>
        /// <returns>Полная строка с именем датой выхода, тиражом</returns>
        public override string ToString() => $"Имя журнала: {name}, дата выхода: {releaseDate.Date}, тираж: {releaseNum}";
    }
}
