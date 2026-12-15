namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

public class CargoProductionWorkbenchViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[SerializeField]
	private AssetReference _prefab; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CargoProductionWorkbenchDescription> <Identified>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LoadedComponentContent<CargoProductionWorkbenchView> <Workbench>k__BackingField; //Field offset: 0x38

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

	public private IdentifiedProperty<CargoProductionWorkbenchDescription> Identified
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

	public private LoadedComponentContent<CargoProductionWorkbenchView> Workbench
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoProductionWorkbenchViewDescription() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CargoProductionWorkbenchDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LoadedComponentContent<CargoProductionWorkbenchView> get_Workbench() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CargoProductionWorkbenchDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Workbench(LoadedComponentContent<CargoProductionWorkbenchView> value) { }

}

