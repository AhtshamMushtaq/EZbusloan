using EzBusLoan.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using System.Data.Entity;

namespace EzBusLoan.Areas.Admin.Controllers
{
    public class BlogController : Controller
    {
        intervee_EXBusLoanEntities db;
        // GET: Admin/Blog
        public ActionResult Index()
        {

            using (db = new intervee_EXBusLoanEntities())
            {
                var query = (from b in db.Blogs select b).ToList().OrderByDescending(x => x.ID );
                return View(query);
            }
        }


        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Add(Blog model, HttpPostedFileBase file)
        {
            using (db = new intervee_EXBusLoanEntities())
            {
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = User.Identity.GetUserId();
                    var fileName = string.Empty;
                    if (Request.Files.Count > 0)
                    {
                        var files = Request.Files[0];

                        if (file != null && file.ContentLength > 0)
                        {
                            fileName = Path.GetFileName(file.FileName);
                            var path = Path.Combine(Server.MapPath("~/Uploads/Blog"), fileName);
                            file.SaveAs(path);
                        }
                    }
                    model.Images = fileName;
                    db.Blogs.Add(model);
                    db.SaveChanges();

                    ModelState.Clear();
                    ViewBag.message = "The Blog is saved sucessfully!!";
                }

                catch (Exception ex)
                {
                    ViewBag.message = ex.Message;
                    TempData["message"] = ex.Message;

                }
            }
            return View();
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            using (db = new intervee_EXBusLoanEntities())
            {
                try
                {
                    var data = (from c in db.Blogs where c.ID == id select c).FirstOrDefault();

                    if (data != null)
                    {
                        db.Blogs.Remove(data);
                    }
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (db = new intervee_EXBusLoanEntities())
            {
                var query = (from b in db.Blogs where b.ID == id select b).FirstOrDefault();
                return View(query);
            }
        }
            [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(Blog model, HttpPostedFileBase file)
        {
            using (db = new intervee_EXBusLoanEntities())
            {
                try
                {
                    model.UpdatedOn = DateTime.Now;
                    // model.c = User.Identity.GetUserId();
                    var fileName = string.Empty;
                    if (Request.Files.Count > 0)
                    {
                        var files = Request.Files[0];

                        if (file != null && file.ContentLength > 0)
                        {
                            fileName = Path.GetFileName(file.FileName);
                            var path = Path.Combine(Server.MapPath("~/Uploads/Blog"), fileName);
                            file.SaveAs(path);
                        }
                    }
                    if (fileName != null && fileName != "")
                    {
                        model.Images = fileName;
                    }
                    db.Entry(model).State = EntityState.Modified;
                    //db.Blogs.Add(model);
                    db.SaveChanges();

                    ModelState.Clear();
                    ViewBag.message = "The Blog is saved sucessfully!!";
                }

                catch (Exception ex)
                {
                    ViewBag.message = ex.Message;
                    TempData["message"] = ex.Message;
                    return View();

                }
            }
            return RedirectToAction("Index");
        }
    }
    }

