using System;
using System.Collections;
using System.Collections.Generic;

namespace pr
{
    enum Genre
    {
        Comedy,
        Horror,
        Adventure,
        Drama,
        Action,
        Fantasy,
        Thriller,
        SciFi
    }
    class Director : ICloneable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Director(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public object Clone()
        {
            return new Director(FirstName, LastName);
        }

        public override string ToString()
        {
            return FirstName + " " + LastName;
        }
    }
    class Movie : IComparable, ICloneable
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Director Director { get; set; }
        public string Country { get; set; }
        public Genre Genre { get; set; }
        public int Year { get; set; }
        public short Rating { get; set; }

        public Movie(string title, string description, Director director,
            string country, Genre genre, int year, short rating)
        {
            Title = title;
            Description = description;
            Director = director;
            Country = country;
            Genre = genre;
            Year = year;
            Rating = rating;
        }

        public int CompareTo(object obj)
        {
            Movie other = obj as Movie;

            if (other == null)
                return 1;

            return Year.CompareTo(other.Year);
        }

        public object Clone()
        {
            return new Movie(Title, Description,
                (Director)Director.Clone(), Country, Genre, Year, Rating);
        }

        public override string ToString()
        {
            return "Title: " + Title +
                   "\nDescription: " + Description +
                   "\nDirector: " + Director +
                   "\nCountry: " + Country +
                   "\nGenre: " + Genre +
                   "\nYear: " + Year +
                   "\nRating: " + Rating;
        }
    }
    class Cinema : IEnumerable<Movie>
    {
        private List<Movie> movies = new List<Movie>();
        private string address;

        public Cinema(string address)
        {
            this.address = address;
        }

        public void AddMovie(Movie movie)
        {
            movies.Add(movie);
        }

        public void Sort()
        {
            movies.Sort();
        }

        public void Sort(IComparer<Movie> comparer)
        {
            movies.Sort(comparer);
        }

        public IEnumerator<Movie> GetEnumerator()
        {
            return movies.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            return "Cinema address: " + address +
                   "\nNumber of movies: " + movies.Count;
        }
    }
    class CompareByRating : IComparer<Movie>
    {
        public int Compare(Movie x, Movie y)
        {
            return x.Rating.CompareTo(y.Rating);
        }
    }
    class CompareByYear : IComparer<Movie>
    {
        public int Compare(Movie x, Movie y)
        {
            return x.Year.CompareTo(y.Year);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("Kyiv, Khreshchatyk 1");

            Director director1 = new Director("Christopher", "Nolan");
            Director director2 = new Director("Steven", "Spielberg");
            Director director3 = new Director("James", "Cameron");

            Movie movie1 = new Movie(
                "Inception", "Dream within a dream",
                director1, "USA", Genre.SciFi, 2010, 9);

            Movie movie2 = new Movie(
                "Titanic", "Ship disaster",
                director3, "USA", Genre.Drama, 1997, 8);

            Movie movie3 = new Movie(
                "Jurassic Park", "Dinosaurs come to life",
                director2, "USA", Genre.Adventure, 1993, 9);

            Movie movie4 = new Movie(
                "Interstellar", "Space exploration",
                director1, "USA", Genre.SciFi, 2014, 10);

            cinema.AddMovie(movie1);
            cinema.AddMovie(movie2);
            cinema.AddMovie(movie3);
            cinema.AddMovie(movie4);

            Console.WriteLine(cinema);

            Console.WriteLine("\nAll movies:");

            foreach (Movie movie in cinema)
            {
                Console.WriteLine(movie);
                Console.WriteLine("--------------------");
            }

            Console.WriteLine("\nSort by year:");

            cinema.Sort();

            foreach (Movie movie in cinema)
            {
                Console.WriteLine(movie.Title + " - " + movie.Year);
            }

            Console.WriteLine("\nSort by rating:");

            cinema.Sort(new CompareByRating());

            foreach (Movie movie in cinema)
            {
                Console.WriteLine(movie.Title + " - " + movie.Rating);
            }

            Console.WriteLine("\nSort by year using comparer:");

            cinema.Sort(new CompareByYear());

            foreach (Movie movie in cinema)
            {
                Console.WriteLine(movie.Title + " - " + movie.Year);
            }

            Console.WriteLine("\nClone movie:");

            Movie clone = (Movie)movie1.Clone();

            Console.WriteLine(clone);
        }
    }
}