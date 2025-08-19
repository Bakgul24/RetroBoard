
using Core.Utilities.Results;
using Entity.Concrete;

namespace Business.Abstract
{
    public interface IRetroCategoryService
    {
        IDataResult<RetroCategory> GetByIds(Guid retroId, Guid categoryId);
        IResult Add(RetroCategory retroCategory);
        IResult Update(RetroCategory retroCategory);
        IResult Delete(RetroCategory retroCategory);
        IDataResult<List<RetroCategory>> GetCategoryIdsByRetroId(Guid retroId);
    }
}
