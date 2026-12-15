namespace Game.Battle.Emotion;

public class EmotionButtonActions
{
	private readonly EmotionDialogModel _emotionDialogModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly EmotionDialogView _view; //Field offset: 0x40

	public EmotionButtonActions(EmotionDialogModel emotionDialogModel, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, PersonalNotificationModel notificationModel, LocalizationKeys localizationKeys, EmotionDialogView view) { }

	public void CloseDialog() { }

	public void PlayEmotion(EmotionSlotDescription emotionSlotDescription) { }

	public void PlayEmotionOrClose(int sectorIndex) { }

}

