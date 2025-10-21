using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }

        public Book(string title, string author, string genre)
        {
            this.Title = title;
            this.Author = author;
            this.Genre = genre;
        }

        public override string ToString() 
        {
            return $"Title: {this.Title}\nAuthor: {this.Author}\nGenre: {this.Genre}\n";
        }
    }
}
