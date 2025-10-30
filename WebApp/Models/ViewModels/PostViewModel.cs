using System.ComponentModel.DataAnnotations;
 
namespace WebApp.Models.ViewModels
{
    public class PostViewModel
    {
        [Required]
        public string Title { get; set; }
 
        public string Content { get; set; }
 
        [Required]
        public int CategoryId { get; set; }
    }
}
 