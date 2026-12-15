namespace Game.Battle.Tutorial;

public class DebtFinishUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalNotificationModel _notificationModel; //Field offset: 0x20
	private readonly LocalizationKeys _battleLocalizationKeys; //Field offset: 0x28
	private bool _isDebtActive; //Field offset: 0x30

	public DebtFinishUpdater(TutorialModel tutorialModel, BattleModel battleModel, GlobalNotificationModel notificationModel, LocalizationKeys battleLocalizationKeys) { }

	private bool IsDebtActive() { }

	public override void Update() { }

}

