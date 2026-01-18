using System.ComponentModel.DataAnnotations;

namespace ApartmentScoring.Models
{
    public class Param
    {
        [Key]
        public string Name { get; set; } = null!;
        public double Value { get; set; }

    }
}
