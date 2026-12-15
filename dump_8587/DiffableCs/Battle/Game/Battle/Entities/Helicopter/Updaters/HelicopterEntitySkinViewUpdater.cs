namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterEntitySkinViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public HelicopterEntityView helicopterView; //Field offset: 0x10
		public HelicopterEntitySkinViewUpdater <>4__this; //Field offset: 0x18
		public IDisposableContent<HelicopterEntityView> helicopterViewContent; //Field offset: 0x20

		public <>c__DisplayClass17_0() { }

		internal void <CreateHelicopter>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_1
	{
		public string originalName; //Field offset: 0x10
		public <>c__DisplayClass17_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass17_1() { }

		internal void <CreateHelicopter>b__1() { }

	}

	private readonly HelicopterEntityModel _entityModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleScreenContent _screenContent; //Field offset: 0x30
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x38
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x40
	private readonly RaycastModel _raycastModel; //Field offset: 0x48
	private readonly Dictionary<Int32, HelicopterEntityView> _helicopterEntityViews; //Field offset: 0x50
	private readonly Dictionary<Int32, VehicleEntityView> _vehicleCollidersViews; //Field offset: 0x58
	private readonly HelicopterViewDescription _helicopterViewDescription; //Field offset: 0x60
	private readonly HelicopterSkinViewDescription _helicopterSkinViewDescription; //Field offset: 0x68
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x70
	private readonly ScopesLoadingModel _vehiclesLoadingModel; //Field offset: 0x78
	private IUpdater _viewUpdater; //Field offset: 0x80

	public HelicopterEntitySkinViewUpdater(HelicopterEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, RaycastModel raycastModel, BattleScreenContent screenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, Dictionary<Int32, HelicopterEntityView> helicopterEntityViews, Dictionary<Int32, VehicleEntityView> vehicleCollidersViews, IRegisterDisposable registerDisposable) { }

	private void CreateHelicopter() { }

	public override void Update() { }

}

