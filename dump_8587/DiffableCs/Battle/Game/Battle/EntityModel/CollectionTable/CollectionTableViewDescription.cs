namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CollectionTableDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReference _prefab; //Field offset: 0x28
	[CompilerGenerated]
	private LoadedComponentContent<CollectionTableView> <View>k__BackingField; //Field offset: 0x30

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

	public private IdentifiedProperty<CollectionTableDescription> Identified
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

	public private LoadedComponentContent<CollectionTableView> View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CollectionTableViewDescription() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CollectionTableDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LoadedComponentContent<CollectionTableView> get_View() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CollectionTableDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_View(LoadedComponentContent<CollectionTableView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

