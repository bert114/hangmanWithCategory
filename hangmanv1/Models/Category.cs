using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hangmanv1.Models
{

    public class Category
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Words { get; set; }

        public Category(string name, string description)
        {
            Name = name;
            Description = description;
            Words = new List<string>();
        }

        public string GetRandomWord()
        {
            var random = new Random();
            return Words[random.Next(Words.Count)];
        }
    }

    public class GameData
    {
        public List<Category> Categories { get; set; } = new();

        public GameData()
        {
            InitializeCategories();
        }

        private void InitializeCategories()
        {
            var animals = new Category("Animals", "Guess animal names");
            animals.Words.AddRange(new[] { "ELEPHANT", "GIRAFFE", "KANGAROO", "DOLPHIN", "PENGUIN",
                                          "BUTTERFLY", "CROCODILE", "RHINOCEROS", "PLATYPUS", "CHEETAH" });
            Categories.Add(animals);

            var countries = new Category("Countries", "Guess country names");
            countries.Words.AddRange(new[] { "CANADA", "BRAZIL", "AUSTRALIA", "JAPAN", "GERMANY",
                                            "EGYPT", "ITALY", "MEXICO", "THAILAND", "ARGENTINA" });
            Categories.Add(countries);

            var programming = new Category("Programming", "Guess programming terms");
            programming.Words.AddRange(new[] { "VARIABLE", "FUNCTION", "ALGORITHM", "DATABASE", "COMPILER",
                                              "FRAMEWORK", "INTERFACE", "INHERITANCE", "POLYMORPHISM", "ENCAPSULATION" });
            Categories.Add(programming);

            var movies = new Category("Movies", "Guess movie titles");
            movies.Words.AddRange(new[] { "INCEPTION", "TITANIC", "AVATAR", "JURASSIC", "GLADIATOR",
                                         "MATRIX", "CASABLANCA", "GOODFELLAS", "PULPFICTION", "INTERSTELLAR" });
            Categories.Add(movies);

            var food = new Category("Food", "Guess food items");
            food.Words.AddRange(new[] { "PIZZA", "SUSHI", "PASTA", "BURRITO", "CROISSANT",
                                       "GUACAMOLE", "LASAGNA", "HAMBURGER", "SANDWICH", "OMELETTE" });
            Categories.Add(food);
        }
    }
}
