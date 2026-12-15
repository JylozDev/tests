namespace Game.Battle.Inputs.Updaters.Keyboard;

public class KeyboardTiltHelicopterInputUpdater : IUpdater
{
	private readonly InputAction _pitchRoll; //Field offset: 0x10
	private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly HelicopterInputSetting _setting; //Field offset: 0x28

	public KeyboardTiltHelicopterInputUpdater(InputAction pitchRoll, HelicopterInputSetting setting, IChangeBufferValue<HelicopterInputSetting> inputSetting, BattleInputModel battleInputModel) { }

	public override void Update() { }

}

