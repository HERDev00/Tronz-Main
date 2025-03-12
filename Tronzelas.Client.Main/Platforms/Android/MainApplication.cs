using Android.App;
using Android.Runtime;

namespace Tronzelas.Client.Main;

# if Deg
	[Application(UsesCleartextTraffic = true)]
#else
	[Application]
#endif

public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
