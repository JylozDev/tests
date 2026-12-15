namespace Models.Models.SettlementPlotBaseModel;

public interface ISettlementPlotBaseModel
{

	public IPrimitiveModel<CompoundWallDescription> CompoundWallSlot
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> KinematicsInteractIgnoreRigidBodies
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<MainBuildingDescription> MainBuildingSlot
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> OutbuildingSlots
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<CompoundWallDescription> get_CompoundWallSlot() { }

	public IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> get_KinematicsInteractIgnoreRigidBodies() { }

	public IPrimitiveModel<MainBuildingDescription> get_MainBuildingSlot() { }

	public IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> get_OutbuildingSlots() { }

}

