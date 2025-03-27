using DotNet.Meteor.HotReload.Plugin;
using Microsoft.Extensions.Logging;
using Tronzelas.Client.Main.NavigationService;
using Tronzelas.Client.ViewModel.INavigationService;

namespace Tronzelas.Client.Main;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			#if DEBUG
			.EnableHotReload()
			#endif
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("Roboto-Regular.ttf", "Roboto");
				fonts.AddFont("Roboto-Bold.ttf", "RobotoBold");
				fonts.AddFont("Roboto-Medium.ttf", "RobotoMedium");
				fonts.AddFont("Roboto-Italic.ttf", "RobotoItalic");
				fonts.AddFont("Roboto-SemiBold.ttf", "RobotoSemiBold");

			});

			builder.Services.AddTransient<INavigationServices, NavigationServices>();
			

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
