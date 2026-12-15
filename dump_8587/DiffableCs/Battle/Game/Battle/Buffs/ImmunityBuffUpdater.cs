namespace Game.Battle.Buffs;

public class ImmunityBuffUpdater : BaseBuffUpdater
{
	private readonly INow _now; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x50
	private bool _inForceReset; //Field offset: 0x51
	private long _endTs; //Field offset: 0x58

	public ImmunityBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

