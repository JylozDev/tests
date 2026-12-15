namespace Game.Battle.HideObject;

public class HideObjectUpdater : IUpdater
{
	private readonly IUpdater _playerHideObjectAnimationUpdater; //Field offset: 0x10

	public HideObjectUpdater(ITargetSubsystem targetSubsystem, HideObjectView hideObjectView, PersonalNotificationModel personalNotificationModel, LocationHideObjectDescription hideObjectDescription, IRegisterDisposable registerDisposable, BattleModel battleModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent) { }

	public override void Update() { }

}

