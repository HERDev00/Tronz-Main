using DotNet.Meteor.HotReload.Plugin;
using Microsoft.Extensions.Logging;
using Tronzelas.Client.Main.Service;
//using Tronzelas.Client.ViewModel.Service;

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
			});

//builder.Services.AddSingleton<IMensagem, Mensagem>();			

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
