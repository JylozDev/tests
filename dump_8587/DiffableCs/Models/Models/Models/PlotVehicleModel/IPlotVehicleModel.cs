namespace Models.Models.PlotVehicleModel;

public interface IPlotVehicleModel
{

	public IPlotVehicleSlotCollidersModel CollidersModel
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Boolean> HasCargo
	{
		 get { } //Length: 0
	}

	public bool HasColliders
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Boolean> HasFreeCargoSlot
	{
		 get { } //Length: 0
	}

	public bool HasTrunk
	{
		 get { } //Length: 0
	}

	public bool HasVehicle
	{
		 get { } //Length: 0
	}

	public int Id
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Boolean> IsTrunkEmpty
	{
		 get { } //Length: 0
	}

	public bool IsVehicleSpawned
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IPlotVehicleTransformModel TransformModel
	{
		 get { } //Length: 0
	}

	public BreachStateEntityModel TrunkBreachModel
	{
		 get { } //Length: 0
	}

	public InteractableObjectOpenedModel TrunkOpenedModel
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public IPlotVehicleSlotCollidersModel get_CollidersModel() { }

	public IPrimitiveModel<Boolean> get_HasCargo() { }

	public bool get_HasColliders() { }

	public IPrimitiveModel<Boolean> get_HasFreeCargoSlot() { }

	public bool get_HasTrunk() { }

	public bool get_HasVehicle() { }

	public int get_Id() { }

	public IPrimitiveModel<Boolean> get_IsTrunkEmpty() { }

	public bool get_IsVehicleSpawned() { }

	public IPlotVehicleTransformModel get_TransformModel() { }

	public BreachStateEntityModel get_TrunkBreachModel() { }

	public InteractableObjectOpenedModel get_TrunkOpenedModel() { }

	public void set_IsVehicleSpawned(bool value) { }

}

