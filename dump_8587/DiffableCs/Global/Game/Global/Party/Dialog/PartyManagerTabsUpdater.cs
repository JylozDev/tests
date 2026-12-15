namespace Game.Global.Party.Dialog;

public class PartyManagerTabsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public GlobalUISoundModel uiSoundModel; //Field offset: 0x10
		public PartyManagerTabsUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public PartyManagerTab tab; //Field offset: 0x10
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass4_1() { }

		internal void <.ctor>b__0() { }

	}

	private readonly KeyboardMousePartyManagerDialogView _dialogView; //Field offset: 0x10
	private readonly PartyManagerDialogModel _dialogModel; //Field offset: 0x18
	private readonly List<IUpdater> _clickUpdaters; //Field offset: 0x20
	private Nullable<PartyManagerTab> _partyManagerTab; //Field offset: 0x28

	public PartyManagerTabsUpdater(ISteamAdapter steamAdapter, GlobalUISoundModel uiSoundModel, PartyManagerDialogModel dialogModel, KeyboardMousePartyManagerDialogView dialogView) { }

	public override void Update() { }

}

