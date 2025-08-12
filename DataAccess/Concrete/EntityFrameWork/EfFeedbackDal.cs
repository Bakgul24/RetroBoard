using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entity.Concrete;

namespace DataAccess.Concrete.EntityFrameWork
{
    public class EfFeedbackDal : EfEntityRepositoryBase<Feedback, SupabaseContext>, IFeedbackDal
    {
    }
}
