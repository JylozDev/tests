namespace Game.Global.Clan.RankDialog;

public class ClanRankDialogModel : ScreenModel
{
	[CompilerGenerated]
	private readonly TabData<IdentifiedProperty`1<ClanRankDescription>> <Selection>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ClanMemberSlotDescription <Slot>k__BackingField; //Field offset: 0x20

	public TabData<IdentifiedProperty`1<ClanRankDescription>> Selection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private ClanMemberSlotDescription Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanRankDialogModel() { }

	[CompilerGenerated]
	public TabData<IdentifiedProperty`1<ClanRankDescription>> get_Selection() { }

	[CompilerGenerated]
	public ClanMemberSlotDescription get_Slot() { }

	public void Open(ClanMemberSlotDescription slot) { }

	[CompilerGenerated]
	private void set_Slot(ClanMemberSlotDescription value) { }

}

