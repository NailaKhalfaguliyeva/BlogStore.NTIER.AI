

using BlogStore_NTIER_AI_BusinessLayer.Abstract;
using BlogStore_NTIER_AI_DataAccessLayer.Abstract;
using BlogStore_NTIER_AI_EntityLayer.Entities;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;

namespace BlogStore_NTIER_AI_BusinessLayer.Concrete
{
   public class CommentManager:ICommentService
    {
       public readonly ICommentDal _commentDal;
        
        public CommentManager(ICommentDal commentDal)
        {
            _commentDal = commentDal;
            
        }

  
        public void TDelete(int id)
        {
            _commentDal.Delete(id);
        }

        public List<Comment> TGetAll()
        {
            return _commentDal.GetAll();
        }

        public List<Comment> TGetAllComments()
        {
            return _commentDal.GetAllComments();
        }

        public Comment TGetById(int id)
        {
            return _commentDal.GetById(id);
        }

        public List<Comment> TGetCommentsByArticle(int id)
        {
            return _commentDal.GetCommentsByArticle(id);
        }

        public List<Comment> TGetLast3CommentsByArticle(string id)
        {
            return _commentDal.GetLast3CommentsByArticle(id);
        }

        public List<Comment> TGetNonToxicCommentsByArticle(int id)
        {
            return _commentDal.GetNonToxicCommentsByArticle(id);
        }

        public List<Comment> TGetToxicComments()
        {
           return _commentDal.GetToxicComments();
        }

       

        public void TInsert(Comment entity)
        {
            _commentDal.Insert(entity);
        }

        public void TUpdate(Comment entity)
        {
            _commentDal.Update(entity);
        }
    }
}
