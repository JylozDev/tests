namespace Tripolygon.UModelerX.Runtime;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class UModelerXEditableMesh : MonoBehaviour, ISerializationCallbackReceiver, INotifyPropertyChanged, IEditorObject
{
	internal sealed class ActivateModelerDelegate : MulticastDelegate
	{

		public ActivateModelerDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(UModelerXEditableMesh modeler, AsyncCallback callback, object object) { }

		public override bool EndInvoke(IAsyncResult result) { }

		public override bool Invoke(UModelerXEditableMesh modeler) { }

	}

	internal sealed class EdMeshModifiedDelegate : MulticastDelegate
	{

		public EdMeshModifiedDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(EdMesh edMesh, UMXCommandModificationType modificationType, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(EdMesh edMesh, UMXCommandModificationType modificationType) { }

	}

	public static EdMeshModifiedDelegate OnEdMeshModifiedDelegate; //Field offset: 0x0
	[CompilerGenerated]
	private static EventHandler Awaked; //Field offset: 0x8
	[CompilerGenerated]
	private static EventHandler Destoyed; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<UModelerXEditableMesh> PreBuild; //Field offset: 0x18
	public static ActivateModelerDelegate CheckActivateDelegate; //Field offset: 0x20
	private bool IsDelayCall; //Field offset: 0x20
	private readonly PropertiesObject obj; //Field offset: 0x28
	private MaterialCollection materialCollection; //Field offset: 0x30
	[FormerlySerializedAs("modifierStack")]
	[SerializeField]
	private UMXModifierCollection modifierStack; //Field offset: 0x38
	[CompilerGenerated]
	private EventHandler Enabled; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler Disabled; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler Entered; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler Exited; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler Disposed; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler Built; //Field offset: 0x68
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x70
	public Action OnTransform; //Field offset: 0x78
	[FormerlySerializedAs("texturepaintdata")]
	[SerializeField]
	public List<TexturePaintData> texturePaintData; //Field offset: 0x80
	private bool isPaintDataInitialized; //Field offset: 0x88
	private readonly UMXBuilder builder; //Field offset: 0x90
	private bool isEnabled; //Field offset: 0x98
	internal bool isPrefabInternal; //Field offset: 0x99
	internal bool isDisposedInternal; //Field offset: 0x9A
	internal bool isDetectRiggingChanged; //Field offset: 0x9B
	[SerializeField]
	private bool isRiggingEnabled; //Field offset: 0x9C
	[SerializeField]
	private bool isPaintingEnabled; //Field offset: 0x9D
	[SerializeField]
	private string currentEditor; //Field offset: 0xA0
	[SerializeField]
	private List<Material> materials; //Field offset: 0xA8
	[SerializeField]
	public List<String> materialsPath; //Field offset: 0xB0
	[SerializeField]
	private int currentMaterialIndex; //Field offset: 0xB8
	[SerializeField]
	private RenderableMesh renderableMesh; //Field offset: 0xC0
	[SerializeReference]
	private SourceMesh sourceMesh; //Field offset: 0xC8
	[SerializeField]
	private string sourceMeshRendererGUID; //Field offset: 0xD0
	[SerializeField]
	private string guid; //Field offset: 0xD8
	[SerializeField]
	public UModelerXEditableMeshOptions localOptions; //Field offset: 0xE0
	[SerializeField]
	internal UModelerXHotspot hotspotObject; //Field offset: 0x100
	[SerializeReference]
	private UMXObjectData saveData; //Field offset: 0x108
	[SerializeField]
	public bool IsSaveDataLoaded; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private bool <IsDirtySaveData>k__BackingField; //Field offset: 0x111
	private bool isStackSaving; //Field offset: 0x112
	private SourceMesh sourceMeshPush; //Field offset: 0x118
	private bool IsSaveDataLoadedPush; //Field offset: 0x120
	private bool IsDirtySaveDataPush; //Field offset: 0x121
	private UMXModifierCollection modifierStackPush; //Field offset: 0x128

	public static event EventHandler Awaked
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event EventHandler Built
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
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

	public static event Action<UModelerXEditableMesh> PreBuild
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override string CurrentEditor
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	public TexturePaintData CurrentPaintData
	{
		 get { } //Length: 133
	}

	public override string GUID
	{
		 get { } //Length: 8
	}

	public UModelerXHotspot HotspotObject
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public Guid ID
	{
		 get { } //Length: 44
	}

	public bool IsDirtySaveData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public private override bool IsEnabled
	{
		 get { } //Length: 8
		private set { } //Length: 116
	}

	public private bool IsPaintingEnabled
	{
		 get { } //Length: 8
		private set { } //Length: 116
	}

	public bool IsRiggingEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public MaterialCollection Materials
	{
		 get { } //Length: 126
	}

	public List<Material> MaterialsList
	{
		 get { } //Length: 8
	}

	public UMXModifierCollection Modifiers
	{
		 get { } //Length: 5
	}

	public int PaintDataCount
	{
		 get { } //Length: 63
	}

	public Material[] RenderMaterials
	{
		 get { } //Length: 335
	}

	public UMXObjectData SaveData
	{
		 get { } //Length: 8
		 set { } //Length: 289
	}

	public SourceMesh SourceMesh
	{
		 get { } //Length: 8
	}

	public TexturePaintData[] TexturePaintDataArray
	{
		 get { } //Length: 71
	}

	public UModelerXEditableMesh() { }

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
	public static void add_PreBuild(Action<UModelerXEditableMesh> value) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	private void Awake() { }

	public void Build(bool bTopologyChanged = false) { }

	public void CheckInitialize() { }

	private bool CheckRenderableBuild(out EdBuildHint hint) { }

	private void CompileModifiers() { }

	public MeshCollider CreateMeshCollider() { }

	private void Current_DelayCall() { }

	public void DestroyMeshCollider() { }

	public void DuplicateRenderableMesh(UModelerXEditableMesh sourceModelerMesh) { }

	public void ElementSelectionChanged() { }

	public void EnablePainting(bool enable) { }

	public void EnableRigging(bool enable) { }

	public static UModelerXEditableMesh FindByInstanceID(int instanceID) { }

	public override string get_CurrentEditor() { }

	public TexturePaintData get_CurrentPaintData() { }

	public override string get_GUID() { }

	public UModelerXHotspot get_HotspotObject() { }

	public Guid get_ID() { }

	[CompilerGenerated]
	public bool get_IsDirtySaveData() { }

	public override bool get_IsEnabled() { }

	public bool get_IsPaintingEnabled() { }

	public bool get_IsRiggingEnabled() { }

	public MaterialCollection get_Materials() { }

	public List<Material> get_MaterialsList() { }

	public UMXModifierCollection get_Modifiers() { }

	public int get_PaintDataCount() { }

	public Material[] get_RenderMaterials() { }

	public UMXObjectData get_SaveData() { }

	public SourceMesh get_SourceMesh() { }

	public TexturePaintData[] get_TexturePaintDataArray() { }

	public UMXBuilder GetBuilder() { }

	public EdMesh GetCollapseMesh(int modifierIndex) { }

	public int GetCurrentMaterialIndex() { }

	public EdMesh GetEdMesh() { }

	public override GameObject GetGameObject() { }

	public TexturePaintData GetPaintData(int index) { }

	public RenderableMesh GetRawRenderableMesh() { }

	public RenderableMesh GetRenderableMesh() { }

	public string GetRendererGUID() { }

	public EdElemSelection GetSelection() { }

	public override Transform GetTransform() { }

	internal void InitializePaintData() { }

	public void InitRenderableMesh() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void InvokeEnteredEventHandler() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void InvokeExitEventHandler() { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal void InvokeRefresh() { }

	public override bool IsCheckActivate() { }

	public void LoadUModelerXEditableMesh() { }

	public void LoadUMXObjectData() { }

	private void MaterialCollection_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	public void OldLoadUMXObjectData(bool forceLoad = false) { }

	protected override void OnAfterDeserialize() { }

	protected void OnAwaked(EventArgs e) { }

	protected override void OnBeforeSerialize() { }

	protected override void OnBuilt(EventArgs e) { }

	public void OnClone(UModelerXEditableMesh sourceModelerMesh) { }

	private void OnDestroy() { }

	protected void OnDestroyed(EventArgs e) { }

	private void OnDisable() { }

	protected override void OnDisabled(EventArgs e) { }

	private void OnEnable() { }

	protected override void OnEnabled(EventArgs e) { }

	protected override void OnEntered(EventArgs e) { }

	public override void OnEnterEditor() { }

	protected override void OnExited(EventArgs e) { }

	public override void OnExitEditor() { }

	public override void OnInitialize() { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	public void OnTexturePaintDataPop() { }

	public void OnTexturePaintDataPush() { }

	public void OnTexturePaintPostSave() { }

	public void OnUndoUVChange() { }

	public void OnUVChanged() { }

	private void PaintData_Materials_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) { }

	private void PaintData_Materials_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	public void PostSave() { }

	public void PrepareSave() { }

	public void RefreshMaterials() { }

	internal void ReleasePaintData() { }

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
	public static void remove_PreBuild(Action<UModelerXEditableMesh> value) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void ResetRendererGUID() { }

	public void ResetSourceMesh() { }

	public override void set_CurrentEditor(string value) { }

	public void set_HotspotObject(UModelerXHotspot value) { }

	[CompilerGenerated]
	public void set_IsDirtySaveData(bool value) { }

	private void set_IsEnabled(bool value) { }

	private void set_IsPaintingEnabled(bool value) { }

	public void set_IsRiggingEnabled(bool value) { }

	public void set_SaveData(UMXObjectData value) { }

	public void SetDirty(UMXCommandModificationType modificationType, EdBuildHint buildHint, EdMesh edMesh) { }

	public void SetPaintData(int index, TexturePaintData value) { }

	public void SetRendererGUID(string inSourceMeshRendererGUID) { }

	private override int Tripolygon.UModelerX.Runtime.IEditorObject.GetInstanceID() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private void Update() { }

	public void UpdateMeshCollider() { }

	public void UpdatePaintTextureData() { }

}

