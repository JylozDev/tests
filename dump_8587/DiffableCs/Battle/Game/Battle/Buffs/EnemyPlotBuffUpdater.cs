namespace Game.Battle.Buffs;

public class EnemyPlotBuffUpdater : BaseBuffUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private bool _isEnemyActive; //Field offset: 0x50

	public EnemyPlotBuffUpdater(Transform buffParent, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

