namespace Game.Global;

public class CommunitySelectionDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public RealmTypeDescription realmType; //Field offset: 0x10
		public CommunitySelectionDialogInputHandler <>4__this; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public string helpUrl; //Field offset: 0x10
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass4_1() { }

		internal void <.ctor>b__1() { }

	}

	private readonly CommunitySelectionDialogModel _dialogModel; //Field offset: 0x10
	private readonly SwitchRealmDialogModel _switchRealmDialogModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly SwitchRealmLocalization _switchRealmLocalization; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x30

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public CommunitySelectionDialogInputHandler(CommunitySelectionDialogModel dialogModel, SwitchRealmDialogModel switchRealmDialogModel, GlobalModel globalModel, IReadOnlyList<CommunityCard> cards, SwitchRealmLocalization switchRealmLocalization, CommunitySelectionDialogView view, InputActions inputActions) { }

	private void Close() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OpenSystemRequirementHelp(string helpUrl) { }

	private void Select(RealmTypeDescription realmType) { }

	private void ShowRequirementsNotMet() { }

}

