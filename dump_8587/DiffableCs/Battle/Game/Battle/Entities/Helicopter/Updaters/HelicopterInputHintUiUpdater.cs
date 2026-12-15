namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterInputHintUiUpdater : IUpdater
{
	private readonly StateElementBase _hintState; //Field offset: 0x10
	private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting; //Field offset: 0x18

	public HelicopterInputHintUiUpdater(StateElementBase hintState, IChangeBufferValue<HelicopterInputSetting> inputSetting) { }

	public override void Update() { }

}

