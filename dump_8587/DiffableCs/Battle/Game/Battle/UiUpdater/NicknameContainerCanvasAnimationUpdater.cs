namespace Game.Battle.UiUpdater;

public class NicknameContainerCanvasAnimationUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TweenAnimation _animation; //Field offset: 0x18
	private bool _wasBlinded; //Field offset: 0x20

	public NicknameContainerCanvasAnimationUpdater(IBattleEntitiesModel battleEntitiesModel, TweenAnimation animation) { }

	private bool IsBlinded() { }

	public override void Update() { }

}

