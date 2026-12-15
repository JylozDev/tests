namespace Game.Battle.Buffs;

public class RobberBuffUpdater : BaseBuffUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly BuffViewDescriptions _buffViewDescriptions; //Field offset: 0x48
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x50
	private readonly BattleUISoundModel _soundModel; //Field offset: 0x58
	private RobberAuthorityLevelDescription _level; //Field offset: 0x60
	private int _authorityPoints; //Field offset: 0x68
	private bool _isActive; //Field offset: 0x6C

	public RobberBuffUpdater(Transform buffParent, PersonalNotificationModel personalNotificationModel, BattleUISoundModel soundModel, IBattleEntitiesModel battleEntitiesModel, BuffViewDescriptions buffViewDescriptions, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	private void AwardLevelUpBonuses(RobberAuthorityLevelDescription oldLevel, RobberAuthorityLevelDescription newLevel) { }

	private int GetLevelIndex(RobberAuthorityLevelDescription levelDescription) { }

	public virtual void Update() { }

	private void UpdateView(BattleCharacterModel character) { }

}

