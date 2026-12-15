namespace Tripolygon.UModelerX.Runtime;

public abstract class UMXModifier : ScriptableObject, ISerializationCallbackReceiver, IToolSetOwner, IUMXBuildObject, INotifyPropertyChanged, IObjectMode, IDisposable
{
	private readonly PropertiesObject obj; //Field offset: 0x18
	[SerializeField]
	private bool isEnabled; //Field offset: 0x20
	[SerializeField]
	private bool isObjectMode; //Field offset: 0x21
	[SerializeField]
	private string modifierID; //Field offset: 0x28
	private bool isDisposed; //Field offset: 0x30
	private bool isSelected; //Field offset: 0x31
	private UModelerXEditableMesh modelerMesh; //Field offset: 0x38
	protected EdBuildHint buildHint; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler Entered; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler Exited; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler Enabled; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler Disabled; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler Disposed; //Field offset: 0x68
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x70
	[CompilerGenerated]
	private bool <IsSuspended>k__BackingField; //Field offset: 0x78

	public event EventHandler Disabled
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler Disposed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler Enabled
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler Entered
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler Exited
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public EdBuildHint BuildHint
	{
		 get { } //Length: 5
	}

	public private Guid ID
	{
		 get { } //Length: 41
		private set { } //Length: 126
	}

	public int Index
	{
		 get { } //Length: 143
	}

	internal bool IsDisposed
	{
		internal get { } //Length: 5
	}

	public bool IsEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	public override bool IsObjectMode
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	public private bool IsSelected
	{
		 get { } //Length: 5
		private set { } //Length: 102
	}

	public override bool IsSuspended
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public abstract EdBuildVersion ModifierBuildVersion
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 7
		 set { } //Length: 278
	}

	protected UMXModifier() { }

	[CompilerGenerated]
	public void add_Disabled(EventHandler value) { }

	[CompilerGenerated]
	public void add_Disposed(EventHandler value) { }

	[CompilerGenerated]
	public void add_Enabled(EventHandler value) { }

	[CompilerGenerated]
	public void add_Entered(EventHandler value) { }

	[CompilerGenerated]
	public void add_Exited(EventHandler value) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public override void Dispose() { }

	internal void Enter() { }

	internal void Exit() { }

	public EdBuildHint get_BuildHint() { }

	public Guid get_ID() { }

	public int get_Index() { }

	internal bool get_IsDisposed() { }

	public bool get_IsEnabled() { }

	public override bool get_IsObjectMode() { }

	public bool get_IsSelected() { }

	[CompilerGenerated]
	public override bool get_IsSuspended() { }

	public abstract EdBuildVersion get_ModifierBuildVersion() { }

	public string get_Name() { }

	public override EditorMeshes GetEditorMeshes() { }

	public override IEditorObject GetEditorObject() { }

	public override IEditorObject[] GetEditorObjects() { }

	public UModelerXEditableMesh GetModeler() { }

	public override EdElemSelection GetSelection() { }

	internal void Initialize(UModelerXEditableMesh modelerMesh) { }

	[OnPropertyChanged("IsEnabled")]
	private void InvokeBuild() { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	protected override void OnAfterDeserialize() { }

	protected override void OnBeforeSerialize() { }

	protected override void OnDisabled(EventArgs e) { }

	protected override void OnDisposed(EventArgs e) { }

	public override void OnDuplicate(UModelerXEditableMesh modelerMesh, string sourceName) { }

	protected override void OnEnabled(EventArgs e) { }

	protected override void OnEnter() { }

	protected override void OnEntered(EventArgs e) { }

	protected override void OnExit() { }

	protected override void OnExited(EventArgs e) { }

	protected override void OnInitialize() { }

	[OnPropertyChanged("IsEnabled")]
	private void OnIsEnabledPropertyChanged() { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	protected override void OnRelease() { }

	protected override void OnTransformAllElement(Matrix4x4 applyMatrix4x4) { }

	internal void Release() { }

	[CompilerGenerated]
	public void remove_Disabled(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Disposed(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Enabled(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Entered(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Exited(EventHandler value) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	private void set_ID(Guid value) { }

	public void set_IsEnabled(bool value) { }

	public override void set_IsObjectMode(bool value) { }

	private void set_IsSelected(bool value) { }

	[CompilerGenerated]
	public void set_IsSuspended(bool value) { }

	public void set_Name(string value) { }

	internal void SetDeselected() { }

	internal void SetDirty(bool inTopologyChaged, EdBuildHint inModifierHint) { }

	public override void SetDirty(UMXCommandModificationType inModificationType, EdBuildHint inHint) { }

	protected void SetField(ref T field, T value, string propertyName, bool force) { }

	protected void SetField(ref T field, T value, string propertyName) { }

	internal void SetSelected() { }

	protected void SetStringField(ref string field, string value, string propertyName) { }

	public void TransformAllElement(Matrix4x4 applyMatrix4x4) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

