namespace Game.Battle.Buffs;

public class CopReinforcementBuffUpdater : BaseBuffUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly ClientCodexModel _codex; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private bool _isActive; //Field offset: 0x58

	public CopReinforcementBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClientCodexModel codex, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

