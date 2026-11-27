
using System;

namespace Wpf_1
{
    public class Book
    {
        private string title;
        private string author;
        private int publicationYear;

        public string Title
        {
            get { return title; }
        }

        public string Author
        {
            get { return author; }
        }

        public int PublicationYear
        {
            get { return publicationYear; }
        }

        public Book(string title, string author, int publicationYear)
        {
            this.title = title;
            this.author = author;
            this.publicationYear = publicationYear;
        }

        public int CalculateAge()
        {
            return DateTime.Today.Year - publicationYear;
        }

        public int CalculateDaysSincePublication()
        {
            DateTime publicationDate =
                new DateTime(publicationYear, 1, 1);

            return (DateTime.Today - publicationDate).Days;
        }
    }
}
