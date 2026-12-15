namespace Game.Battle.Inputs.Updaters.Keyboard;

public class KeyboardHelicopterMouseTiltGTAInputUpdater : IUpdater
{
	private readonly CharacterControlActions _actions; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting; //Field offset: 0x20
	private Vector2 _offset; //Field offset: 0x28

	public KeyboardHelicopterMouseTiltGTAInputUpdater(CharacterControlActions actions, BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> inputSetting) { }

	private Vector2 ResolveMouseDrag() { }

	public override void Update() { }

}

