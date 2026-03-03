using System;
using System.Collections.Generic;
using System.Linq;

namespace Module8Challenge
{
    public class Program
    {
        // Main entry point of the program
        public static void Main(string[] args)
        {
            // Create a list to hold VideoGame objects
            List<VideoGame> games = new List<VideoGame>();

            // Add video games to the list using object initializers
            games.Add(new VideoGame { Name = "Super Mario Bros.", Genre = "Platform", Rating = 4.5 });
            games.Add(new VideoGame { Name = "The Legend of Zelda", Genre = "Adventure", Rating = 4.8 });
            games.Add(new VideoGame { Name = "Call of Duty", Genre = "Shooter", Rating = 3.9 });
            games.Add(new VideoGame { Name = "Minecraft", Genre = "Sandbox", Rating = 4.2 });
            games.Add(new VideoGame { Name = "Tetris", Genre = "Puzzle", Rating = 4.1 });
            games.Add(new VideoGame { Name = "Fortnite", Genre = "Battle Royale", Rating = 3.8 });

            // LINQ query to select games with a rating of 4 or higher
            var topRatedGames = (from game in games
                                 where game.Rating >= 4
                                 select game).ToList();

            // LINQ query to sort the top-rated games by name
            var sortedGames = (from game in topRatedGames
                               orderby game.Name
                               select game).ToList();

            // Print the names of the sorted, top-rated games
            Console.WriteLine("Top-rated video games (4.0+), sorted by name:");
            foreach (var game in sortedGames)
            {
                Console.WriteLine(game.Name);
            }
        }
    }
}