using Autofac;
using Business.Abstract;
using Business.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFrameWork;

namespace Business.DependencyResolvers.Autofac
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<TeamManager>().As<ITeamService>().SingleInstance();
            builder.RegisterType<EfTeamDal>().As<ITeamDal>().SingleInstance();
            builder.RegisterType<CategoryManager>().As<ICategoryService>().SingleInstance();
            builder.RegisterType<EfCategoryDal>().As<ICategoryDal>().SingleInstance();
            builder.RegisterType<RetroManager>().As<IRetroService>().SingleInstance();
            builder.RegisterType<EfRetroDal>().As<IRetroDal>().SingleInstance();
            builder.RegisterType<RetroSettingManager>().As<IRetroSettingService>().SingleInstance();
            builder.RegisterType<EfRetroSettingDal>().As<IRetroSettingDal>().SingleInstance();
            builder.RegisterType<RetroCategoryManager>().As<IRetroCategoryService>().SingleInstance();
            builder.RegisterType<EfRetroCategoryDal>().As<IRetroCategoryDal>().SingleInstance();
            builder.RegisterType<FeedbackManager>().As<IFeedbackService>().SingleInstance();
            builder.RegisterType<EfFeedbackDal>().As<IFeedbackDal>().SingleInstance();
            builder.RegisterType<CommentManager>().As<ICommentService>().SingleInstance();
            builder.RegisterType<EfCommentDal>().As<ICommentDal>().SingleInstance();
        }
    }
}
