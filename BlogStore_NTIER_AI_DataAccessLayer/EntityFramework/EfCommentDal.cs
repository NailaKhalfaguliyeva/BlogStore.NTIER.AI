using BlogStore_NTIER_AI_DataAccessLayer.Abstract;
using BlogStore_NTIER_AI_DataAccessLayer.Context;
using BlogStore_NTIER_AI_DataAccessLayer.Repositories;
using BlogStore_NTIER_AI_EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogStore_NTIER_AI_DataAccessLayer.EntityFramework
{
    public class EfCommentDal : GenericRepository<Comment>, ICommentDal
    {
        private readonly BlogContext _blogContext;

        public EfCommentDal(BlogContext blogContext) : base(blogContext)
        {
            _blogContext = blogContext;
        }

        public List<Comment> GetAllComments()
        {
            return _blogContext.Comments.ToList();
        }

        public List<Comment> GetCommentsByArticle(int id)
        {
            var values = _blogContext.Comments.Include(x => x.AppUser).Include(y => y.Article).Where(z => z.ArticleId == id).ToList();
            return values;
        }

        public List<Comment> GetLast3CommentsByArticle(string id)
        {
            var values = _blogContext.Comments
                         .Include(x => x.AppUser)
                         .Include(x => x.Article)
                         .Where(x => x.Article.AppUserId == id)
                         .OrderByDescending(x => x.CommentDate)
                         .Take(5)
                         .ToList();
            return values;

        }

        public List<Comment> GetNonToxicCommentsByArticle(int id)
        {
            var values = _blogContext.Comments
                .Include(x => x.AppUser)
                .Include(y => y.Article)
                .Where(z => z.ArticleId == id)
                .Where(z => z.IsToxic == false)
                .ToList();
            return values;
        }

        public List<Comment> GetToxicComments()
        {
            return _blogContext.Comments
         .Include(x => x.AppUser)
         .Include(x => x.Article)
         .Where(x => x.IsToxic == true)
         .OrderByDescending(x => x.ToxicityScore)
         .ToList();
        }
    }
}
