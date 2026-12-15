namespace Game.Battle.EntityModel.Player;

public class PlayerHealthPanelUpdater : IUpdater
{
	private readonly HealthBarView _healthBarView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private int _oldHp; //Field offset: 0x28
	private readonly float _initSpeed; //Field offset: 0x2C
	private readonly AnimationState _animState; //Field offset: 0x30
	private bool _isCriticalHealth; //Field offset: 0x38
	private bool _isKnockout; //Field offset: 0x39
	private HealthState _healthState; //Field offset: 0x3C
	private bool _isInited; //Field offset: 0x40

	public PlayerHealthPanelUpdater(HealthBarView healthBarView, IBattleEntitiesModel battleEntitiesModel, INow now) { }

	public override void Update() { }

}

