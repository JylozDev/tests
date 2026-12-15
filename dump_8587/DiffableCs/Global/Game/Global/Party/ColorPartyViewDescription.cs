namespace Game.Global.Party;

public class ColorPartyViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<PartyMemberSlotColorDescription> _partyMemberSlotColorDescriptions; //Field offset: 0x18
	[CompilerGenerated]
	private IReadOnlyDictionary<Int32, PaletteColor> <PartyMemberSlotColors>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <SinglePlayerColor>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <InactiveMemberSlotColor>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <YourNicknameColor>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <PartyNicknameColor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <InvitedNicknameColor>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <EmptyNicknameColor>k__BackingField; //Field offset: 0x50

	public private PaletteColor EmptyNicknameColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor InactiveMemberSlotColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor InvitedNicknameColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IReadOnlyDictionary<Int32, PaletteColor> PartyMemberSlotColors
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor PartyNicknameColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor SinglePlayerColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor YourNicknameColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ColorPartyViewDescription() { }

	[CompilerGenerated]
	public PaletteColor get_EmptyNicknameColor() { }

	[CompilerGenerated]
	public PaletteColor get_InactiveMemberSlotColor() { }

	[CompilerGenerated]
	public PaletteColor get_InvitedNicknameColor() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Int32, PaletteColor> get_PartyMemberSlotColors() { }

	[CompilerGenerated]
	public PaletteColor get_PartyNicknameColor() { }

	[CompilerGenerated]
	public PaletteColor get_SinglePlayerColor() { }

	[CompilerGenerated]
	public PaletteColor get_YourNicknameColor() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_EmptyNicknameColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_InactiveMemberSlotColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_InvitedNicknameColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_PartyMemberSlotColors(IReadOnlyDictionary<Int32, PaletteColor> value) { }

	[CompilerGenerated]
	private void set_PartyNicknameColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_SinglePlayerColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_YourNicknameColor(PaletteColor value) { }

}

