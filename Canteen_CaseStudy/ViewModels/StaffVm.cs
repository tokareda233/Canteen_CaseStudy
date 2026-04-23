using Canteen_CaseStudy.Models;

namespace Canteen_CaseStudy.ViewModels
{
    public class StaffVm
    {
        public List<User>? users { get; set; }

        public int? userid {  get; set; }
        public int? staffid { get; set; }
        public string? name { get; set; }
        public string? jobTitle { get; set; }
        public string? phone { get; set; }
        public string? status { get; set; }
    }
}
