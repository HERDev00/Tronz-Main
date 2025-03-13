using Android.App;
using Android.Runtime;

namespace Tronzelas.Client.Main;

<<<<<<< HEAD
# if Deg
	[Application(UsesCleartextTraffic = true)]
#else
	[Application]
#endif

=======
#if DEBUG
[Application(UsesCleartextTraffic = true)]
#else
[Application]
#endif
>>>>>>> b07cd7e4321c803834f9c6ef58301cecf4aaeef6
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
