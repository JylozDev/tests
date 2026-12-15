namespace Game.Battle.Target;

public class PreferredTargetModel
{
	private readonly TargetModel _target; //Field offset: 0x10
	private readonly TargetModel _inVehicleTarget; //Field offset: 0x18

	public TargetModel PreferredTarget
	{
		 get { } //Length: 74
	}

	public PreferredTargetModel(TargetModel target, TargetModel inVehicleTarget) { }

	public TargetModel get_PreferredTarget() { }

}

