namespace Game.Global.CharacterCustomization;

public class CharacterCustomizationDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public CharacterCustomizationDialogUpdater <>4__this; //Field offset: 0x10
		public IDisposable disposableContent; //Field offset: 0x18
		public SkinCenterDialogModel dialogModel; //Field offset: 0x20
		public SkinCenterSceneModel skinCenterSceneModel; //Field offset: 0x28
		public SkinCenterSpriteContent spriteContent; //Field offset: 0x30
		public SkinCenterSpriteAtlasContent spriteAtlasContent; //Field offset: 0x38

		public <>c__DisplayClass10_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <LoadSprites>d__11 : IAsyncStateMachine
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
	private struct <UnloadSprites>d__12 : IAsyncStateMachine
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

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly IUpdater _modelUpdaters; //Field offset: 0x20
	private readonly IUpdater _viewUpdaters; //Field offset: 0x28
	private readonly IUpdater _sceneUpdater; //Field offset: 0x30
	private readonly CharacterCustomizationDialogActivityModel _activityModel; //Field offset: 0x38
	private readonly GameObject _root; //Field offset: 0x40
	private readonly IInputHandler _handler; //Field offset: 0x48
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x50
	private bool _isActive; //Field offset: 0x58

	public CharacterCustomizationDialogUpdater(GlobalModel globalModel, SkinCenterSceneView mainMenuSceneView, IInitedModel regionUserInitedModel, CachedLoadedComponentContent<KeyboardCharacterCustomizationDialogView> keyboardCharacterCustomizationDialogView, CachedLoadedComponentContent<TouchCharacterCustomizationDialogView> touchCharacterCustomizationDialogView, GameObject objectEventView, SkinCenterModel userSkinCenterModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, ConnectionState connectionState, IRoomConnections roomConnections, CharacterCustomizationDialogActivityModel activityModel, IRegisterDisposable registerDisposable) { }

	[AsyncStateMachine(typeof(<LoadSprites>d__11))]
	private Task LoadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel) { }

	private void Quit() { }

	private void SetActive(bool isActive) { }

	public void ShowQuitDialog() { }

	[AsyncStateMachine(typeof(<UnloadSprites>d__12))]
	private Task UnloadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel) { }

	public override void Update() { }

}

