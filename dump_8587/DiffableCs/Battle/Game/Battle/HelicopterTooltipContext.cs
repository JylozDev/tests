namespace Game.Battle;

public class HelicopterTooltipContext : ITooltipContext
{
	[CompilerGenerated]
	private readonly HelicopterDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleTooltipOptions <Options>k__BackingField; //Field offset: 0x18

	public HelicopterDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleTooltipOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public HelicopterTooltipContext(HelicopterDescription description, VehicleTooltipOptions options = 0) { }

	[CompilerGenerated]
	public HelicopterDescription get_Description() { }

	[CompilerGenerated]
	public VehicleTooltipOptions get_Options() { }

	public virtual string ToString() { }

}

