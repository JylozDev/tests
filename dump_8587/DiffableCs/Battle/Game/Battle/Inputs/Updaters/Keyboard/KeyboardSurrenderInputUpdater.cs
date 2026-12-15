namespace Game.Battle.Inputs.Updaters.Keyboard;

public class KeyboardSurrenderInputUpdater : IUpdater
{
	private const float _stopCooldown = 0,65; //Field offset: 0x0
	private readonly KeyboardInputModel _keyboardInput; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x40
	private float _stopCooldownEndTs; //Field offset: 0x48

	public KeyboardSurrenderInputUpdater(KeyboardInputModel keyboardInput, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys, CrouchStandUpModel crouchStandUpModel) { }

	private void SetSurrenderInputToStop() { }

	public override void Update() { }

}

