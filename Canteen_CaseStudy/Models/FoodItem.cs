using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_CaseStudy.Models
{
    public class FoodItem
    {
        public int? fooditemid { get; set; }
        public string? name { get; set; }
        [Range(0, int.MaxValue)]
        public int? price { get; set; }
        public string? category { get; set; }
        [ForeignKey("CreatedByUserId")]
        public int? CreatedByUserId { get; set; }
        public User ? User { get; set; }
        public List<Order> ? orders { get; set; }


    }
}
