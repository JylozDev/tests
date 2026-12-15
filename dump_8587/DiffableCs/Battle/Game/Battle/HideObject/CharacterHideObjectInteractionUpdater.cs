namespace Game.Battle.HideObject;

public class CharacterHideObjectInteractionUpdater : IUpdater
{
	private readonly HideObjectViewsDictionaryModel _hideObjectViewsDictionaryModel; //Field offset: 0x10
	private readonly HideAndSeekNotificationModel _notificationModel; //Field offset: 0x18
	private readonly HideObjectViewDescriptions _viewDescriptions; //Field offset: 0x20

	public CharacterHideObjectInteractionUpdater(BattleModel battleModel, HideObjectViewsDictionaryModel hideObjectViewsDictionaryModel, HideObjectViewDescriptions hideObjectViewDescriptions) { }

	private void PlaySound(LocationHideObjectDescription locationHideObjectDescription, HideObjectView view) { }

	public override void Update() { }

}

