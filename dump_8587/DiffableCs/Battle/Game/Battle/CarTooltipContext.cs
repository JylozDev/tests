namespace Game.Battle;

public class CarTooltipContext : ITooltipContext
{
	[CompilerGenerated]
	private readonly CarDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleTooltipOptions <Options>k__BackingField; //Field offset: 0x18

	public CarDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleTooltipOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CarTooltipContext(CarDescription description, VehicleTooltipOptions vehicleTooltipOptions = 0) { }

	[CompilerGenerated]
	public CarDescription get_Description() { }

	[CompilerGenerated]
	public VehicleTooltipOptions get_Options() { }

	public virtual string ToString() { }

}

