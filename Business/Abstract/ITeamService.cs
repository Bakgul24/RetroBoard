using Core.Utilities.Results;
using Entity.Concrete;

namespace Business.Abstract
{
    public interface ITeamService
    {
        IDataResult<List<Team>> GetAll();
        IResult Add(Team team);
        IResult Update(Team team);
        IResult Delete(Team team);
        IResult DeleteByTeamId(Guid teamId);
    }
}
