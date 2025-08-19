using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

using ITC2Wedstrijd.Data.IRepository;
using ITC2Wedstrijd.Data.Repository;

using ITC2Wedstrijd.ViewModels;
using ITC2Wedstrijd.Views;

using ITC2Wedstrijd.Services;
using ITC2Wedstrijd.Services.Interfaces;

namespace ITC2Wedstrijd
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            
            builder.Services.AddSingleton<CategorieRepository>();
            builder.Services.AddSingleton<ClubRepository>();
            builder.Services.AddSingleton<SportRepository>();
            builder.Services.AddSingleton<SpelerRepository>();
            builder.Services.AddSingleton<PloegRepository>();
            builder.Services.AddSingleton<SpelerPloegRepository>();
            builder.Services.AddSingleton<IWedstrijdRepository, WedstrijdRepository>();


            builder.Services.AddHttpClient<ITheSportsDbService, TheSportsDbService>(client =>
            {
                client.BaseAddress = new Uri("https://www.thesportsdb.com/api/v1/json/3/");
            });

            builder.Services.AddSingleton<ITrainerRepository, TrainerRepository>();



            builder.Services.AddTransient<CategoriePage>();
            builder.Services.AddTransient<ClubPage>();
            builder.Services.AddTransient<SportPage>();
            builder.Services.AddTransient<SpelerPage>();
            builder.Services.AddTransient<PloegPage>();
            builder.Services.AddTransient<ToewijzenPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<WedstrijdPage>();
            builder.Services.AddTransient<WedstrijdDetailPage>();
            builder.Services.AddTransient<ClubsPloegenPage>();
            builder.Services.AddTransient<PloegenSpelersPage>();
            builder.Services.AddTransient<PloegStatsPage>();
            builder.Services.AddTransient<TeamsApiPage>();
            builder.Services.AddTransient<TrainerToewijzenPage>();


            builder.Services.AddSingleton<CategorieViewModel>();
            builder.Services.AddSingleton<ClubViewModel>();
            builder.Services.AddSingleton<SportViewModel>();
            builder.Services.AddSingleton<SpelerViewModel>();
            builder.Services.AddSingleton<PloegViewModel>();
            builder.Services.AddTransient<ToewijzenViewModel>();
            builder.Services.AddTransient<BaseViewModel>();

            builder.Services.AddTransient<WedstrijdViewModel>();
            builder.Services.AddTransient<WedstrijdDetailViewModel>();
            builder.Services.AddTransient<ClubsPloegenViewModel>();
            builder.Services.AddTransient<PloegenSpelersViewModel>();
            builder.Services.AddTransient<PloegStatsViewModel>();
            builder.Services.AddTransient<TeamsApiViewModel>();
            builder.Services.AddTransient<TrainerToewijzenViewModel>();

            return builder.Build();
        }
    }
}
