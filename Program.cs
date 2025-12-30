using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using PokemonImporter;
using PokemonImporter.Models;
using System.Globalization;

var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=PokemonDb;Trusted_Connection=True;";

// Build DbContext - SQL Server connection string
var options = new DbContextOptionsBuilder<PokemonDbContext>()
    .UseSqlServer(connectionString)
    .Options;

using var context = new PokemonDbContext(options);

var csvPath = Path.Combine(AppContext.BaseDirectory, "pokemon.csv");

Console.WriteLine($"Path to CSV file: {csvPath}");

if (!File.Exists(csvPath))
{
    Console.WriteLine($"CSV file not found: {csvPath}");
    return;
}

var config = new CsvConfiguration(CultureInfo.InvariantCulture)
{
    PrepareHeaderForMatch = args => args.Header.ToLower(),
};

List<Pokemon> csvRecord;

using (var reader = new StreamReader(csvPath))
using (var csv = new CsvReader(reader, config))
{
    // return to List type
    csvRecord = csv.GetRecords<Pokemon>().ToList();
    Console.WriteLine($"Import complete. Rows imported: {csvRecord.Count}");
}
context.Pokemons.AddRange(csvRecord);
context.SaveChanges();