namespace Game.Battle.Inputs.CompositeUpdaters;

public class HelicopterYawThrustCoDInputUpdater : IUpdater
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting; //Field offset: 0x18
	private readonly InputAction _thrust; //Field offset: 0x20
	private readonly InputAction _yaw; //Field offset: 0x28
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x40
	private readonly InputAction _helicopterMouseControl; //Field offset: 0x48
	private readonly TimeModel _battleTimeModel; //Field offset: 0x50

	public HelicopterYawThrustCoDInputUpdater(BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> inputSetting, InputAction thrust, InputAction yaw, PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, HelicopterViewDescriptions helicopterViewDescriptions, TimeModel battleTimeModel) { }

	public override void Update() { }

}

