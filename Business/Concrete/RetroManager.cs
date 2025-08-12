using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete
{
    public class RetroManager : IRetroService
    {
        IRetroDal _retroDal;
        public RetroManager(IRetroDal retroDal)
        {
            _retroDal = retroDal;
        }
        public IResult Add(Retro retro)
        {
            _retroDal.Add(retro);
            return new SuccessResult(Messages.RetroAdded);
        }

        public IResult Delete(Retro retro)
        {
            _retroDal.Delete(retro);
            return new SuccessResult(Messages.RetroDeleted);
        }

        public IDataResult<List<Retro>> GetAllByTeamId(Guid teamId)
        {
            var result = _retroDal.GetAll(r => r.TeamId == teamId);

            if (result == null || result.Count == 0)
                return new ErrorDataResult<List<Retro>>(result, Messages.RetroNotFound);

            return new SuccessDataResult<List<Retro>>(result, Messages.RetroListed);
        }

        public IResult Update(Retro retro)
        {
            _retroDal.Update(retro);
            return new SuccessResult(Messages.RetroUpdated);
        }
    }
}
