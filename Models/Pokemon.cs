using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonImporter.Models
{
    public class Pokemon
    {
        [Name("#")]
        public int Id { get; set; }
        [Name("Name")]
        public required string Name { get; set; }

        [Name("Type 1")]
        public required string Type1 { get; set; }  // T1 = non-null

        [Name("Type 2")]
        public string? Type2 { get; set; }  // T2 empty in some tables 

        [Name("HP")]
        public int HP { get; set; }

        [Name("Attack")]
        public int Attack { get; set; }

        [Name("Defence")]
        public int Defense { get; set; }

        [Name("Sp_Atk")]
        public int Sp_Atk { get; set; }

        [Name("Sp_Def")]
        public int Sp_Def { get; set; }

        [Name("Speed")]
        public int Speed { get; set; }

        [Name("Generation")]
        public int Generation { get; set; }

        [Name("Legendary")]
        public bool Legendary { get; set; }


    }
}
