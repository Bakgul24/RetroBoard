
using Core.Utilities.Results;
using Entity.Concrete;

namespace Business.Abstract
{
    public interface IRetroSettingService
    {
        IDataResult<RetroSetting> GetRetroSettingByRetroId(Guid retroId);
        IResult Add(RetroSetting retroSetting);
        IResult AddMultiple(List<RetroSetting> retroSettings);
        IResult Update(RetroSetting retroSetting);
        IResult Delete(RetroSetting retroSetting);
    }
}
