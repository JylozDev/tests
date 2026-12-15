namespace Game.Battle.Buffs;

public class TrafficViolationsBuffUpdater : BaseBuffUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private int _lastStack; //Field offset: 0x50
	private long _durationTs; //Field offset: 0x58
	private bool _isActive; //Field offset: 0x60

	public TrafficViolationsBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

