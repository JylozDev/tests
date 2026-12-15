namespace Game.Battle.Entities.Player.Talks.Updaters;

public class TalkDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public InputHandlersManager inputHandlersManager; //Field offset: 0x10
		public GlobalModel globalModel; //Field offset: 0x18
		public TalkDialogUpdater <>4__this; //Field offset: 0x20
		public TalkDialogModel talkDialogModel; //Field offset: 0x28
		public IInputHandler inputHandler; //Field offset: 0x30
		public IDisposable content; //Field offset: 0x38

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly Markers3DModel _markers3DModel; //Field offset: 0x10
	private readonly TalkDialogView _view; //Field offset: 0x18
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public TalkDialogUpdater(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, Transform dialogContainer, InputHandlersManager inputHandlersManager, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private void PrepareTalkVisual() { }

	private void RevertTalkVisual() { }

	public override void Update() { }

}

