using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entity.Concrete;

namespace DataAccess.Concrete.EntityFrameWork
{
    public class EfRetroCategoryDal : EfEntityRepositoryBase<RetroCategory, SupabaseContext>, IRetroCategoryDal
    {
    } 
}
