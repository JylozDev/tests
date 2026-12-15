namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CommonBattleCharacterEntityViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public BattleCharacterModel serverModel; //Field offset: 0x10
		public CharacterClientModel clientModel; //Field offset: 0x18
		public BattleCharacterModel characterModel; //Field offset: 0x20
		public BattleCharacterEntityView view; //Field offset: 0x28
		public AnimatorControllersPool animatorControllersPool; //Field offset: 0x30
		public LightProbesManager lightProbesManager; //Field offset: 0x38
		public BattleModel battleModel; //Field offset: 0x40

		public <>c__DisplayClass1_0() { }

		internal float <.ctor>b__0() { }

		internal float <.ctor>b__1() { }

		internal float <.ctor>b__2() { }

		internal string <.ctor>g__GetSkinName|4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public AnimatorOverrideController animatorOverrideController; //Field offset: 0x10
		public bool shouldReceiveLightProbes; //Field offset: 0x18
		public List<ValueTuple`2<LODRule, LODUpdater>> lodUpdaters; //Field offset: 0x20
		public List<IUpdater> updaters; //Field offset: 0x28
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x30

		public <>c__DisplayClass1_1() { }

		internal void <.ctor>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_2
	{
		public string originalName; //Field offset: 0x10
		public <>c__DisplayClass1_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass1_2() { }

		internal void <.ctor>b__6() { }

		internal void <.ctor>g__OnCustomize|5() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10

	public CommonBattleCharacterEntityViewUpdater(GlobalModel globalModel, BattleModel battleModel, long publicId, IBattleEntitiesModel battleEntitiesModel, BattleCharacterEntityView view, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, CharacterClientModel clientModel, BattleCharacterModel characterModel, BattleCharacterModel serverModel, bool isInstantDead, SelectedWeaponModel selectedWeaponModel, ParticleCollection particleCollection, IReadOnlyDictionary<Int32, CarEntityView> carEntityViews, IReadOnlyDictionary<Int32, HelicopterEntityView> helicopterEntityViews, LightProbesManager lightProbesManager, AimSightsUiView aimSightsUiView, CinemachineAimingCameraFollow armedAimingCameraFollow, LocationScreenViewModel locationScreenViewModel, AnimatorControllersPool animatorControllersPool, UpdaterPool updaterPool, INow now, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

