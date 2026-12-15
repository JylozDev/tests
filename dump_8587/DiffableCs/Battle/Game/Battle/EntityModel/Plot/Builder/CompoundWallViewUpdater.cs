namespace Game.Battle.EntityModel.Plot.Builder;

public class CompoundWallViewUpdater : IUpdater
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x48
	private CompoundWallDescription _description; //Field offset: 0x50
	private IUpdater _updater; //Field offset: 0x58
	private IRegisterDisposable _registerDisposable; //Field offset: 0x60

	public CompoundWallViewUpdater(PlotEntityModel plotEntityModel, IRegisterDisposable plotRegisterDisposable, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, PhysicsSceneModel physicsSceneModel, GlobalScreenContent globalScreenContent, PlotSlotModel plotSlotModel) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	[CompilerGenerated]
	private void <TryCreate>b__13_0() { }

	private void Dispose() { }

	private bool TryCreate() { }

	public override void Update() { }

}

