namespace Game.Battle.EntityModel.Player;

public class PlayerEntityViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public BattleCharacterEntityView view; //Field offset: 0x10
		public BattleScreenContent battleScreenContent; //Field offset: 0x18
		public GameObject mainEventObject; //Field offset: 0x20
		public BlendArgs args; //Field offset: 0x28

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly CommonBattleCharacterEntityViewUpdater _characterUpdater; //Field offset: 0x18
	private readonly HealthModel _healthModel; //Field offset: 0x20
	private readonly CompositeUpdater _idleUpdater; //Field offset: 0x28
	private readonly CompositeUpdater _deathUpdater; //Field offset: 0x30
	private readonly IUpdater _updater; //Field offset: 0x38

	public PlayerEntityViewUpdater(IBattleUiView battleUiView, ITopBattleUIView topBattleUIView, AimPointerView aimPointerView, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, GameObject mainEventObject, DepthOfField depthOfField, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BattleScreenView battleScreenView, UpdaterPool updaterPool, TimeModel time, PlayerEntityModel playerEntityModel, BattleCharacterEntityView view, IRegisterDisposable registerDisposable, ParticleCollection particleCollection, LocationScreenViewModel locationScreenViewModel, CharacterSexViewDescription sexViewDescription, Dictionary<Int32, CarEntityView> carEntityViews, Dictionary<Int32, VehicleEntityView> vehicleCollidersViews, Dictionary<Int32, HelicopterEntityView> helicopterEntityViews, AimSightsUiView aimSightsUiView, Vignette vignette, UiContainersView uiContainersView, IDataTickModel dataTickModel, AnimatorControllersPool animatorControllersPool) { }

	private void PreloadPlayerEmotions(BattleModel battleModel, BattleScreenContent battleScreenContent, BattleCharacterModel playerServerModel) { }

	private void PreloadPlayerWeapons(BattleModel battleModel, BattleScreenContent battleScreenContent, PlayerClientModel clientModel) { }

	public override void Update() { }

}

