namespace Game.MainMenu;

public class MainMenuInputActionUpdater : IInputHandler
{
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly PlayerInput _playerInput; //Field offset: 0x20
	private readonly Event _mainClick; //Field offset: 0x28
	private readonly GameObject _objectEventView; //Field offset: 0x30
	private readonly DropdownView _dropdown; //Field offset: 0x38
	private readonly CompositeButtonView _findCityButtonView; //Field offset: 0x40
	private readonly InputFieldWithErrorView _textFieldCoinsViewWithError; //Field offset: 0x48
	private readonly EndGameModel _endGameModel; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x58

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public MainMenuInputActionUpdater(GlobalModel globalModel, MainMenuModalDialogFactory mainMenuModalDialogFactory, InputActions inputActions, GameObject objectEventView, MainMenuScreenContent mainMenuContent, GlobalScreenContent globalScreenContent) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

