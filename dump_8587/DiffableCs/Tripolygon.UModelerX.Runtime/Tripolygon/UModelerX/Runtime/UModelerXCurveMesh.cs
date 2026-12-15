namespace Tripolygon.UModelerX.Runtime;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class UModelerXCurveMesh : MonoBehaviour, ISerializationCallbackReceiver, INotifyPropertyChanged, IEditorObject
{
	internal sealed class ActivateCurveMeshDelegate : MulticastDelegate
	{

		public ActivateCurveMeshDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(UModelerXCurveMesh curveMesh, AsyncCallback callback, object object) { }

		public override bool EndInvoke(IAsyncResult result) { }

		public override bool Invoke(UModelerXCurveMesh curveMesh) { }

	}

	[CompilerGenerated]
	private static EventHandler Awaked; //Field offset: 0x0
	public const string DefaultName = "UModelerX CurveMesh"; //Field offset: 0x0
	[CompilerGenerated]
	private static EventHandler Destoyed; //Field offset: 0x8
	public static ActivateCurveMeshDelegate CheckActivateDelegate; //Field offset: 0x10
	private readonly PropertiesObject obj; //Field offset: 0x20
	private bool isEnabled; //Field offset: 0x28
	internal bool isDisposedInternal; //Field offset: 0x29
	[SerializeField]
	private string guid; //Field offset: 0x30
	[SerializeField]
	private string currentEditor; //Field offset: 0x38
	[SerializeField]
	private UModelerXCurveMeshData curveMeshData; //Field offset: 0x40
	private UModelerXCurveSelectionData curveMeshSelectionData; //Field offset: 0x48
	[SerializeField]
	private Mesh mesh; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler Enabled; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler Disabled; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler Entered; //Field offset: 0x68
	[CompilerGenerated]
	private EventHandler Exited; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler Disposed; //Field offset: 0x78
	[CompilerGenerated]
	private EventHandler Built; //Field offset: 0x80
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x88

	public static event EventHandler Awaked
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event EventHandler Built
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public static event EventHandler Destoyed
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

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
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public override string CurrentEditor
	{
		 get { } //Length: 5
		 set { } //Length: 97
	}

	public UModelerXCurveMeshData CurveMeshData
	{
		 get { } //Length: 5
	}

	public UModelerXCurveSelectionData CurveMeshSelectionData
	{
		 get { } //Length: 5
	}

	public override string GUID
	{
		 get { } //Length: 5
	}

	public private override bool IsEnabled
	{
		 get { } //Length: 5
		private set { } //Length: 113
	}

	public Mesh Mesh
	{
		 get { } //Length: 5
		 set { } //Length: 112
	}

	public UModelerXCurveMesh() { }

	[CompilerGenerated]
	public static void add_Awaked(EventHandler value) { }

	[CompilerGenerated]
	public void add_Built(EventHandler value) { }

	[CompilerGenerated]
	public static void add_Destoyed(EventHandler value) { }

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

	private void CurveMeshData_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	public void ElementSelectionChanged() { }

	public static UModelerXCurveMesh FindByInstanceID(int instanceID) { }

	public override string get_CurrentEditor() { }

	public UModelerXCurveMeshData get_CurveMeshData() { }

	public UModelerXCurveSelectionData get_CurveMeshSelectionData() { }

	public override string get_GUID() { }

	public override bool get_IsEnabled() { }

	public Mesh get_Mesh() { }

	public float GetBottomPoint() { }

	public Vector3 GetCenterPos() { }

	public override GameObject GetGameObject() { }

	public float GetTopPoint() { }

	public override Transform GetTransform() { }

	public AABB GetWorldAABB() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void InvokeEnteredEventHandler() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void InvokeExitEventHandler() { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void InvokeRefresh() { }

	public override bool IsCheckActivate() { }

	private bool IsInPrefabStage() { }

	protected void OnAwaked(EventArgs e) { }

	protected override void OnBuilt(EventArgs e) { }

	public void OnClone(UModelerXCurveMesh sourceCurveMesh) { }

	protected void OnDestroyed(EventArgs e) { }

	private void OnDisable() { }

	protected override void OnDisabled(EventArgs e) { }

	private void OnEnable() { }

	protected override void OnEnabled(EventArgs e) { }

	public override void OnEnterEditor() { }

	public override void OnExitEditor() { }

	public override void OnInitialize() { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[CompilerGenerated]
	public static void remove_Awaked(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Built(EventHandler value) { }

	[CompilerGenerated]
	public static void remove_Destoyed(EventHandler value) { }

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

	public void RunEnable() { }

	public override void set_CurrentEditor(string value) { }

	private void set_IsEnabled(bool value) { }

	public void set_Mesh(Mesh value) { }

	private void Start() { }

	private override int Tripolygon.UModelerX.Runtime.IEditorObject.GetInstanceID() { }

	public void TurnOn() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	public void UpdateLine() { }

	public void UpdateMesh(bool isDirty = true) { }

}

