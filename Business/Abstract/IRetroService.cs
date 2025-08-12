
using Core.Utilities.Results;
using Entity.Concrete;

namespace Business.Abstract
{
    public interface IRetroService
    {
        IDataResult<List<Retro>> GetAllByTeamId(Guid teamId);
        IResult Add(Retro retro);
        IResult Update(Retro retro);
        IResult Delete(Retro retro);
    }
}
