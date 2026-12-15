namespace Game.Global.Mail.Updaters;

public class MailDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public MailInputHandler inputHandler; //Field offset: 0x20
		public MailDialogModel model; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <LoadSprites>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public MailDialogModel dialogModel; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnloadSprites>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public MailDialogModel dialogModel; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public MailDialogUpdater(GlobalModel globalModel, MailboxModel mailboxModel, SkinCenterModel skinCenterModel, CoinsAccessModel coinsAccessModel, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, INow now, Transform parent, IRoomConnection roomConnection, IMailClaimAttachmentsStrategy claimAttachmentsStrategy, TooltipModel tooltipModel, IUpdater tooltipRenderUpdater, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private static int FindNewestMailId(MailboxModel mailboxModel) { }

	[AsyncStateMachine(typeof(<LoadSprites>d__3))]
	private static Task LoadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, MailDialogModel dialogModel) { }

	[AsyncStateMachine(typeof(<UnloadSprites>d__4))]
	private static Task UnloadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, MailDialogModel dialogModel) { }

	public override void Update() { }

}

