namespace Game.Battle.LootObject;

public class LootObjectViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<LootObjectItemDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Switch <TakeLootSwitch>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private bool <IsBigObject>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SpecialTakeActionName>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private AssetReference _lootObjectView; //Field offset: 0x30
	[SerializeField]
	private string _pictogram; //Field offset: 0x38
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private LoadedComponentContent<LootObjectView> <LootObjectView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x50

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

	public private IdentifiedProperty<LootObjectItemDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsBigObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LoadedComponentContent<LootObjectView> LootObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString SpecialTakeActionName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch TakeLootSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LootObjectViewDescription() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<LootObjectItemDescription> get_Identified() { }

	[CompilerGenerated]
	public bool get_IsBigObject() { }

	[CompilerGenerated]
	public LoadedComponentContent<LootObjectView> get_LootObjectView() { }

	[CompilerGenerated]
	public string get_Pictogram() { }

	[CompilerGenerated]
	public LocalizedString get_SpecialTakeActionName() { }

	[CompilerGenerated]
	public Switch get_TakeLootSwitch() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<LootObjectItemDescription> value) { }

	[CompilerGenerated]
	private void set_IsBigObject(bool value) { }

	[CompilerGenerated]
	private void set_LootObjectView(LoadedComponentContent<LootObjectView> value) { }

	[CompilerGenerated]
	private void set_Pictogram(string value) { }

	[CompilerGenerated]
	private void set_SpecialTakeActionName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_TakeLootSwitch(Switch value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

