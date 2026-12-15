namespace Game.Battle.Inputs;

public class InputsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__2_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__2_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public IBattleEntitiesModel battleEntitiesModel; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal SkinCenterModel <.ctor>b__0() { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IUpdater _updater; //Field offset: 0x18

	public InputsUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, DeviceModel deviceModel, TimeModel time, KeyboardMouseControlsSettingsModel controlsSettingsModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, IRoomConnection roomConnection, InputActions inputActions, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, IBattleUiView battleUiView, NetworkStatusModel networkStatusModel, InputHandlersManager inputHandlersManager, HitBoxesModel hitBoxesModel, SphereCastModel sphereCastModel) { }

	public override void Update() { }

}

