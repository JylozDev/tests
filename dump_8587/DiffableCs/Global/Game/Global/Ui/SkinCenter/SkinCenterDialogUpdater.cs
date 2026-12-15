namespace Game.Global.UI.SkinCenter;

public class SkinCenterDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public SkinCenterDialogUpdater <>4__this; //Field offset: 0x18
		public Scene activeScene; //Field offset: 0x20
		public SkinCenterDialogModel dialogModel; //Field offset: 0x28
		public SkinCenterSceneModel skinCenterSceneModel; //Field offset: 0x30
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x38
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x40

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <LoadSprites>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterSceneModel skinCenterSceneModel; //Field offset: 0x20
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
		public SkinCenterSceneModel skinCenterSceneModel; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IUpdater _modelUpdaters; //Field offset: 0x10
	private readonly IUpdater _viewUpdaters; //Field offset: 0x18
	private readonly IUpdater _sceneUpdater; //Field offset: 0x20

	public SkinCenterDialogUpdater(GlobalModel globalModel, INow now, GameObject objectEventView, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, IComponentInstantiateContent<SkinCenterItemView> skinCenterItemViewTemplate, IComponentInstantiateContent<SkinCenterColorView> colorViewTemplate, ClickableItemsModel<SkinCenterTab> clickableTabsModel, IRegisterDisposable registerDisposable, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, AchievementsModel achievementsModel, DebtPaidByClientModel debtPaidModel, SkinCenterShopPacksModel shopPacksModel, bool isBattlePassAvailable) { }

	[AsyncStateMachine(typeof(<LoadSprites>d__4))]
	private Task LoadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel) { }

	[AsyncStateMachine(typeof(<UnloadSprites>d__5))]
	private Task UnloadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel) { }

	public override void Update() { }

}

