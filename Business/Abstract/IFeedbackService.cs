
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Abstract
{
    public interface IFeedbackService
    {
        IDataResult<List<Feedback>> GetAllByRetroId(Guid retroId);
        IDataResult<Feedback> GetFeedbackByCategoryId(Guid categoryId);
        IResult SetFeedbackDeletionStatus(Feedback feedback);
        IResult Add(Feedback feedback);
        IResult Update(Feedback feedback);
        IResult Delete(Feedback feedback);
        IResult VoteForFeedback(Feedback feedback);
    }
}
