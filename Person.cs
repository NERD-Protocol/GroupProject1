namespace GroupProject1
{
    class Person
    {
        private string name = "John";
        private string surName = "Doe";
        private DateTime birthday = DateTime.Today.Date;

        #region свойства
        /// <summary>
        /// Принимает любое значение string, кроме null или если строка пустая
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        public string Name
        {
            get => name;
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Вводимое значение пустое");
                else
                    name = value;
            }
        }

        /// <summary>
        /// Принимает любое значение string, кроме null или если строка пустая
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        public string SurName
        {
            get => surName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Вводимое значение пустое");
                else
                    surName = value;
            }
        }

        /// <summary>
        /// Принимает дату, беря только только день, месяц и год
        /// </summary>
        public DateTime Birthday
        {
            get => birthday;
            set => birthday = value.Date;
        }

        /// <summary>
        /// Принимает год и записывает его в год рождения
        /// </summary>
        /// <value>Принимает значения от 1 до 9999</value>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public int BirthdayYear
        {
            get => birthday.Year;
            set
            {
                if (value < 1 || value > 9999)
                    throw new ArgumentException("Год должен быть четырёхзначным");

                int day = birthday.Day;
                if (birthday.Month == 2 && day == 29 && !DateTime.IsLeapYear(value))
                    throw new ArgumentOutOfRangeException(nameof(value), "Только в високостном годе может быть 29 февраля");

                birthday = new(value, birthday.Month, day);
            }
        }
        #endregion

        public Person() { }

        public Person(string name, string surName, DateTime birthday)
        {
            Name = name;
            SurName = surName;
            Birthday = birthday;
        }

        public override string ToString() => $"Имя человека: {Name}, фамилия: {SurName}, дата рождения: {Birthday.Date}";
        /// <summary>
        /// Метод сокращённого вывода фамилии и имени
        /// </summary>
        /// <returns>строка только имени и фамилии</returns>
        public virtual string ToShortString() => $"{Name} {SurName}";
    }
}
