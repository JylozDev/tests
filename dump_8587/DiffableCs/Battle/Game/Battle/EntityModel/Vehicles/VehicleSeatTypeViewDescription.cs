namespace Game.Battle.EntityModel.Vehicles;

public class VehicleSeatTypeViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<VehicleSeatTypeDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private int _driverSittingInVehicleAnimationIndex; //Field offset: 0x18
	[SerializeField]
	private int _leftSidePassengerSittingInVehicleAnimationIndex; //Field offset: 0x1C
	[SerializeField]
	private int _rightSidePassengerSittingInVehicleAnimationIndex; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<VehicleSeatTypeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VehicleSeatTypeViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<VehicleSeatTypeDescription> get_Identified() { }

	public int GetSitIndexByType(int seatType) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<VehicleSeatTypeDescription> value) { }

}

