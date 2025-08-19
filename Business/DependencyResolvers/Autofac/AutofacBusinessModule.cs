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
            builder.RegisterType<TeamManager>().As<ITeamService>().InstancePerLifetimeScope();
            builder.RegisterType<EfTeamDal>().As<ITeamDal>().InstancePerLifetimeScope();
            builder.RegisterType<CategoryManager>().As<ICategoryService>().InstancePerLifetimeScope();
            builder.RegisterType<EfCategoryDal>().As<ICategoryDal>().InstancePerLifetimeScope();
            builder.RegisterType<RetroManager>().As<IRetroService>().InstancePerLifetimeScope();
            builder.RegisterType<EfRetroDal>().As<IRetroDal>().InstancePerLifetimeScope();
            builder.RegisterType<RetroSettingManager>().As<IRetroSettingService>().InstancePerLifetimeScope();
            builder.RegisterType<EfRetroSettingDal>().As<IRetroSettingDal>().InstancePerLifetimeScope();
            builder.RegisterType<RetroCategoryManager>().As<IRetroCategoryService>().InstancePerLifetimeScope();
            builder.RegisterType<EfRetroCategoryDal>().As<IRetroCategoryDal>().InstancePerLifetimeScope();
            builder.RegisterType<FeedbackManager>().As<IFeedbackService>().InstancePerLifetimeScope();
            builder.RegisterType<EfFeedbackDal>().As<IFeedbackDal>().InstancePerLifetimeScope();
            builder.RegisterType<CommentManager>().As<ICommentService>().InstancePerLifetimeScope();
            builder.RegisterType<EfCommentDal>().As<ICommentDal>().InstancePerLifetimeScope();
        }
    }
}
