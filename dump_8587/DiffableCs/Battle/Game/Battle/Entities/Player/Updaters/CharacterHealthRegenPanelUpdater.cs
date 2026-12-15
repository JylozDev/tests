namespace Game.Battle.Entities.Player.Updaters;

public class CharacterHealthRegenPanelUpdater : IUpdater
{
	private const float _tolerance = 0,001; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly HealthBarView _healthBarView; //Field offset: 0x20
	private readonly float _initSpeed; //Field offset: 0x28
	private readonly AnimationState _animState; //Field offset: 0x30
	private bool _isKnockout; //Field offset: 0x38
	private TimeEffectModel _healEffectModel; //Field offset: 0x40
	private float _wasRatio; //Field offset: 0x48

	public CharacterHealthRegenPanelUpdater(IBattleEntitiesModel battleEntitiesModel, TimeModel time, HealthBarView healthBarView) { }

	public override void Update() { }

}

