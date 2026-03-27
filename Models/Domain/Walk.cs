using System.ComponentModel.DataAnnotations;

namespace Project_new.Models.Domain
{
    public class Walk
    {
        [Required]
        [MinLength(3,ErrorMessage ="It should be atleast 3")]
        [MaxLength(3,ErrorMessage ="Working well i think continueee but minimize to 3 characters")]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double LengthInKm {  get; set; }
        public string? WalkImageUrl {  get; set; }
        public Guid RegionId {  get; set; }
        public Guid DifficultyId { get; set; }  
        public Difficulty Difficulty {  get; set; }
        public Regions Region { get; set; }
    }
}
