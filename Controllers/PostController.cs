using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using BlogDemo.Models;
using Microsoft.AspNet.Identity;

namespace BloggingWebsite.Controllers
{
    public class PostController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Post
        public ActionResult Index()
        {
            return View(db.Posts.Include(p => p.Author).ToList());
        }

        // GET: Post/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Post post = db.Posts.Include(p => p.Author).Include(p => p.Comments.Select(c => c.User)).FirstOrDefault(p => p.Id == id);
            if (post == null)
            {
                return HttpNotFound();
            }
            return View(post);
        }

        // GET: Post/Create
        [Authorize(Roles = "Admin,Author")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Post/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Author")]
        public ActionResult Create([Bind(Include = "Title,Content,Category")] Post post)
        {
            if (ModelState.IsValid)
            {
                post.AuthorId = User.Identity.GetUserId();
                post.CreatedAt = DateTime.Now;
                post.UpdatedAt = DateTime.Now;
                post.IsPublished = true;
                db.Posts.Add(post);
                db.SaveChanges();
                return RedirectToAction("Index","Author");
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
                dbPost.Category=post.Category;
                dbPost.UpdatedAt = DateTime.Now;
                db.Entry(dbPost).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(post);
        }

        // POST: Post/Delete/id

        [Authorize(Roles = "Admin,Author")]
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

            if (post.AuthorId != User.Identity.GetUserId() && !User.IsInRole("Admin"))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }

            return View(post);
        }



        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Author")]
        public ActionResult DeleteConfirmed(int id)
        {
            Post post = db.Posts.Find(id);
            if (post == null)
            {
                return HttpNotFound();
            }
            if (post.AuthorId != User.Identity.GetUserId() && !User.IsInRole("Admin"))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }
            db.Posts.Remove(post);
            db.SaveChanges();

            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("ManagePosts", "Admin");
            }
            else
            {
                return RedirectToAction("Index", "Author");
            }
            //return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult AddComment(int PostId, string Content)
        {
            if (ModelState.IsValid)
            {
                var comment = new Comment
                {
                    PostId = PostId,
                    UserId = User.Identity.GetUserId(),
                    Content = Content,
                    CreatedAt = DateTime.Now
                };
                db.Comments.Add(comment);
                db.SaveChanges();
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