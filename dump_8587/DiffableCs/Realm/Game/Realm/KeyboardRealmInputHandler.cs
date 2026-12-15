namespace Game.Realm;

public class KeyboardRealmInputHandler : IInputHandler
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly ConquestSectorDialogModel _conquestSectorDialogModel; //Field offset: 0x18
	private readonly ClanModel _clanModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x40

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public KeyboardRealmInputHandler(GlobalModel globalModel, InputActions inputActions, RealmModel realmModel, KeyboardRealmUiView uiView, ClickableItemsModel<LocationDescription> markerItems, RealmScreenView realmScreenView, RealmGridView realmGridView, RealmScreenContent realmScreenContent, MapCameraSettingsViewDescription cameraSettings) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnSelect(LocationDescription description) { }

}

