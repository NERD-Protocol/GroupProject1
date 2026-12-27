namespace GroupProject1
{
    class Person
    {
        private string name = "John";
        private string surName = "Doe";
        private DateTime birthday = DateTime.Today.Date;

        #region свойства
        /// <summary>
        /// Принимает любое строковое значение, кроме null или если строка пустая
        /// </summary>
        /// <returns>Строку с именем человека</returns>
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
        /// Принимает любое строковое значение, кроме null или если строка пустая
        /// </summary>
        /// <returns>Строку с фамилией человека</returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        public string SurName
        {
            get => surName;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value), "Значение равно null");
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Вводимое значение является пустой строкой");
                surName = value;
            }
        }

        /// <summary>
        /// Принимает дату, беря только только день, месяц и год
        /// </summary>
        /// <returns>Дату дня рождения человека</returns>
        public DateTime Birthday
        {
            get => birthday;
            set => birthday = value.Date;
        }

        /// <summary>
        /// Принимает год и записывает его в год рождения
        /// </summary>
        /// <value>Принимает значения от 1 до 9999</value>
        /// <returns>Год рождения в формате <see cref="int"/></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public int BirthdayYear
        {
            get => birthday.Year;
            set
            {
                if (value < 1 || value > 9999)
                    throw new ArgumentOutOfRangeException(nameof(value), "Год не может быть меньше 1 и больше 9999");

                int day = birthday.Day;
                if (birthday.Month == 2 && day == 29 && !DateTime.IsLeapYear(value))
                    throw new ArgumentOutOfRangeException(nameof(value), "Только в високостном годе может быть 29 февраля");

                birthday = new(value, birthday.Month, day);
            }
        }
        #endregion

        /// <summary>
        /// Создаёт человека с базовыми параметрами
        /// </summary>
        /// <returns>Человек с именем John, фамилией Doe и сегоднешним днём рождения</returns>
        public Person() { }

        /// <summary>
        /// Создаёт человека с параметрами
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        public Person(string name, string surName, DateTime birthday)
        {
            Name = name;
            SurName = surName;
            Birthday = birthday;
        }

        /// <summary>
        /// Метод создания строки со всеми данными полей
        /// </summary>
        /// <returns>Полная строка с именем, фамилией и датой рождения</returns>
        public override string ToString() => $"Имя человека: {Name}, фамилия: {SurName}, дата рождения: {Birthday.Date}";

        /// <summary>
        /// Метод сокращённого вывода фамилии и имени
        /// </summary>
        /// <returns>строка только имени и фамилии</returns>
        public virtual string ToShortString() => $"{Name} {SurName}";

        /// <summary>
        /// Сравнивает текущий объект с переданным объектом.
        /// Объекты считаются равными, если совпадают имя,
        /// фамилия и дата рождения.
        /// </summary>
        /// <returns>true, если объекты равны, иначе false</returns>
        public override bool Equals(object? obj) //Нулик трабл шутинг пиф паф бим бим бам бам
        {
            if (obj is not Person person)
                return false;

            return Name == person.Name
                && SurName == person.SurName
                && Birthday == person.Birthday;
        }

        /// <returns>Хэш-код объекта</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Name, SurName, Birthday);
        }

        public static bool operator ==(Person left, Person right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(Person left, Person right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Создаёт полную копию текущего объекта Person.
        /// </summary>
        /// <returns>Новый объект Person</returns>
        public object DeepCopy()
        {
            return new Person(Name, SurName, Birthday);
        }
    }
}
