using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_CaseStudy.Models
{
    public class Staff
    {
        public int? staffid { get; set; }
        public string? name { get; set; }
        public string? jobtitle { get; set; }
        [MaxLength(11), MinLength(11)]
        public string? phone { get; set; }
        public string? status { get; set; }
        [ForeignKey("CreatedByUserId")]
        public int? UserId { get; set; }
        public User? User { get; set; }

        public List<Order>? orders { get; set; }
    }
}
