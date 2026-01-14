using System.ComponentModel.DataAnnotations;

namespace StaticPartialView_MVC_app.Models
{
    public class Address
    {
        public string CompanyName {  get; set; } 
        public string Road { get; set; }
        public string City { get; set; }
    }
}
