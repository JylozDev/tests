namespace Game.Battle.PopUpPresentationDialog;

public class PopUpPresentationDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public InputHandlersManager inputHandlersManager; //Field offset: 0x10
		public BattleScreenContent battleScreenContent; //Field offset: 0x18
		public IDisposableContent<PopUpPresentationDialogView> content; //Field offset: 0x20
		public IInputHandler handler; //Field offset: 0x28

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10

	public PopUpPresentationDialogUpdater(GlobalModel globalModel, BattleModel battleModel, RectTransform dialogContainer, BattleScreenContent battleScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable) { }

	private static Sprite GetIcon(PresentedObject presentedObject, BattleScreenContent battleScreenContent) { }

	private static LocalizedString GetTitle(PresentedObject presentedObject, BattleScreenContent battleScreenContent) { }

	public override void Update() { }

}

