
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Abstract
{
    public interface IFeedbackService
    {
        IDataResult<List<Feedback>> GetAllByRetroId(Guid retroId);
        IDataResult<Feedback> GetFeedbackById(Guid categoryId, Guid retroId);
        IResult SetFeedbackDeletionStatus(Feedback feedback, bool status);
        IResult Add(Feedback feedback);
        IResult Update(Feedback feedback);
        IResult Delete(Guid feedbackId);
        IResult VoteForFeedback(Feedback feedback);
    }
}
