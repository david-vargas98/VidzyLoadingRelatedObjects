

using System;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace Vidzy
{
    class Program
    {
        static void Main(string[] args)
        {
            // DB context initialization
            var context = new VidzyContext();

            // -------------------------------------- All videos from DB using lazy loading
            var videosLazy = context.Videos.ToList();

            // Query results: This is our 1 query

            // SELECT
            // [Extent1].[Id] AS[Id], 
            // [Extent1].[Name] AS[Name], 
            // [Extent1].[ReleaseDate] AS[ReleaseDate], 
            // [Extent1].[GenreId] AS[GenreId], 
            // [Extent1].[Classification] AS[Classification]
            // FROM[dbo].[Videos] AS[Extent1]

            Console.WriteLine("\tVideos loaded with lazy loading:");
            foreach (var video in videosLazy)
            {
                Console.WriteLine($"Name: {video.Name} - Genre: {video.Genre.Name}");
            }

            // Query results with lazy loading: These are our N queries, in this case 3 queries, so our N+1 queries is 3+1 queries = 4 queries

            // exec sp_executesql N'SELECT 
            // [Extent1].[Id] AS[Id], 
            // [Extent1].[Name] AS[Name]
            // FROM[dbo].[Genres] AS[Extent1]
            // WHERE[Extent1].[Id] = @EntityKeyValue1',N'@EntityKeyValue1 tinyint',@EntityKeyValue1=7

            // exec sp_executesql N'SELECT 
            // [Extent1].[Id] AS[Id], 
            // [Extent1].[Name] AS[Name]
            // FROM[dbo].[Genres] AS[Extent1]
            // WHERE[Extent1].[Id] = @EntityKeyValue1',N'@EntityKeyValue1 tinyint',@EntityKeyValue1=1

            // exec sp_executesql N'SELECT 
            // [Extent1].[Id] AS[Id], 
            // [Extent1].[Name] AS[Name]
            // FROM[dbo].[Genres] AS[Extent1]
            // WHERE[Extent1].[Id] = @EntityKeyValue1',N'@EntityKeyValue1 tinyint',@EntityKeyValue1=2

            // Total queries executed: 4 queries (1 for the initial query and 3 for lazy loading the Genre of each video)


            // ------------------------------------------------------------  All videos using eager loading
            var videosEager = context.Videos.Include(v => v.Genre).ToList(); // Eager loading includes the relationship with Genre

            Console.WriteLine("\n\tVideos loaded with eager loading:");
            foreach (var video in videosEager)
            {
                Console.WriteLine($"Name: {video.Name} - Genre: {video.Genre.Name}");
            }

            // Query results: Just one query with eager loading

            //SELECT
            // [Extent1].[Id] AS[Id], 
            // [Extent1].[Name] AS[Name], 
            // [Extent1].[ReleaseDate] AS[ReleaseDate], 
            // [Extent1].[GenreId] AS[GenreId], 
            // [Extent1].[Classification] AS[Classification], 
            // [Extent2].[Id] AS[Id1], 
            // [Extent2].[Name] AS[Name1]
            // FROM[dbo].[Videos] AS[Extent1]
            // INNER JOIN[dbo].[Genres] AS[Extent2] ON[Extent1].[GenreId] = [Extent2].[Id]

            // Total queries executed: 1 query


            // ------------------------------------------------------------  All videos using explicit loading
            var genreExplicit = context.Genres.Single(g => g.Id == 1); // Load a specific genre

            // Query result: one query to get the genre
            // SELECT TOP(2) 
            // [Extent1].[Id] AS[Id], 
            // [Extent1].[Name] AS[Name]
            // FROM[dbo].[Genres] AS[Extent1]
            // WHERE 1 = [Extent1].[Id]

            context.Videos.Where(v => v.GenreId == genreExplicit.Id).Load(); // Explicitly load videos for that genre into the context

            // query result: one query to get the genre and one query to get the videos for that genre
            // exec sp_executesql N'SELECT 
            // [Extent1].[Id] AS[Id], 
            // [Extent1].[Name] AS[Name], 
            // [Extent1].[ReleaseDate] AS[ReleaseDate], 
            // [Extent1].[GenreId] AS[GenreId], 
            // [Extent1].[Classification] AS[Classification]
            // FROM[dbo].[Videos] AS[Extent1]
            // WHERE[Extent1].[GenreId] = @p__linq__0',N'@p__linq__0 tinyint',@p__linq__0=1

            // if we want to get the collection into a variable we access to the context 
            var videosExplicit = context.Videos.Local.Where(v => v.GenreId == genreExplicit.Id);

            foreach(var video in videosExplicit)
            {
                Console.WriteLine($"Name: {video.Name} - Genre: {genreExplicit.Name}");
            }

            // Total queries executed: 2 queries

            // Summary:

            // - Use Lazy loading for desktop applications, it can work well
            // - Use Eager loading or Explicit loading for web applications, it is more efficient
        }
    }
}
