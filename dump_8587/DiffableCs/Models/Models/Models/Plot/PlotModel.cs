namespace Models.Models.Plot;

public class PlotModel
{
	[CompilerGenerated]
	private sealed class <GetPlotCars>d__66 : IEnumerable<IPlotCarModel>, IEnumerable, IEnumerator<IPlotCarModel>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IPlotCarModel <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public PlotModel <>4__this; //Field offset: 0x28
		private PlotCarGarageModel <mainBuildingCarGarage>5__2; //Field offset: 0x30
		private IEnumerator<PlotCarSlotDescription> <>7__wrap2; //Field offset: 0x38
		private IEnumerator<OutbuildingSlotDescription> <>7__wrap3; //Field offset: 0x40

		private override IPlotCarModel System.Collections.Generic.IEnumerator<Models.Models.PlotCarModel.IPlotCarModel>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetPlotCars>d__66(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IPlotCarModel> System.Collections.Generic.IEnumerable<Models.Models.PlotCarModel.IPlotCarModel>.GetEnumerator() { }

		[DebuggerHidden]
		private override IPlotCarModel System.Collections.Generic.IEnumerator<Models.Models.PlotCarModel.IPlotCarModel>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetPlotHelicopters>d__67 : IEnumerable<PlotHelicopterModel>, IEnumerable, IEnumerator<PlotHelicopterModel>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private PlotHelicopterModel <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public PlotModel <>4__this; //Field offset: 0x28
		private IEnumerator<OutbuildingSlotDescription> <>7__wrap1; //Field offset: 0x30
		private PlotHelicopterGarageModel <outbuildingGarage>5__3; //Field offset: 0x38
		private IEnumerator<PlotHelicopterSlotDescription> <>7__wrap3; //Field offset: 0x40

		private override PlotHelicopterModel System.Collections.Generic.IEnumerator<Models.Models.PlotHelicopter.PlotHelicopterModel>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetPlotHelicopters>d__67(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<PlotHelicopterModel> System.Collections.Generic.IEnumerable<Models.Models.PlotHelicopter.PlotHelicopterModel>.GetEnumerator() { }

		[DebuggerHidden]
		private override PlotHelicopterModel System.Collections.Generic.IEnumerator<Models.Models.PlotHelicopter.PlotHelicopterModel>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly PlotData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PlotSlotDescription <PlotSlotDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PlotDescription <PlotDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly PlotSchemeDescription <PlotSchemeDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly PlotInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly PlotDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ArchitectTableModel <ArchitectTable>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<MainBuildingDescription> <MainBuildingSlot>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IMainBuildingModel <MainBuilding>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveModel<CompoundWallDescription> <CompoundWallSlot>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ICompoundWallModel <CompoundWall>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, IPrimitiveModel`1<OutbuildingDescription>> <OutbuildingSlots>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingModel> <Outbuildings>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly BuildingLootModel <MainBuildingLoot>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly BuildingLootModel <CompoundWallLoot>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, BuildingLootModel> <OutbuildingLoots>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ChangeBuildingExpiringResource>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ChangeFurnitureExpiringResource>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ClanBonusModel <ClanBonus>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly VipModel <Vip>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly List<PhysicsBodyId> <BlockingCollidersBodies>k__BackingField; //Field offset: 0xB8

	public ArchitectTableModel ArchitectTable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<PhysicsBodyId> BlockingCollidersBodies
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel ChangeBuildingExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel ChangeFurnitureExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBonusModel ClanBonus
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICompoundWallModel CompoundWall
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingLootModel CompoundWallLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<CompoundWallDescription> CompoundWallSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotData Data
	{
		 get { } //Length: 5
	}

	public PlotDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PlotInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IMainBuildingModel MainBuilding
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingLootModel MainBuildingLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<MainBuildingDescription> MainBuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, BuildingLootModel> OutbuildingLoots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingModel> Outbuildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, IPrimitiveModel`1<OutbuildingDescription>> OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long OwnerPublicId
	{
		 get { } //Length: 79
	}

	public PlotDescription PlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotSchemeDescription PlotSchemeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotSlotDescription PlotSlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VipModel Vip
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotModel(int id, PlotDescription plotDescription, PlotSchemeDescription plotSchemeDescription, PlotData data) { }

	[CompilerGenerated]
	public ArchitectTableModel get_ArchitectTable() { }

	[CompilerGenerated]
	public List<PhysicsBodyId> get_BlockingCollidersBodies() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ChangeBuildingExpiringResource() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ChangeFurnitureExpiringResource() { }

	[CompilerGenerated]
	public ClanBonusModel get_ClanBonus() { }

	[CompilerGenerated]
	public ICompoundWallModel get_CompoundWall() { }

	[CompilerGenerated]
	public BuildingLootModel get_CompoundWallLoot() { }

	[CompilerGenerated]
	public IPrimitiveModel<CompoundWallDescription> get_CompoundWallSlot() { }

	public PlotData get_Data() { }

	[CompilerGenerated]
	public PlotDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public PlotInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public IMainBuildingModel get_MainBuilding() { }

	[CompilerGenerated]
	public BuildingLootModel get_MainBuildingLoot() { }

	[CompilerGenerated]
	public IPrimitiveModel<MainBuildingDescription> get_MainBuildingSlot() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, BuildingLootModel> get_OutbuildingLoots() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingModel> get_Outbuildings() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, IPrimitiveModel`1<OutbuildingDescription>> get_OutbuildingSlots() { }

	public long get_OwnerPublicId() { }

	[CompilerGenerated]
	public PlotDescription get_PlotDescription() { }

	[CompilerGenerated]
	public PlotSchemeDescription get_PlotSchemeDescription() { }

	[CompilerGenerated]
	public PlotSlotDescription get_PlotSlotDescription() { }

	[CompilerGenerated]
	public VipModel get_Vip() { }

	[IteratorStateMachine(typeof(<GetPlotCars>d__66))]
	public IEnumerable<IPlotCarModel> GetPlotCars() { }

	[IteratorStateMachine(typeof(<GetPlotHelicopters>d__67))]
	public IEnumerable<PlotHelicopterModel> GetPlotHelicopters() { }

}

