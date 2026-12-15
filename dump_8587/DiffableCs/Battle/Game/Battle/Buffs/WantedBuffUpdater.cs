namespace Game.Battle.Buffs;

public class WantedBuffUpdater : BaseBuffUpdater
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	private int _wantedPoints; //Field offset: 0x58
	private bool _isActive; //Field offset: 0x5C

	public WantedBuffUpdater(Transform buffParent, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

