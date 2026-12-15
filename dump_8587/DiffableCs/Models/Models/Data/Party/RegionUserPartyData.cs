namespace Models.Data.Party;

public class RegionUserPartyData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PartyInviteSlotDescription, UserPartyInviteData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal UserPartyInviteData <.ctor>b__0_0(PartyInviteSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<String> <PartyId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRequesting>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<PartyInviteSlotDescription, UserPartyInviteData> <Invites>k__BackingField; //Field offset: 0x30

	public ReferenceMapData<PartyInviteSlotDescription, UserPartyInviteData> Invites
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> PartyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserPartyData() { }

	[CompilerGenerated]
	public ReferenceMapData<PartyInviteSlotDescription, UserPartyInviteData> get_Invites() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRequesting() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_PartyId() { }

}

