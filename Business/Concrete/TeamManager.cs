using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete
{
    public class TeamManager : ITeamService
    {
        ITeamDal _teamDal;
        public TeamManager(ITeamDal teamDal)
        {
            _teamDal = teamDal;
        }

        public IResult Add(Team team)
        {
            _teamDal.Add(team);
            return new SuccessResult(Messages.TeamAdded);
        }

        public IResult Delete(Team team)
        {
            _teamDal.Delete(team);
            return new SuccessResult(Messages.TeamDeleted);
        }

        public IResult DeleteByTeamId(Guid teamId)
        {
            var team = _teamDal.Get(t => t.Id == teamId);
            if (team == null)
                return new ErrorResult("Takım bulunamadı");

            _teamDal.Delete(team);
            return new SuccessResult("Takım silindi");
        }

        public IDataResult<List<Team>> GetAll()
        {
            var listOfTeam = _teamDal.GetAll();
            if (listOfTeam.Count == 0)
                return new ErrorDataResult<List<Team>>(Messages.TeamNotFound);

            return new SuccessDataResult<List<Team>>(listOfTeam, Messages.TeamListed);
        }

        public IResult Update(Team team)
        {
            _teamDal.Update(team);
            return new SuccessResult(Messages.TeamUpdated);
        }
    }
}
