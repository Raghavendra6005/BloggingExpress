using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using BlogDemo.Models;
using Microsoft.AspNet.Identity;

namespace BloggingWebsite.Controllers
{
    [Authorize(Roles = "Reader")]
    public class ReaderController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        
        public ActionResult Index(PostCategory? selectedCategory)
        {
            var posts = db.Posts.Include(p => p.Author)
                                .Where(p => p.IsPublished);

            if (selectedCategory.HasValue)
            {
                posts = posts.Where(p => p.Category == selectedCategory.Value);
            }

            
            ViewBag.CategoryList = new SelectList(Enum.GetValues(typeof(PostCategory)));

            ViewBag.SelectedCategory = selectedCategory;

            return View(posts.OrderByDescending(p => p.CreatedAt).ToList());
        }

        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Include(p => p.Author).Include(p => p.Comments.Select(c => c.User)).Include(p=>p.Likes.Select(l=>l.User)).FirstOrDefault(p => p.Id == id && p.IsPublished);
            if (post == null)
            {
                return HttpNotFound();
            }
            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddComment(int PostId, string Content)
        {
            if (ModelState.IsValid)
            {
                var comment = new Comment
                {
                    PostId = PostId,
                    UserId = User.Identity.GetUserId(),
                    Content = Content,
                    CreatedAt = System.DateTime.Now
                };
                db.Comments.Add(comment);
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = PostId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LikePost(int PostId)
        {
            var userId = User.Identity.GetUserId();
            var existingLike = db.Likes.FirstOrDefault(l => l.PostId == PostId && l.UserId == userId);

            if (existingLike == null)
            {
                var like = new Like
                {
                    PostId = PostId,
                    UserId = userId
                };
                db.Likes.Add(like);
                db.SaveChanges();
            }

            return RedirectToAction("Details", new { id = PostId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SharePost(int PostId)
        {
            var userId = User.Identity.GetUserId();
            var existingshare = db.Shares.FirstOrDefault(l => l.PostId == PostId && l.UserId == userId);

            if (existingshare == null)
            {
                var share = new Share
                {
                    PostId = PostId,
                    UserId = userId
                };
                db.Shares.Add(share);
                db.SaveChanges();
            }

            return RedirectToAction("Details", new { id = PostId });
        }

       
        public ActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return View(new List<Post>()); 
            }

            var posts = db.Posts.Include(p=>p.Author)
                          .Where(p => p.Title.Contains(query) || p.Content.Contains(query))
                          .ToList();

           
            if (!posts.Any())
            {
                ViewBag.Message = "No results found.";
            }

            return View(posts); 
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteComment(int CommentId, int PostId)
        {
            var comment = db.Comments.Find(CommentId);

            if (comment != null)
            {
                var currentUserId = User.Identity.GetUserId();
                var post = db.Posts.Find(PostId);

                if (User.IsInRole("Admin") || currentUserId == comment.UserId || (post != null && currentUserId == post.AuthorId))
                {
                    db.Comments.Remove(comment);
                    db.SaveChanges();
                }
                else
                {
                    // If not authorized, you might want to set an error message
                    TempData["ErrorMessage"] = "You are not authorized to delete this comment.";
                }
            }

            return RedirectToAction("Details", new { id = PostId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}