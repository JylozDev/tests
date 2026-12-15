namespace Tripolygon.UModeler.UI;

public abstract class ApplicationServiceBase : IApplicationService, IDisposable
{
	private Application application; //Field offset: 0x10
	private bool canDispose; //Field offset: 0x18
	private bool isDisposed; //Field offset: 0x19

	protected Application Application
	{
		 get { } //Length: 5
	}

	protected ApplicationServiceBase() { }

	private void Application_Initialized(object sender, ApplicationInitializedEventArgs e) { }

	private void Application_Released(object sender, ApplicationReleasedEventArgs e) { }

	protected Application get_Application() { }

	protected override object OnCreate(Application application) { }

	protected override void OnDispose() { }

	protected abstract void OnInitialize(bool isReloading, bool isPlaying) { }

	protected abstract void OnRelease(bool isReloading) { }

	private override void System.IDisposable.Dispose() { }

	private override object Tripolygon.UModeler.UI.IApplicationService.Create(Application application) { }

}

