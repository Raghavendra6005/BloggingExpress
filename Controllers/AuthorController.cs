using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using BlogDemo.Models;
using Microsoft.AspNet.Identity;

namespace BloggingWebsite.Controllers
{
    [Authorize(Roles = "Author")]
    public class AuthorController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Author
        public ActionResult Index()
        {
            string currentUserId = User.Identity.GetUserId();
            var authorPosts = db.Posts.Where(p => p.AuthorId == currentUserId).ToList();
            return View(authorPosts);
        }

        

        // GET: Author/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Author/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Title,Content")] Post post)
        {
            if (ModelState.IsValid)
            {
                post.AuthorId = User.Identity.GetUserId();
                post.CreatedAt = DateTime.Now;
                post.UpdatedAt = DateTime.Now;
               // post.IsPublished = true;
                db.Posts.Add(post);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(post);
        }
        // GET: Post/Edit/5
        [Authorize(Roles = "Admin,Author")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Find(id);
            if (post == null)
            {
                return HttpNotFound();
            }
            if (post.AuthorId != User.Identity.GetUserId() && !User.IsInRole("Admin"))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }
            return View(post);
        }

        // POST: Post/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Author")]
        public ActionResult Edit([Bind(Include = "Id,Title,Content,Category")] Post post)
        {
            if (ModelState.IsValid)
            {
                var dbPost = db.Posts.Find(post.Id);
                if (dbPost == null)
                {
                    return HttpNotFound();
                }
                if (dbPost.AuthorId != User.Identity.GetUserId() && !User.IsInRole("Admin"))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
                }
                dbPost.Title = post.Title;
                dbPost.Content = post.Content;
                dbPost.Category = post.Category;
                dbPost.UpdatedAt = DateTime.Now;
                db.Entry(dbPost).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(post);
        }

        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Include(p => p.Author).Include(p => p.Comments.Select(c => c.User)).Include(p => p.Likes.Select(l => l.User)).Include(p=>p.Shares).FirstOrDefault(p => p.Id == id && p.IsPublished);
            if (post == null)
            {
                return HttpNotFound();
            }
            
            return View(post);
        }
        

        // GET: Author/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Find(id);
            if (post == null)
            {
                return HttpNotFound();
            }
            if (post.AuthorId != User.Identity.GetUserId())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }
            return View(post);
        }

        // POST: Author/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Post post = db.Posts.Find(id);
            if (post.AuthorId != User.Identity.GetUserId())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }
            db.Posts.Remove(post);
            db.SaveChanges();
            return RedirectToAction("Index");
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

                if (post != null && currentUserId == post.AuthorId)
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