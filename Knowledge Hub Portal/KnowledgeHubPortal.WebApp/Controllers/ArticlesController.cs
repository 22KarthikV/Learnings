using Microsoft.AspNetCore.Mvc;

namespace KnowledgeHubPortal.WebApp.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticlesRepository repo;

        //creating the dependency injection -- use the constructor
        public ArticlesController(IArticlesRepository repo)
        {
            this.repo = repo;
        }


        //Index can be used for landing page -- for browising articles
        public IActionResult Index()
        {

            //fetch all approved articles for browse
            var articesToBrowse = repo.GetArticesToBrowse();
            return View();
        }
    }
}
