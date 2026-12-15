namespace Game.Battle.EntityModel.Plot;

public class PlotSchemeViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<PlotSchemeDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _plotView; //Field offset: 0x18
	[SerializeField]
	private AssetReference _mapView; //Field offset: 0x20
	[CompilerGenerated]
	private LoadedComponentContent<PlotView> <PlotView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private LoadedComponentContent<Renderer> <MapView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GroupsOrderList <GroupsOrder>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <MainBuildingSlot>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <CompoundWallSlot>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <OutbuildingSlots>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x60

	public private BuilderSlotViewDescription CompoundWallSlot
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

	public private GroupsOrderList GroupsOrder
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

	public private IdentifiedProperty<PlotSchemeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription MainBuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<Renderer> MapView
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

	public private BuilderSlotViewDescription OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<PlotView> PlotView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlotSchemeViewDescription() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_CompoundWallSlot() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public GroupsOrderList get_GroupsOrder() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<PlotSchemeDescription> get_Identified() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_MainBuildingSlot() { }

	[CompilerGenerated]
	public LoadedComponentContent<Renderer> get_MapView() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_OutbuildingSlots() { }

	[CompilerGenerated]
	public LoadedComponentContent<PlotView> get_PlotView() { }

	[CompilerGenerated]
	private void set_CompoundWallSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_GroupsOrder(GroupsOrderList value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<PlotSchemeDescription> value) { }

	[CompilerGenerated]
	private void set_MainBuildingSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_MapView(LoadedComponentContent<Renderer> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_OutbuildingSlots(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_PlotView(LoadedComponentContent<PlotView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

