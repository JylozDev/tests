namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[SerializeField]
	private AssetReference _prefab; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CargoExchangeWorkbenchDescription> <Identified>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LoadedComponentContent<CargoExchangeWorkbenchView> <Workbench>k__BackingField; //Field offset: 0x38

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

	public private IdentifiedProperty<CargoExchangeWorkbenchDescription> Identified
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

	public private LoadedComponentContent<CargoExchangeWorkbenchView> Workbench
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoExchangeWorkbenchViewDescription() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CargoExchangeWorkbenchDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LoadedComponentContent<CargoExchangeWorkbenchView> get_Workbench() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CargoExchangeWorkbenchDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Workbench(LoadedComponentContent<CargoExchangeWorkbenchView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

