namespace Models.Data.Party;

public class PartyData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PartyInviteSlotDescription, PartyInviteData> <>9__0_0; //Field offset: 0x8
		public static Func<PartyMemberSlotDescription, PartyMemberData> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal PartyInviteData <.ctor>b__0_0(PartyInviteSlotDescription _) { }

		internal PartyMemberData <.ctor>b__0_1(PartyMemberSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<PartyInviteSlotDescription, PartyInviteData> <Invites>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> <Members>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsReadyCheck>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<PartyMemberSlotDescription> <ReadyCheckInitiator>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ReadyCheckEndTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReferenceData<BattleModeDescription> <PartyEnterBattleMode>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ReferenceData<LocationDescription> <PartyEnterLocation>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ReferenceData<SectorDescription> <PartyEnterSector>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReferenceData<SettlementDescription> <PartyEnterSettlement>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ChatMessagesData <Chat>k__BackingField; //Field offset: 0x68

	public ChatMessagesData Chat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<PartyInviteSlotDescription, PartyInviteData> Invites
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsReadyCheck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> Members
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceData<BattleModeDescription> PartyEnterBattleMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceData<LocationDescription> PartyEnterLocation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceData<SectorDescription> PartyEnterSector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceData<SettlementDescription> PartyEnterSettlement
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ReadyCheckEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<PartyMemberSlotDescription> ReadyCheckInitiator
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyData() { }

	[CompilerGenerated]
	public ChatMessagesData get_Chat() { }

	[CompilerGenerated]
	public ReferenceMapData<PartyInviteSlotDescription, PartyInviteData> get_Invites() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsReadyCheck() { }

	[CompilerGenerated]
	public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> get_Members() { }

	[CompilerGenerated]
	public ReferenceData<BattleModeDescription> get_PartyEnterBattleMode() { }

	[CompilerGenerated]
	public ReferenceData<LocationDescription> get_PartyEnterLocation() { }

	[CompilerGenerated]
	public ReferenceData<SectorDescription> get_PartyEnterSector() { }

	[CompilerGenerated]
	public ReferenceData<SettlementDescription> get_PartyEnterSettlement() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ReadyCheckEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<PartyMemberSlotDescription> get_ReadyCheckInitiator() { }

}

