namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[SerializeField]
	private AssetReference _prefab; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CargoChargeWorkbenchDescription> <Identified>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <CollectChargedCargoRewardProcess>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <CollectChargedCargoRewardAction>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <IdleMarker>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <WorkingMarker>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <DoneMarker>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private LoadedComponentContent<CargoChargeWorkbenchView> <Workbench>k__BackingField; //Field offset: 0x58

	public private LocalizedString CollectChargedCargoRewardAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString CollectChargedCargoRewardProcess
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

	public private MapMarkerType DoneMarker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CargoChargeWorkbenchDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MapMarkerType IdleMarker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<CargoChargeWorkbenchView> Workbench
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MapMarkerType WorkingMarker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public CargoChargeWorkbenchViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_CollectChargedCargoRewardAction() { }

	[CompilerGenerated]
	public LocalizedString get_CollectChargedCargoRewardProcess() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public MapMarkerType get_DoneMarker() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CargoChargeWorkbenchDescription> get_Identified() { }

	[CompilerGenerated]
	public MapMarkerType get_IdleMarker() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LoadedComponentContent<CargoChargeWorkbenchView> get_Workbench() { }

	[CompilerGenerated]
	public MapMarkerType get_WorkingMarker() { }

	[CompilerGenerated]
	private void set_CollectChargedCargoRewardAction(LocalizedString value) { }

	[CompilerGenerated]
	private void set_CollectChargedCargoRewardProcess(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_DoneMarker(MapMarkerType value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CargoChargeWorkbenchDescription> value) { }

	[CompilerGenerated]
	private void set_IdleMarker(MapMarkerType value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Workbench(LoadedComponentContent<CargoChargeWorkbenchView> value) { }

	[CompilerGenerated]
	private void set_WorkingMarker(MapMarkerType value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

