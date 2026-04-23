using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_CaseStudy.Models
{
    public class Order
    {
        public int ? orderid { get; set; }
        public DateOnly? orderdatetime { get; set; }
        [Range(typeof(decimal),"1.00","999999999.99")]
        public decimal ? Totalprice { get; set; }
        public string ?status { get; set; }
        [ForeignKey("staffid")]
        public int? staffid { get; set; }
        public Staff? Staff { get; set; }
        [ForeignKey("fooditemid")]
        public int? fooditemid { get; set; }
        public FoodItem? Fooditem { get; set; }
        [ForeignKey("userid")]
        public int? userid { get; set; }
        public User? User { get; set; }

    }
}
