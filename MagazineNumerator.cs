using System.Collections;

namespace GroupProject1
{
    class MagazineNumerator : IEnumerator
    {
        private int currentIndex = -1;
        private List<Article> findedMagazine = new();

        /// <summary>
        /// Класс, предназначенный для перебора класса Magazine и выдачи всех редакторов журнала, которые не являются редактором издания
        /// </summary>
        public MagazineNumerator(Magazine magazine)
        {
            foreach(Article article in magazine.Articles)
            {
                bool isEditor = false;

                foreach(Person editor in magazine.Editors)
                    if(editor == article.Author)
                    {
                        isEditor = true;
                        break;
                    }

                if (!isEditor)
                    findedMagazine.Add(article);
            }
        }

        public object Current
        {
            get
            {
                if (currentIndex < 0 || currentIndex >= findedMagazine.Count)
                    throw new InvalidOperationException();
                return findedMagazine[currentIndex];
            }
        }
        public bool MoveNext()
        {
            currentIndex++;
            return currentIndex < findedMagazine.Count;
        }

        public void Reset() => currentIndex = -1;
        public void Dispose() { }
    }
}
