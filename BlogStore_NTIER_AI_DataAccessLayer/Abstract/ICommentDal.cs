using BlogStore_NTIER_AI_EntityLayer.Entities;

namespace BlogStore_NTIER_AI_DataAccessLayer.Abstract
{
    public interface ICommentDal : IGenericDal<Comment>
    {
        List<Comment> GetCommentsByArticle(int id);
        List<Comment> GetAllComments();
        List<Comment> GetLast3CommentsByArticle(string id);
        List<Comment> GetToxicComments();
        List<Comment> GetNonToxicCommentsByArticle(int id);
    }
}
