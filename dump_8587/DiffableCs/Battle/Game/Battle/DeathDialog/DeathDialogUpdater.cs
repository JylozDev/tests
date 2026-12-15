namespace Game.Battle.DeathDialog;

public class DeathDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ReviveButtonModel, Boolean> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__1_0(ReviveButtonModel b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public InputHandlersManager inputHandlersManager; //Field offset: 0x10
		public GlobalModel globalModel; //Field offset: 0x18
		public DeathScreenModel model; //Field offset: 0x20
		public IDisposable disposableContent; //Field offset: 0x28
		public DeathScreenInputAction inputUpdater; //Field offset: 0x30

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public BattleCharacterModel player; //Field offset: 0x18
		public List<ReviveButtonModel> buttons; //Field offset: 0x20
		public DeathScreenLocalizations localization; //Field offset: 0x28

		public <>c__DisplayClass4_0() { }

		internal void <GetButtonsModels>b__0() { }

		internal void <GetButtonsModels>g__TryAddOutbuildingButton|1(OutbuildingSlotDescription outbuildingSlotDescription) { }

	}

	private readonly IUpdater _updaters; //Field offset: 0x10

	public DeathDialogUpdater(BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRegisterDisposable registerDisposable, BattleModel battleModel, InputHandlersManager inputHandlersManager, NetworkStatusModel networkStatusModel, GlobalModel globalModel, InputActions inputActions, IRoomConnections roomConnections, UpdaterPool updaterPool) { }

	private static ValueTuple<Int64, Int64, Boolean> GetAutoRespawnTs(DeathType type, long cooldownEndTs, bool canRespawn, BattleCharacterModel player, DeathReasonViewDescriptions deathReasonViewDescriptions) { }

	private static ReviveButtonModel[] GetButtonsModels(BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, DeathScreenLocalizations localization, bool canRespawn) { }

	private static long GetCooldownEndTs(DeathType type, bool canRespawn, BattleCharacterModel player) { }

	private static string GetNicknameWithTag(GlobalNotificationKeys globalNotificationKeys, string clanTag, string name) { }

	private static string GetNicknameWithTagAndId(GlobalNotificationKeys globalNotificationKeys, string clanTag, string name, long publicId) { }

	public override void Update() { }

}

