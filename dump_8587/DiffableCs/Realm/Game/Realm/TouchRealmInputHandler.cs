namespace Game.Realm;

public class TouchRealmInputHandler : IInputHandler
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x18

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public TouchRealmInputHandler(GlobalModel globalModel, RealmModel realmModel, TouchRealmUiView uiView, ClickableItemsModel<LocationDescription> markerItems, BattleActions actions, RealmScreenView realmScreenView, RealmGridView realmGridView, RealmScreenContent realmScreenContent, MapCameraSettingsViewDescription cameraSettings) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnSelect(LocationDescription description) { }

}

