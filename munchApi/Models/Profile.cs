using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using munchApi.Interfaces;

namespace munchApi.Models
{
    public class Profile : IMunch
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Score { get; set; }

        [Required]
        public int Time { get; set; }

        [Required]
        public int sharedCode { get; set; }
    }
}
