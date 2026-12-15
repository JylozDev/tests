namespace Game.Global.ModalDialog.InputHandlers;

public class ModalDialogKeyboardInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ModalDialogKeyboardInputHandler <>4__this; //Field offset: 0x10
		public bool isPlayCloseSound; //Field offset: 0x18
		public Action onButtonClick; //Field offset: 0x20
		public CompositeButtonView button; //Field offset: 0x28

		public <>c__DisplayClass11_0() { }

		internal void <InitButton>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		public Action action; //Field offset: 0x10
		public <>c__DisplayClass11_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass11_1() { }

		internal void <InitButton>b__1() { }

		internal void <InitButton>b__2() { }

	}

	private readonly ModalDialogData _modalDialogModel; //Field offset: 0x10
	private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler; //Field offset: 0x18
	private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler; //Field offset: 0x20
	private readonly InputAction _primaryHintInputAction; //Field offset: 0x28
	private readonly InputAction _secondaryHintInputAction; //Field offset: 0x30
	private readonly bool _wasPrimaryHintEnable; //Field offset: 0x38
	private readonly bool _wasSecondaryHintEnable; //Field offset: 0x39
	private bool _needRestore; //Field offset: 0x3A

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 40
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ModalDialogKeyboardInputHandler(ModalDialogData modalDialogModel, ModalDialogView view, InputActions inputActions, List<IUpdater> inputUpdatersFromComponents, IRegisterDisposable registerDisposable) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void InitButton(bool isModelActive, CompositeButtonView button, HoldPointerButtonView holdButton, Action onButtonClick, InputAction hintInputAction, ConfirmationMode confirmationMode, List<IUpdater> inputUpdatersFromComponents, bool isPlayCloseSound) { }

	private bool IsInputFieldFocused() { }

	private void RestoreStateInputAction() { }

	private static void SetStateInputAction(InputAction inputAction, bool isEnable) { }

}

