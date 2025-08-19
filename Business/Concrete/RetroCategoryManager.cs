using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete
{
    public class RetroCategoryManager : IRetroCategoryService
    {
        IRetroCategoryDal _retroCategoryDal;

        public RetroCategoryManager(IRetroCategoryDal retroCategory)
        {
            _retroCategoryDal = retroCategory;
        }

        public IResult Add(RetroCategory retroCategory)
        {
            _retroCategoryDal.Add(retroCategory);
            return new SuccessResult(Messages.RetroCategoryAdded);
        }

        public IResult Delete(RetroCategory retroCategory)
        {
            _retroCategoryDal.Delete(retroCategory);
            return new SuccessResult(Messages.RetroCategoryDeleted);
        }

        public IDataResult<RetroCategory> GetByIds(Guid retroId, Guid categoryId)
        {
            var result = _retroCategoryDal.Get(rc => rc.RetroId == retroId && rc.CategoryId == categoryId);

            if (result == null)
                return new ErrorDataResult<RetroCategory>(result, Messages.RetroCategoryNotFound);

            return new SuccessDataResult<RetroCategory>(result, Messages.RetroCategoryListed);
        }

        public IDataResult<List<RetroCategory>> GetCategoryIdsByRetroId(Guid retroId)
        {
            var result = _retroCategoryDal.GetEntitiesWithIncludes(
                rc => rc.RetroId == retroId,
                rc => rc.Category
            )
            .ToList();
            
            if (result == null)
                return new ErrorDataResult<List<RetroCategory>>(result, Messages.RetroCategoryNotFound);

            return new SuccessDataResult<List<RetroCategory>>(result, Messages.RetroCategoryListed);
        }

        public IResult Update(RetroCategory retroCategory)
        {
            _retroCategoryDal.Update(retroCategory);
            return new SuccessResult(Messages.RetroCategoryUpdated);
        }
    }
}
