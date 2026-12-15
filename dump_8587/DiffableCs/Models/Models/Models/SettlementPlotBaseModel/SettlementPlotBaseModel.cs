namespace Models.Models.SettlementPlotBaseModel;

public abstract class SettlementPlotBaseModel : ISettlementPlotBaseModel
{
	[CompilerGenerated]
	private readonly IPrimitiveModel<MainBuildingDescription> <MainBuildingSlot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<CompoundWallDescription> <CompoundWallSlot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> <OutbuildingSlots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> <KinematicsInteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x28

	public override IPrimitiveModel<CompoundWallDescription> CompoundWallSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> KinematicsInteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<MainBuildingDescription> MainBuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected SettlementPlotBaseModel(SettlementPlotCommonPartData commonPartData, SettlementPlotClientPartData clientPartData) { }

	[CompilerGenerated]
	public override IPrimitiveModel<CompoundWallDescription> get_CompoundWallSlot() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> get_KinematicsInteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public override IPrimitiveModel<MainBuildingDescription> get_MainBuildingSlot() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> get_OutbuildingSlots() { }

}

