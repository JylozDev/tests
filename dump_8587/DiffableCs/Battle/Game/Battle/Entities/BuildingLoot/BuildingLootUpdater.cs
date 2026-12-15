namespace Game.Battle.Entities.BuildingLoot;

public class BuildingLootUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly BuildingLootModel _buildingLootModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x30
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x38
	private IUpdater _updater; //Field offset: 0x40
	private IRegisterDisposable _registerDisposable; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x50

	public BuildingLootUpdater(GlobalModel globalModel, BattleModel battleModel, BuildingLootModel buildingLootModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <Create>b__11_0() { }

	private void Create() { }

	private void Dispose() { }

	public override void Update() { }

}

