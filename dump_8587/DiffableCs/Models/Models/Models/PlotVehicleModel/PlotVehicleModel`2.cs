namespace Models.Models.PlotVehicleModel;

public abstract class PlotVehicleModel : IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription>, IPlotVehicleModel
{
	private readonly PlotVehicleData<TVehicleDescription> _data; //Field offset: 0x0
	private readonly IPlotVehicleModelAdapter<TVehicleDescription> _plotVehicleModelAdapter; //Field offset: 0x0
	[CompilerGenerated]
	private readonly DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> <DescriptionModel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPlotVehicleTransformModel <TransformModel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPlotVehicleSlotCollidersModel <CollidersModel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly InteractableObjectOpenedModel <TrunkOpenedModel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsTrunkEmpty>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasFreeCargoSlot>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly BreachStateEntityModel <TrunkBreachModel>k__BackingField; //Field offset: 0x0

	public override IPlotVehicleSlotCollidersModel CollidersModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override LocationVehicleSlotDescription<TPlotVehicleSlotDescription> Description
	{
		 get { } //Length: 27
	}

	public override DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<Boolean> HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool HasColliders
	{
		 get { } //Length: 115
	}

	public override IPrimitiveModel<Boolean> HasFreeCargoSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool HasTrunk
	{
		 get { } //Length: 231
	}

	public override bool HasVehicle
	{
		 get { } //Length: 104
	}

	public override int Id
	{
		 get { } //Length: 35
	}

	public override IPrimitiveModel<Boolean> IsTrunkEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsVehicleSpawned
	{
		 get { } //Length: 79
		 set { } //Length: 88
	}

	public override IPlotVehicleTransformModel TransformModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BreachStateEntityModel TrunkBreachModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InteractableObjectOpenedModel TrunkOpenedModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override TVehicleDescription VehicleDescription
	{
		 get { } //Length: 79
	}

	protected PlotVehicleModel`2(PlotVehicleData<TVehicleDescription> data, IPlotVehicleModelAdapter<TVehicleDescription> plotVehicleModelAdapter) { }

	public override void Clear() { }

	[CompilerGenerated]
	public override IPlotVehicleSlotCollidersModel get_CollidersModel() { }

	public override LocationVehicleSlotDescription<TPlotVehicleSlotDescription> get_Description() { }

	[CompilerGenerated]
	public override DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> get_DescriptionModel() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_HasCargo() { }

	public override bool get_HasColliders() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_HasFreeCargoSlot() { }

	public override bool get_HasTrunk() { }

	public override bool get_HasVehicle() { }

	public override int get_Id() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_IsTrunkEmpty() { }

	public override bool get_IsVehicleSpawned() { }

	[CompilerGenerated]
	public override IPlotVehicleTransformModel get_TransformModel() { }

	[CompilerGenerated]
	public override BreachStateEntityModel get_TrunkBreachModel() { }

	[CompilerGenerated]
	public override InteractableObjectOpenedModel get_TrunkOpenedModel() { }

	public override TVehicleDescription get_VehicleDescription() { }

	public override void set_IsVehicleSpawned(bool value) { }

	public override void SetVehicle(TVehicleDescription vehicleDescription) { }

}

