using BlogStore_NTIER_AI_BusinessLayer.Abstract;
using BlogStore_NTIER_AI_DataAccessLayer.Context;
using BlogStore_NTIER_AI_EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;

namespace BlogStore_NTIER_AI_PresentationLayer.Controllers
{
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;
        private readonly BlogContext _blogContext;
        private readonly UserManager<AppUser> _userManager;

        public CommentController(ICommentService commentService, BlogContext blogContext, UserManager<AppUser> userManager)
        {
            _commentService = commentService;
            _blogContext = blogContext;
            _userManager = userManager;
        }

        public IActionResult CommentList()
        {
            var values = _blogContext.Comments.Include(x => x.AppUser).Include(y => y.AppUser).ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateComment()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateComment(Comment comment)
        {



            comment.UserNameSurname = User.Identity.Name;
            comment.AppUserId = _userManager.GetUserId(User);
            comment.CommentDate = DateTime.Now;

            string apiKey = "YOUR API KEY";

            string originalText = comment.CommentDetail;

            // ----------------------------------------
            // 1) BRING THE ARTICLE SAFELY FIRST
            // ----------------------------------------
            var article = _blogContext.Articles
                .FirstOrDefault(x => x.ArticleId == comment.ArticleId);

            if (article == null)
            {
                TempData["CommentError"] = "Article not found.";
                return RedirectToAction("Index", "Default");
            }

            // ----------------------------------------
            // 2) TRANSLATE (TR → EN)
            // ----------------------------------------
            string translateUrl =
                "https://router.huggingface.co/hf-inference/models/Helsinki-NLP/opus-mt-tr-en";

            try
            {
                using var http = new HttpClient();
                http.Timeout = TimeSpan.FromSeconds(5);
                http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                var translateBody = new { inputs = originalText };
                var json = JsonSerializer.Serialize(translateBody);

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(translateUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseString);

                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        originalText = doc.RootElement[0]
                            .GetProperty("translation_text")
                            .GetString();

                        comment.CommentDetail = originalText;
                    }
                }
            }
            catch
            {
                TempData["CommentError"] = "AI timeout. Your comment was not added.";
                return RedirectToAction("ArticleDetail", "Article", new { slug = article.Slug });
            }

            // ----------------------------------------
            // 3) TOXICITY CHECK
            // ----------------------------------------

            bool isToxic = false;
            string toxicLabel = null;

            try
            {
                using var http = new HttpClient();
                http.Timeout = TimeSpan.FromSeconds(5);
                http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                var body = new { inputs = originalText };
                var response = await http.PostAsJsonAsync(
                    "https://router.huggingface.co/hf-inference/models/unitary/toxic-bert",
                    body
                );

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    var predictions = doc.RootElement[0].EnumerateArray();

                    foreach (var item in predictions)
                    {
                        double score = item.GetProperty("score").GetDouble();
                        string label = item.GetProperty("label").GetString();

                        if (score > 0.25)
                        {
                            isToxic = true;
                            toxicLabel = label;
                            break;
                        }
                    }
                }
            }
            catch
            {
                TempData["CommentError"] = "AI timeout. Your comment was not added.";
                return RedirectToAction("ArticleDetail", "Article", new { slug = article.Slug });
            }

            // ----------------------------------------
            // 4) TOXICITY SAVE FLAG
            // ----------------------------------------

            if (isToxic)
            {
                TempData["CommentError"] = "⚠ Your comment contains toxic content and was NOT added!";
                comment.IsValid = false;
                comment.IsToxic = true;
                comment.ToxicLabel = toxicLabel;
            }
            else
            {
                TempData["CommentSuccess"] = "✔ Your comment has been posted successfully!";
                comment.IsValid = true;
                comment.IsToxic = false;
                comment.ToxicLabel = "Not Toxic";
            }

            // ----------------------------------------
            // 5) SAVE COMMENT
            // ----------------------------------------
            _commentService.TInsert(comment);

            // ----------------------------------------
            // 6) REDIRECT
            // ----------------------------------------
            return RedirectToAction("ArticleDetail", "Article", new { slug = article.Slug });


        }

        public IActionResult DeleteComment(int id)
        {
            _commentService.TDelete(id);
            return RedirectToAction("CommentList");
        }

        [HttpGet]
        public IActionResult UpdateComment(int id)
        {
            var value = _commentService.TGetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateComment(Comment comment)
        {
            comment.CommentDate = DateTime.Now;
            comment.IsValid = false;
            _commentService.TUpdate(comment);
            return RedirectToAction("CommentList");
        }

        [HttpGet]
        public IActionResult AddComment()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> AddComment(Comment comment)
        {
            comment.CommentDate = DateTime.Now;
            comment.AppUserId = "38a28b4e-45d0-4976-8abd-2c72516d2df4"; // test user
            comment.IsValid = true;
            comment.IsToxic = false;

            using (var client = new HttpClient())
            {
                var apiKey = "YOUR API KEY";
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                try
                {
                    // 🔹 Step 1 — Translate Azerbaijani → English
                    var translateRequestBody = new { inputs = comment.CommentDetail };
                    var translateJson = JsonSerializer.Serialize(translateRequestBody);
                    var translateContent = new StringContent(translateJson, Encoding.UTF8, "application/json");
                    var translateResponse = await client.PostAsync(
                        "https://api-inference.huggingface.co/models/Helsinki-NLP/opus-mt-az-en", translateContent);
                    var translateResponseString = await translateResponse.Content.ReadAsStringAsync();

                    string englishText = comment.CommentDetail;
                    if (translateResponseString.TrimStart().StartsWith("["))
                    {
                        var translateDoc = JsonDocument.Parse(translateResponseString);
                        englishText = translateDoc.RootElement[0].GetProperty("translation_text").GetString();
                    }

                    // 🔹 Step 2 — Check toxicity
                    var toxicRequestBody = new { inputs = englishText };
                    var toxicJson = JsonSerializer.Serialize(toxicRequestBody);
                    var toxicContent = new StringContent(toxicJson, Encoding.UTF8, "application/json");
                    var toxicResponse = await client.PostAsync(
                        "https://api-inference.huggingface.co/models/unitary/toxic-bert", toxicContent);
                    var toxicResponseString = await toxicResponse.Content.ReadAsStringAsync();

                    if (toxicResponseString.TrimStart().StartsWith("["))
                    {
                        var toxicDoc = JsonDocument.Parse(toxicResponseString);
                        foreach (var item in toxicDoc.RootElement[0].EnumerateArray())
                        {
                            string label = item.GetProperty("label").GetString();
                            double score = item.GetProperty("score").GetDouble();

                            //If the model considers this part toxic
                            if (score > 0.5)
                            {
                                comment.IsValid = false;
                                comment.IsToxic = true;
                                comment.ToxicityScore = (float)score;
                                comment.ToxicLabel = label;
                                break;
                            }
                        }
                    }
                }
                catch
                {
                    comment.IsValid = false;
                }
            }

            _commentService.TInsert(comment);
            return RedirectToAction("CommentList");
        }


    }
}

