using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entity.Concrete;
using Entity.DTOs;

namespace Business.Concrete
{
    public class RetroManager : IRetroService
    {
        IRetroDal _retroDal;
        IRetroSettingService _retroSettingService;

        public RetroManager(IRetroDal retroDal, IRetroSettingService retroSettingService)
        {
            _retroDal = retroDal;
            _retroSettingService = retroSettingService;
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

        public IResult DeleteByRetroId(Guid retroId)
        {
            var result = _retroDal.Get(r => r.Id == retroId);

            _retroDal.Delete(result);
            return new SuccessResult(Messages.RetroDeleted);
        }

        public IResult AddRetroWithSettings(RetroWithSettingDto retroWithSetting)
        {
            var retro = new Retro
            {
                Name = retroWithSetting.Name,
                TeamId = Guid.Parse(retroWithSetting.TeamId)
            };

            var retroId = _retroDal.Add(retro);
            var retroSettings = new List<RetroSetting>();

            foreach (var setting in retroWithSetting.Settings)
            {
                var s = new RetroSetting
                {
                    Key = setting.Key,
                    Value = setting.Value,
                    Description = setting.Description,
                    RetroId = retroId
                };
                retroSettings.Add(s);
            }

            this._retroSettingService.AddMultiple(retroSettings);

            return new SuccessResult(Messages.RetroAdded);
        }
    }
}
