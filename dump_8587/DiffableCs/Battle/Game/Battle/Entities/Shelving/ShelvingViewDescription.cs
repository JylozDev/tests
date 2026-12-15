namespace Game.Battle.Entities.Shelving;

public class ShelvingViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ShelvingDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<Vector3> <CargoSlotLocalPositions>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<Quaternion> <CargoSlotLocalRotations>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private AssetReference _view; //Field offset: 0x38
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private LoadedComponentContent<ShelvingEntityView> <View>k__BackingField; //Field offset: 0x48

	public private List<Vector3> CargoSlotLocalPositions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Quaternion> CargoSlotLocalRotations
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<ShelvingDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<ShelvingEntityView> View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ShelvingViewDescription() { }

	[CompilerGenerated]
	public List<Vector3> get_CargoSlotLocalPositions() { }

	[CompilerGenerated]
	public List<Quaternion> get_CargoSlotLocalRotations() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ShelvingDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LoadedComponentContent<ShelvingEntityView> get_View() { }

	[CompilerGenerated]
	private void set_CargoSlotLocalPositions(List<Vector3> value) { }

	[CompilerGenerated]
	private void set_CargoSlotLocalRotations(List<Quaternion> value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ShelvingDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_View(LoadedComponentContent<ShelvingEntityView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

