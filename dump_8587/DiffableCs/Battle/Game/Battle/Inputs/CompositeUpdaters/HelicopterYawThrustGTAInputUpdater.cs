namespace Game.Battle.Inputs.CompositeUpdaters;

public class HelicopterYawThrustGTAInputUpdater : IUpdater
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting; //Field offset: 0x18
	private readonly InputAction _thrust; //Field offset: 0x20
	private readonly InputAction _yaw; //Field offset: 0x28

	public HelicopterYawThrustGTAInputUpdater(BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> inputSetting, InputAction thrust, InputAction yaw) { }

	public override void Update() { }

}

