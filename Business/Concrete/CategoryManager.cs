using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete
{
    public class CategoryManager : ICategoryService
    {
        ICategoryDal _categoryDal;
        public CategoryManager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public IDataResult<Category> GetCategoryByRetroId(Guid retroId)
        {
            var category = _categoryDal.Get(c => c.Id == retroId);

            if (retroId == Guid.Empty)
                return new ErrorDataResult<Category>(category, Messages.InvalidCategoryId);

            return new SuccessDataResult<Category>(category, Messages.CategoryFound);  
        }
        public IDataResult<List<Category>> GetAll()
        {
            var listOfCategoryDal = _categoryDal.GetAll();

            if (listOfCategoryDal.Count < 0)
                return new ErrorDataResult<List<Category>>(listOfCategoryDal, Messages.CategoryNotFound);

            return new SuccessDataResult<List<Category>>(listOfCategoryDal, Messages.CategoryFound);
        }

        public IResult Add(Category category)
        {
            _categoryDal.Add(category);
            return new SuccessResult(Messages.CategoryAdded);
        }

        public IResult Update(Category category)
        {
            _categoryDal.Update(category);
            return new SuccessResult(Messages.CategoryUpdated);
        }

        public IResult Delete(Category category)
        {
            _categoryDal.Delete(category);
            return new SuccessResult(Messages.CategoryDeleted);
        }
    }
}
