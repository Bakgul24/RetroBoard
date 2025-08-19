using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete
{
    public class RetroSettingManager : IRetroSettingService
    {
        IRetroSettingDal _retroSettingDal;
        public RetroSettingManager(IRetroSettingDal retroSettingDal)
        {
            _retroSettingDal = retroSettingDal;
        }

        public IResult Add(RetroSetting retroSetting)
        {
            _retroSettingDal.Add(retroSetting);
            return new SuccessResult(Messages.RetroSettingAdded);
        }

        public IResult AddMultiple(List<RetroSetting> retroSettings)
        {
            _retroSettingDal.AddMultiple(retroSettings);
            return new SuccessResult(Messages.RetroSettingAdded);
        }

        public IResult Delete(RetroSetting retroSetting)
        {
            _retroSettingDal.Delete(retroSetting);
            return new SuccessResult(Messages.RetroSettingDeleted);
        }

        public IDataResult<RetroSetting> GetRetroSettingByRetroId(Guid retroId)
        {
            var result = _retroSettingDal.Get(r => r.RetroId == retroId);
            
            if (result == null)
                return new ErrorDataResult<RetroSetting>(result, Messages.RetroSettingNotFound );

            return new SuccessDataResult<RetroSetting>(result, Messages.RetroSettingListed);
        }

        public IResult Update(RetroSetting retroSetting)
        {
            _retroSettingDal.Update(retroSetting);
            return new SuccessResult(Messages.RetroSettingUpdated);
        }
    }
}
