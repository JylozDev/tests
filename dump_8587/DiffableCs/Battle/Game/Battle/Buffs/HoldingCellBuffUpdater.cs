namespace Game.Battle.Buffs;

public class HoldingCellBuffUpdater : BaseBuffUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly ClientCodexModel _codex; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x50

	public HoldingCellBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClientCodexModel codex, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

