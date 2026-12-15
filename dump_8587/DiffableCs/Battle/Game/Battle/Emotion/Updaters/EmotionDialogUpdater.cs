namespace Game.Battle.Emotion.Updaters;

public class EmotionDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public BattleModel battleModel; //Field offset: 0x18
		public InputHandlersManager inputHandlersManager; //Field offset: 0x20
		public IDisposable disposableContent; //Field offset: 0x28
		public IInputHandler handler; //Field offset: 0x30

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly EmotionDialogModel _model; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20

	public EmotionDialogUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, BattleActions inputActionsBattle, InputHandlersManager inputHandlersManager, Transform canvasParent, IRegisterDisposable disposable, CrouchStandUpModel crouchStandUpModel, IBattleEntitiesModel battleEntitiesModel) { }

	private static void Initialize(EmotionDialogView emotionDialogView, EmotionViewDescriptions emotionViewDescriptions, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

