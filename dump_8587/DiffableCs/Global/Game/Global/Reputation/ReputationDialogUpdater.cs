namespace Game.Global.Reputation;

public class ReputationDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReputationViewModel reputationViewModel; //Field offset: 0x10
		public GlobalScreenContent globalScreenContent; //Field offset: 0x18
		public IImprisonmentYearsReadonlyModel imprisonmentYears; //Field offset: 0x20
		public GlobalModel globalModel; //Field offset: 0x28

		public <>c__DisplayClass3_0() { }

		internal IEnumerable<ILoadedContent> <.ctor>b__3(string id) { }

		internal IEnumerable<ILoadedContent> <.ctor>b__4(string id) { }

		internal IEnumerable<ILoadedContent> <.ctor>b__5(string id) { }

		internal string <.ctor>b__6() { }

		internal IEnumerable<ILoadedContent> <.ctor>b__7(string id) { }

		internal int <.ctor>b__8() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		public ImprisonmentAwardItemDescription lastWeaponAward; //Field offset: 0x10
		public string lastWeaponId; //Field offset: 0x18
		public ReputationSceneModel reputationSceneModel; //Field offset: 0x20
		public Scene previousScene; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x40

		public <>c__DisplayClass3_1() { }

		internal void <.ctor>b__9() { }

		internal string <.ctor>g__GetCarIdAndUpdateVisibility|1() { }

		internal string <.ctor>g__GetHelicopterIdAndUpdateVisibility|2() { }

		internal string <.ctor>g__GetWeaponIdAndUpdateVisibility|0() { }

	}

	[CompilerGenerated]
	private struct <LoadSprites>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ReputationSceneModel skinCenterSceneModel; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnloadSprites>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ReputationSceneModel skinCenterSceneModel; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IUpdater[] _modelUpdaters; //Field offset: 0x10
	private readonly IUpdater[] _viewUpdaters; //Field offset: 0x18
	private readonly IUpdater _sceneUpdater; //Field offset: 0x20

	public ReputationDialogUpdater(ReputationDialogView view, GlobalModel globalModel, ReputationViewModel reputationViewModel, GameObject objectEventView, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, IImprisonmentYearsReadonlyModel imprisonmentYears, IRegisterDisposable registerDisposable) { }

	[AsyncStateMachine(typeof(<LoadSprites>d__4))]
	private static Task LoadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, ReputationSceneModel skinCenterSceneModel) { }

	[AsyncStateMachine(typeof(<UnloadSprites>d__5))]
	private static Task UnloadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, ReputationSceneModel skinCenterSceneModel) { }

	public override void Update() { }

}

