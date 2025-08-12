using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete
{
    public class FeedbackManager : IFeedbackService
    {
        IFeedbackDal _feedbackDal;
        public FeedbackManager(IFeedbackDal feedbackDal)
        {
            _feedbackDal = feedbackDal;
        }
        public IResult Add(Feedback feedback)
        {
            _feedbackDal.Add(feedback);
            return new SuccessResult(Messages.FeedbackAdded);
        }

        public IResult Delete(Feedback feedback)
        {
            _feedbackDal.Delete(feedback);
            return new SuccessResult(Messages.FeedbackDeleted);
        }

        public IDataResult<List<Feedback>> GetAllByRetroId(Guid retroId)
        {
            var result = _feedbackDal.GetAll(f => f.RetroId == retroId && !f.IsDeleted);

            if (result == null || result.Count == 0)
                return new ErrorDataResult<List<Feedback>>(result, Messages.FeedbackNotFound);

            return new SuccessDataResult<List<Feedback>>(result, Messages.FeedbackListed);
        }

        public IDataResult<Feedback> GetFeedbackByCategoryId(Guid categoryId)
        {
            var result = _feedbackDal.Get(f => f.CategoryId == categoryId);

            if (result == null)
                return new ErrorDataResult<Feedback>(result, Messages.FeedbackNotFound);

            return new SuccessDataResult<Feedback>(result, Messages.FeedbackListed);
        }

        public IResult Update(Feedback feedback)
        {
            _feedbackDal.Update(feedback);
            return new SuccessResult(Messages.FeedbackUpdated);
        }

        public IResult SetFeedbackDeletionStatus(Feedback feedback)
        {
            feedback.IsDeleted = true;
            _feedbackDal.Update(feedback);
            return new SuccessResult(Messages.FeedbackDeleted);
        }

        public IResult VoteForFeedback(Feedback feedback)
        {
            feedback.Score++;
            _feedbackDal.Update(feedback);
            return new SuccessResult(Messages.FeedbackVoted);
        }
    }
}
