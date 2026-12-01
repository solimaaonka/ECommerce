using Microsoft.AspNetCore.Mvc;
using static Program;

namespace ECommerce.Controllers
{
    public class productscontroller : Controller
    {
        public ViewResult Index()
        {
            return View();
        }
        public JsonResult Getproducts(int id)
        {
            List<Products> products = new List<Products>
            {
                new Products(){id=1},
                new Products(){id=1},
                new Products(){id=1},
            };
            return Json(products);
        }

        public RedirectToActionResult redirect()
        {
            return RedirectToAction(nameof(Getproducts));
        }
        public ContentResult content()
        {
            return Content("hello frome content result");
        }
    }   
}
