namespace Game.Battle.LocationEffects;

public class BattleLocationAnimationsSyncUpdater : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly List<TweenAnimation> _tweenAnimationsWithServerTime; //Field offset: 0x18
	private readonly List<SplineAnimate> _splineAnimationsWithServerTime; //Field offset: 0x20
	private bool _isInited; //Field offset: 0x28

	public BattleLocationAnimationsSyncUpdater(LocationScreenViewModel locationScreenViewModel, INow now) { }

	public override void Update() { }

}

