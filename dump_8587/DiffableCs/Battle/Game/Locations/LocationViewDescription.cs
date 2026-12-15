namespace Game.Locations;

public class LocationViewDescription : IIdentified, ISerializationCallbackReceiver
{
	internal enum VignetteStateType : int
	{
		Blue = 0,
		Yellow = 1,
	}

	[SerializeField]
	private string _id; //Field offset: 0x10
	[SerializeField]
	private AssetReference _staticGeometry; //Field offset: 0x18
	[SerializeField]
	private AssetReference _randomStaticGeometry; //Field offset: 0x20
	[SerializeField]
	private AssetReference _introCinematic; //Field offset: 0x28
	[SerializeField]
	private BreakableEffectViewDescriptions _breakableEffects; //Field offset: 0x30
	[SerializeField]
	private List<AssetReference> _standaloneScenes; //Field offset: 0x38
	[SerializeField]
	private List<AssetReference> _mobileScenes; //Field offset: 0x40
	[SerializeField]
	public Event Ambience; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Switch <LocationSwitch>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private VignetteStateType <VignetteState>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private SceneContent<LocationScreenView>[] <Scenes>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private List<ILoadedContent> <Loaded>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private List<String> <StandaloneGuids>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private List<String> <MobileGuids>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private NotInstantiateLoadedContent<TextAsset> <StaticGeometry>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private NotInstantiateLoadedContent<TextAsset> <RandomStaticGeometry>k__BackingField; //Field offset: 0x88
	private LoadedComponentContent<LocationIntroCinematicView> _loadedIntroCinematic; //Field offset: 0x90

	public BreakableEffectViewDescriptions BreakableEffectViewDescriptions
	{
		 get { } //Length: 5
	}

	public override string Id
	{
		 get { } //Length: 5
	}

	public private List<ILoadedContent> Loaded
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch LocationSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<String> MobileGuids
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<TextAsset> RandomStaticGeometry
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SceneContent<LocationScreenView>[] Scenes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<String> StandaloneGuids
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<TextAsset> StaticGeometry
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private VignetteStateType VignetteState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LocationViewDescription() { }

	public BreakableEffectViewDescriptions get_BreakableEffectViewDescriptions() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public List<ILoadedContent> get_Loaded() { }

	[CompilerGenerated]
	public Switch get_LocationSwitch() { }

	[CompilerGenerated]
	public List<String> get_MobileGuids() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<TextAsset> get_RandomStaticGeometry() { }

	[CompilerGenerated]
	public SceneContent<LocationScreenView>[] get_Scenes() { }

	[CompilerGenerated]
	public List<String> get_StandaloneGuids() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<TextAsset> get_StaticGeometry() { }

	[CompilerGenerated]
	public VignetteStateType get_VignetteState() { }

	private List<AssetReference> GetSceneReferenceList() { }

	[CompilerGenerated]
	private void set_Loaded(List<ILoadedContent> value) { }

	[CompilerGenerated]
	private void set_LocationSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_MobileGuids(List<String> value) { }

	[CompilerGenerated]
	private void set_RandomStaticGeometry(NotInstantiateLoadedContent<TextAsset> value) { }

	[CompilerGenerated]
	private void set_Scenes(SceneContent<LocationScreenView>[] value) { }

	[CompilerGenerated]
	private void set_StandaloneGuids(List<String> value) { }

	[CompilerGenerated]
	private void set_StaticGeometry(NotInstantiateLoadedContent<TextAsset> value) { }

	[CompilerGenerated]
	private void set_VignetteState(VignetteStateType value) { }

	public bool TryGetIntroCinematic(out LoadedComponentContent<LocationIntroCinematicView>& introCinematic) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

