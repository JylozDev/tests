namespace Game.Battle.EntityModel.Roulette;

public class RouletteViewStateUpdater : IUpdater
{
	private readonly EnumStateElement<Phase> _phaseState; //Field offset: 0x10
	private readonly RouletteEntityModel _entityModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20

	public RouletteViewStateUpdater(EnumStateElement<Phase> phaseState, RouletteEntityModel entityModel, BattleModel battleModel, RegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__3_0() { }

	private Phase GetPhase() { }

	public override void Update() { }

}

