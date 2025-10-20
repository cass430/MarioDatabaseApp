using System.ComponentModel.DataAnnotations;

namespace MotoApp_CassidyPerry.Models
{
    public class Moto
    {

        public int Id { get; set; }

        public string Icon { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 30 characters.")]
        public string Name { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Circuit must be between 3 and 30 characters.")]
        public string Circuit { get; set; }


        //Red or Blue
        [Required]
        [RegularExpression("Red|Blue", ErrorMessage = "Team must be either 'Red' or 'Blue'.")]
        [StringLength(30, MinimumLength = 3)]
        public string Team { get; set; }


        //Add Emoji
        [Display(Name = "Team")]
        public string DisplayTeam => Team == "Red" ? "🔴 Red" : Team == "Blue" ? "🔵 Blue" :Team;

            public int WorldRank { get; set; }
        
        // Display for WorldRank
             [Required(ErrorMessage ="World Rank is required.")]
            [Display(Name = "World Rank")]
            public string DisplayWorldRank => WorldRank < 4 ? $"{WorldRank} 🏆" : $"{WorldRank}";  // Only adds trophy if rank is < 3

           
        
        [Required(ErrorMessage= "Driver Number is required.")]
            public int DriverNumber { get; set; }

        }

}


