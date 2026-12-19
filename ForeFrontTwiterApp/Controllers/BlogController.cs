using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ForeFrontTwiterApp.Models;
using Microsoft.AspNetCore.Http;

namespace ForeFrontTwiterApp.Controllers
{
    public class BlogController : Controller
    {
        private readonly IConfiguration _configuration;

        public BlogController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        // BLOG LIST (Apne Public + Private aur Doosron ke sirf Public)
        [HttpGet]
        public IActionResult Index()
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null) return RedirectToAction("Login", "Account");

            List<BlogViewModel> blogs = new List<BlogViewModel>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT b.BlogId, b.UserId, u.FullName AS AuthorName, b.Title, b.Content, b.BlogType, b.CreatedAt
                    FROM Blogs b
                    INNER JOIN Users u ON b.UserId = u.Id
                    WHERE b.BlogType = 'Public' OR b.UserId = @CurrentUserId
                    ORDER BY b.CreatedAt DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId.Value);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        blogs.Add(new BlogViewModel
                        {
                            BlogId = Convert.ToInt32(reader["BlogId"]),
                            UserId = Convert.ToInt32(reader["UserId"]),
                            AuthorName = reader["AuthorName"].ToString(),
                            Title = reader["Title"].ToString(),
                            Content = reader["Content"].ToString(),
                            BlogType = reader["BlogType"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }

            ViewBag.CurrentUserId = currentUserId.Value;
            ViewBag.CurrentUserName = HttpContext.Session.GetString("UserName");
            return View(blogs);
        }

        // CREATE BLOG (GET)
        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            return View(new BlogViewModel());
        }

        // CREATE BLOG (POST)
        [HttpPost]
        public IActionResult Create(BlogViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return View(model);
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Blogs (UserId, Title, Content, BlogType) VALUES (@UserId, @Title, @Content, @BlogType)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);
                cmd.Parameters.AddWithValue("@Title", model.Title);
                cmd.Parameters.AddWithValue("@Content", model.Content);
                cmd.Parameters.AddWithValue("@BlogType", model.BlogType);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = $"Your {model.BlogType} blog added sucessfully!";
            return RedirectToAction("Index");
        }

        // ================= EDIT BLOG (GET) =================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            BlogViewModel blog = null;
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Check karein ki blog isi user ka hai ya nahi
                string query = "SELECT BlogId, Title, Content, BlogType FROM Blogs WHERE BlogId = @BlogId AND UserId = @UserId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BlogId", id);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        blog = new BlogViewModel
                        {
                            BlogId = Convert.ToInt32(reader["BlogId"]),
                            Title = reader["Title"].ToString(),
                            Content = reader["Content"].ToString(),
                            BlogType = reader["BlogType"].ToString()
                        };
                    }
                }
            }

            if (blog == null)
            {
                TempData["Error"] = "Blog nahi mila ya aapko ise edit karne ki permission nahi hai.";
                return RedirectToAction("Index");
            }

            return View(blog);
        }

        // ================= EDIT BLOG (POST) =================
        [HttpPost]
        public IActionResult Edit(BlogViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return View(model);

            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Blogs 
                                 SET Title = @Title, Content = @Content, BlogType = @BlogType 
                                 WHERE BlogId = @BlogId AND UserId = @UserId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Title", model.Title);
                cmd.Parameters.AddWithValue("@Content", model.Content);
                cmd.Parameters.AddWithValue("@BlogType", model.BlogType);
                cmd.Parameters.AddWithValue("@BlogId", model.BlogId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    TempData["Success"] = "Blog successfully update ho gaya!";
                else
                    TempData["Error"] = "Blog update nahi ho paya.";
            }

            return RedirectToAction("Index");
        }

        // ================= DELETE BLOG (POST) =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Blogs WHERE BlogId = @BlogId AND UserId = @UserId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BlogId", id);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    TempData["Success"] = "Blog delete ho gaya!";
                else
                    TempData["Error"] = "Blog delete nahi ho paya.";
            }

            return RedirectToAction("Index");
        }

    }
}
