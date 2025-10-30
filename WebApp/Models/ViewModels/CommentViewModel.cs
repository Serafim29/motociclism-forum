using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.ViewModels
{
    public class CommentViewModel
    {
        [Required]
        public string Content { get; set; }

        public int? PostId { get; set; }

        public int? CommentId { get; set; }
    }
}