namespace Tripolygon.UModeler.UI;

public abstract class Application : IServiceProvider, INotifyPropertyChanged
{
	private class ApplicationScope : IDisposable
	{
		private readonly Application application; //Field offset: 0x10

		public ApplicationScope(Application application) { }

		public override void Dispose() { }

	}

	private static readonly List<Application> ApplicationList; //Field offset: 0x0
	private static Application current; //Field offset: 0x8
	[CompilerGenerated]
	private static EventHandler CurrentChanged; //Field offset: 0x10
	[CompilerGenerated]
	private static Application <DefaultCurrent>k__BackingField; //Field offset: 0x18
	private readonly ApplicationServiceCollection services; //Field offset: 0x10
	private readonly PropertiesObject obj; //Field offset: 0x18
	private bool isActive; //Field offset: 0x20
	private EventHandler<ApplicationInitializedEventArgs> eventInitialized; //Field offset: 0x28
	private EventHandler<ApplicationReleasedEventArgs> eventReleased; //Field offset: 0x30
	[CompilerGenerated]
	private EventHandler Activated; //Field offset: 0x38
	[CompilerGenerated]
	private EventHandler Deactivated; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler<ApplicationUpdateEventArgs> Update; //Field offset: 0x48
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x50

	public event EventHandler Activated
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal static event EventHandler CurrentChanged
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	public event EventHandler Deactivated
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler<ApplicationInitializedEventArgs> Initialized
	{
		 add { } //Length: 175
		 remove { } //Length: 175
	}

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler<ApplicationReleasedEventArgs> Released
	{
		 add { } //Length: 175
		 remove { } //Length: 175
	}

	public event EventHandler<ApplicationUpdateEventArgs> Update
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public abstract string AssetPath
	{
		 get { } //Length: 0
	}

	internal abstract ColorSpace ColorSpace
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	public private static Application Current
	{
		 get { } //Length: 168
		private set { } //Length: 245
	}

	protected private static Application DefaultCurrent
	{
		[CompilerGenerated]
		private get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	public abstract string DisplayName
	{
		 get { } //Length: 0
	}

	public string DisplayVersion
	{
		 get { } //Length: 98
	}

	internal abstract Vector3 gridSize
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	internal abstract bool gridSnapActive
	{
		internal get { } //Length: 0
	}

	internal abstract bool gridSnapEnabled
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	internal abstract bool incrementalSnapActive
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	public private bool IsActive
	{
		 get { } //Length: 5
		private set { } //Length: 113
	}

	public abstract bool IsEditor
	{
		 get { } //Length: 0
	}

	internal abstract Vector3 move
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	public abstract float PixelsPerPoint
	{
		 get { } //Length: 0
	}

	public abstract OSPlatform Platform
	{
		 get { } //Length: 0
	}

	internal abstract float rotate
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	internal abstract float scale
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	public override float Scale
	{
		 get { } //Length: 9
	}

	internal abstract GameObject SelectionActiveGameObject
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	public abstract string Version
	{
		 get { } //Length: 0
	}

	private static Application() { }

	protected Application() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void Activate() { }

	[CompilerGenerated]
	public void add_Activated(EventHandler value) { }

	[CompilerGenerated]
	internal static void add_CurrentChanged(EventHandler value) { }

	[CompilerGenerated]
	public void add_Deactivated(EventHandler value) { }

	public void add_Initialized(EventHandler<ApplicationInitializedEventArgs> value) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public void add_Released(EventHandler<ApplicationReleasedEventArgs> value) { }

	[CompilerGenerated]
	public void add_Update(EventHandler<ApplicationUpdateEventArgs> value) { }

	private void Application_Update(object sender, ApplicationUpdateEventArgs e) { }

	internal abstract void ApplyTransformModifiedProperties(Transform transform, Vector3 localPostion, Quaternion localRotation, Vector3 localScale) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void Deactivate() { }

	public abstract string get_AssetPath() { }

	internal abstract ColorSpace get_ColorSpace() { }

	public static Application get_Current() { }

	[CompilerGenerated]
	private static Application get_DefaultCurrent() { }

	public abstract string get_DisplayName() { }

	public string get_DisplayVersion() { }

	internal abstract Vector3 get_gridSize() { }

	internal abstract bool get_gridSnapActive() { }

	internal abstract bool get_gridSnapEnabled() { }

	internal abstract bool get_incrementalSnapActive() { }

	public bool get_IsActive() { }

	public abstract bool get_IsEditor() { }

	internal abstract Vector3 get_move() { }

	public abstract float get_PixelsPerPoint() { }

	public abstract OSPlatform get_Platform() { }

	internal abstract float get_rotate() { }

	internal abstract float get_scale() { }

	public override float get_Scale() { }

	internal abstract GameObject get_SelectionActiveGameObject() { }

	public abstract string get_Version() { }

	internal abstract string GetAssetPath(object assetObject) { }

	public static string GetDisplayVersion(string packageVersion) { }

	public override object GetService(Type serviceType) { }

	public static void GetVersions(string packageVersion, out string major, out string minor, out string patch, out string branch, out string revision) { }

	public void GetVersions(out string major, out string minor, out string patch, out string branch, out string revision) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	protected void Initialize(bool isReloading, bool isPlaying) { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	internal abstract void PlaceGameObjectInCurrentStage(GameObject gameObject) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	protected void Release(bool isReloading) { }

	[CompilerGenerated]
	public void remove_Activated(EventHandler value) { }

	[CompilerGenerated]
	internal static void remove_CurrentChanged(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Deactivated(EventHandler value) { }

	public void remove_Initialized(EventHandler<ApplicationInitializedEventArgs> value) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void remove_Released(EventHandler<ApplicationReleasedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_Update(EventHandler<ApplicationUpdateEventArgs> value) { }

	internal abstract void set_ColorSpace(ColorSpace value) { }

	protected private static void set_Current(Application value) { }

	[CompilerGenerated]
	protected static void set_DefaultCurrent(Application value) { }

	internal abstract void set_gridSize(Vector3 value) { }

	internal abstract void set_gridSnapEnabled(bool value) { }

	internal abstract void set_incrementalSnapActive(bool value) { }

	private void set_IsActive(bool value) { }

	internal abstract void set_move(Vector3 value) { }

	internal abstract void set_rotate(float value) { }

	internal abstract void set_scale(float value) { }

	internal abstract void set_SelectionActiveGameObject(GameObject value) { }

	public abstract void SetDelayCall(Action delayAction) { }

	internal abstract void SetDirty(object assetObject) { }

	internal abstract Vector3 Snap(Vector3 size) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void UpdateInternal(float deltaTime) { }

	internal abstract Vector3 WorldGridPosition(Transform transform, Vector3 localPosition) { }

}

