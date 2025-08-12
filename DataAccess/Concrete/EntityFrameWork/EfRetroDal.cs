using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entity.Concrete;

namespace DataAccess.Concrete.EntityFrameWork
{
    public class EfRetroDal : EfEntityRepositoryBase<Retro, SupabaseContext>, IRetroDal
    {
    }
}
