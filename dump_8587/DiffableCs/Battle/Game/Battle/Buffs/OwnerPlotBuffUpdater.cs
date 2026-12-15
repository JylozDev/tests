namespace Game.Battle.Buffs;

public class OwnerPlotBuffUpdater : BaseBuffUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private bool _isFriendActive; //Field offset: 0x48

	public OwnerPlotBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

