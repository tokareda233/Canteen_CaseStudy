using System.ComponentModel.DataAnnotations;

namespace Canteen_CaseStudy.Models
{
    public class User
    {
        public int? userid { get; set; }
        public string?  name {  get; set; }
        [EmailAddress]
        public string? email { get; set; }
        [MinLength(8)]
        public string? password { get; set; }
        [MaxLength(11),MinLength(11)]
        public string? phone { get; set; }
        public string ? role { get; set; }
        public List<Staff>? staffs { get; set; }
        public List<FoodItem>? foodItems { get; set; }
        public List<Order>? orders { get; set; }


    }
}
