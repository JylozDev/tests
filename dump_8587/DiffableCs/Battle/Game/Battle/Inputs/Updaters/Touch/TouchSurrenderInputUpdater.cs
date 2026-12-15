namespace Game.Battle.Inputs.Updaters.Touch;

public class TouchSurrenderInputUpdater : IUpdater
{
	private readonly TouchInputModel _touchInput; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x40

	public TouchSurrenderInputUpdater(TouchInputModel touchInput, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys, CrouchStandUpModel crouchStandUpModel) { }

	public override void Update() { }

}

