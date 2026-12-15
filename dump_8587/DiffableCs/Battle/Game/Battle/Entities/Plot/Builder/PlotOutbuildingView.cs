namespace Game.Battle.Entities.Plot.Builder;

public class PlotOutbuildingView : MonoBehaviour
{
	[SerializeField]
	public CarBenchView CarBenchView; //Field offset: 0x20
	[SerializeField]
	public HelicopterBenchView HelicopterBenchView; //Field offset: 0x28
	[SerializeField]
	public DoorEntityView[] Doors; //Field offset: 0x30
	[SerializeField]
	public KinematicObjectsControllerView[] KinematicObjectsControllers; //Field offset: 0x38
	[SerializeField]
	public LocationPlotBuilderPanelView BuilderPanelView; //Field offset: 0x40
	[SerializeField]
	public CinemachineVirtualCamera PresentationCamera; //Field offset: 0x48
	[SerializeField]
	public PlotDefenseBlockView DefenseBlockView; //Field offset: 0x50
	[SerializeField]
	public List<OrientedBoundingBoxData> GrassObbs; //Field offset: 0x58
	[SerializeField]
	public MethLaboratoryView MethLaboratoryView; //Field offset: 0x60
	[SerializeField]
	public List<AkRoom> AkRooms; //Field offset: 0x68
	[SerializeField]
	public List<AkRoomPortal> AkPortals; //Field offset: 0x70
	[SerializeField]
	public List<AkSurfaceReflector> AkSurfaceReflectors; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private List<RenderersCullingRoom> <RenderersCullingRooms>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <StorageRoomIdsBySlotIndex>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <ShelvingRoomIdsBySlotIndex>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FirstAidCabinetRoomIdsBySlotIndex>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <CargoWorkbenchRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <CargoProductionRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <CargoChargeRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <CollectionTableRoomIdsBySlotIndex>k__BackingField; //Field offset: 0xB8

	public private List<Int32> CargoChargeRoomIdsBySlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<Int32> CargoProductionRoomIdsBySlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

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
		private set { } //Length: 16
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

	public PlotOutbuildingView() { }

	[CompilerGenerated]
	public List<Int32> get_CargoChargeRoomIdsBySlotIndex() { }

	[CompilerGenerated]
	public List<Int32> get_CargoProductionRoomIdsBySlotIndex() { }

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

	public int GetRoomIdByCargoChargeSlotIndex(int index) { }

	public int GetRoomIdByCargoProductionSlotIndex(int index) { }

	public int GetRoomIdByCargoWorkbenchSlotIndex(int index) { }

	public int GetRoomIdByFirstAidCabinetSlotIndex(int index) { }

	public int GetRoomIdByShelvingSlotIndex(int index) { }

	public int GetRoomIdByStorageSlotIndex(int index) { }

	[CompilerGenerated]
	private void set_CargoChargeRoomIdsBySlotIndex(List<Int32> value) { }

	[CompilerGenerated]
	private void set_CargoProductionRoomIdsBySlotIndex(List<Int32> value) { }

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

}

