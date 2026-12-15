namespace Game.Battle.Buffs;

public class SurrenderBuffUpdater : BaseBuffUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x50

	public SurrenderBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

