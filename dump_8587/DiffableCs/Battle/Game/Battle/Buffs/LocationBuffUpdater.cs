namespace Game.Battle.Buffs;

public class LocationBuffUpdater : BaseBuffUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly CodexBuffsViewDescriptions _buffsViewDescriptions; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x50
	private CodexBuffsDescription _registeredCodexBuffDescription; //Field offset: 0x58

	public LocationBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

