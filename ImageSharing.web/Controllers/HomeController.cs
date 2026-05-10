using Imagesharing.data;
using ImageSharing.web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace ImageSharing.web.Controllers
{

    public class HomeController : Controller
    {
        public HomeController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        private string _connectionString = @"Data Source =.\sqlexpress;Initial Catalog=images;Integrated Security=True;TrustServerCertificate=true;";
        private IWebHostEnvironment _webHostEnvironment;


        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Upload(string password,IFormFile image)
        {

            string filename = $"{Guid.NewGuid()} - {image.FileName}";

            var fulpath = Path.Combine(_webHostEnvironment.WebRootPath,"image", filename);
            using FileStream fs = new FileStream(fulpath, FileMode.Create);

            image.CopyTo(fs);
            var repo = new Managerclass(_connectionString);
           int id = repo.Addimage(password, filename);
            var imageinfo = new PrivateImageVmodel();
            imageinfo.password = password;
            imageinfo.imageId= id;
            return View(imageinfo);
        }
        [HttpPost]
        public IActionResult viewimage(int id, string password)
        {

            var mgr = new Managerclass(_connectionString);
            var pv = new pictureView();
            if (TempData["message"] != null)
            {
                pv.message = (string)TempData["message"];
            }
            List<int> pIds = HttpContext.Session.Get<List<int>>("pictureids");
            if (pIds == null)
            {
                pIds = new List<int>();
            }
            if (pIds.Contains(id))
            {
                pv.hasAcsess = true;
                mgr.IncreseViews(id);
            }
            else if (password == mgr.GetPassword(id))
            {
                pv.hasAcsess = true;
                mgr.IncreseViews(id);
                pIds.Add(id);
                HttpContext.Session.Set("pictureids", pIds);
            }
            else if (password != mgr.GetPassword(id))
            {
                TempData["message"] = "invalid password access was declined!!!!!";
            }
            
                
            
            var image = mgr.GetImage(id);
            pv.imageId = id;
            pv.imagepath = image.Path;
            pv.views = image.Views;
            return View(pv);

        }


    }



}


static class SessionExtensions
{
    public static void Set<T>(this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }

    public static T Get<T>(this ISession session, string key)
    {
        string value = session.GetString(key);

        return value == null ? default(T) :
            JsonSerializer.Deserialize<T>(value);
    }

}
