using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace ForeFrontTwiterApp.Models
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string NewPassword { get; set; }
    }

    public class BlogViewModel
    {
        public int BlogId { get; set; }
        public int UserId { get; set; }
        public string AuthorName { get; set; } // List mein author ka naam dikhane ke liye

        [Required(ErrorMessage = "Title likhna zaroori hai")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Content likhna zaroori hai")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Blog Type select karein")]
        public string BlogType { get; set; } = "Public";

        public DateTime CreatedAt { get; set; }
    }
}
