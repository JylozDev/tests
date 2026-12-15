namespace Game.Battle.Entities.Plot.Builder;

public class PlotMainBuildingView : MonoBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	public LocationPlanningBoardView LocationPlanningBoardView; //Field offset: 0x20
	[SerializeField]
	public LocationMailboxView LocationMailboxView; //Field offset: 0x28
	[SerializeField]
	public CarBenchView CarBenchView; //Field offset: 0x30
	[SerializeField]
	public PlotContainerView[] PlotContainersView; //Field offset: 0x38
	[SerializeField]
	public DoorEntityView[] Doors; //Field offset: 0x40
	[SerializeField]
	public WindowBlindsView[] WindowBlinds; //Field offset: 0x48
	[SerializeField]
	public List<DoorWithBlindsView> DoorsWithBlinds; //Field offset: 0x50
	[SerializeField]
	public KinematicObjectsControllerView[] KinematicObjectsControllers; //Field offset: 0x58
	[SerializeField]
	public LocationPlotBuilderPanelView BuilderPanelView; //Field offset: 0x60
	[SerializeField]
	public LaptopView LaptopView; //Field offset: 0x68
	[SerializeField]
	public MoneyWorkbenchView MoneyWorkbenchView; //Field offset: 0x70
	[SerializeField]
	public CustomizationInteractionView CustomizationInteractionView; //Field offset: 0x78
	[SerializeField]
	public ParticleEffectView[] ParticleEffectViews; //Field offset: 0x80
	[SerializeField]
	public CinemachineVirtualCamera PresentationCamera; //Field offset: 0x88
	[SerializeField]
	public PlotDefenseBlockView DefenseBlockView; //Field offset: 0x90
	[SerializeField]
	public List<OrientedBoundingBoxData> GrassObbs; //Field offset: 0x98
	[SerializeField]
	public List<AkRoom> AkRooms; //Field offset: 0xA0
	[SerializeField]
	public List<AkRoomPortal> AkPortals; //Field offset: 0xA8
	[SerializeField]
	public List<AkSurfaceReflector> AkSurfaceReflectors; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private List<RenderersCullingRoom> <RenderersCullingRooms>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <StorageRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <ShelvingRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FirstAidCabinetRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <CargoWorkbenchRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <CollectionTableRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xE0
	private readonly Dictionary<DoorEntityView, Int32> _doorsWithBlinds; //Field offset: 0xE8

	public private List<Int32> CargoWorkbenchRoomIdsBySlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<Int32> CollectionTableRoomIdsBySlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<Int32> FirstAidCabinetRoomIdsBySlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<RenderersCullingRoom> RenderersCullingRooms
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<Int32> ShelvingRoomIdsBySlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<Int32> StorageRoomIdsBySlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public PlotMainBuildingView() { }

	[CompilerGenerated]
	public List<Int32> get_CargoWorkbenchRoomIdsBySlotIndex() { }

	[CompilerGenerated]
	public List<Int32> get_CollectionTableRoomIdsBySlotIndex() { }

	[CompilerGenerated]
	public List<Int32> get_FirstAidCabinetRoomIdsBySlotIndex() { }

	[CompilerGenerated]
	public List<RenderersCullingRoom> get_RenderersCullingRooms() { }

	[CompilerGenerated]
	public List<Int32> get_ShelvingRoomIdsBySlotIndex() { }

	[CompilerGenerated]
	public List<Int32> get_StorageRoomIdsBySlotIndex() { }

	public int GetCollectionTableRoomId() { }

	public int GetRoomIdByCargoWorkbenchSlotIndex(int index) { }

	public int GetRoomIdByFirstAidCabinetSlotIndex(int index) { }

	public int GetRoomIdByShelvingSlotIndex(int index) { }

	public int GetRoomIdByStorageSlotIndex(int index) { }

	[CompilerGenerated]
	private void set_CargoWorkbenchRoomIdsBySlotIndex(List<Int32> value) { }

	[CompilerGenerated]
	private void set_CollectionTableRoomIdsBySlotIndex(List<Int32> value) { }

	[CompilerGenerated]
	private void set_FirstAidCabinetRoomIdsBySlotIndex(List<Int32> value) { }

	[CompilerGenerated]
	private void set_RenderersCullingRooms(List<RenderersCullingRoom> value) { }

	[CompilerGenerated]
	private void set_ShelvingRoomIdsBySlotIndex(List<Int32> value) { }

	[CompilerGenerated]
	private void set_StorageRoomIdsBySlotIndex(List<Int32> value) { }

	public bool TryGetWindowBlinds(DoorEntityView door, out int windowBlindsIndex) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

