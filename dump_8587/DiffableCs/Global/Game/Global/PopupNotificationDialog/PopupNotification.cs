namespace Game.Global.PopupNotificationDialog;

public abstract class PopupNotification : IEquatable<PopupNotification>
{
	internal class Clan : PopupNotification, IEquatable<Clan>
	{
		[CompilerGenerated]
		private readonly string <Tag>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly string <ClanId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly string <ClanName>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly string <InvitingNickname>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly ClanEmblemDescription <Emblem>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private readonly int <ReputationPoints>k__BackingField; //Field offset: 0x48

		public string ClanId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string ClanName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanEmblemDescription Emblem
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string InvitingNickname
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int ReputationPoints
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string Tag
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Clan(string Tag, string ClanId, string ClanName, string InvitingNickname, ClanEmblemDescription Emblem, int ReputationPoints, long EndTs, long Duration) { }

		[CompilerGenerated]
		protected Clan(Clan original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual PopupNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Tag, out string ClanId, out string ClanName, out string InvitingNickname, out ClanEmblemDescription Emblem, out int ReputationPoints, out long EndTs, out long Duration) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Clan other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PopupNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public string get_ClanId() { }

		[CompilerGenerated]
		public string get_ClanName() { }

		[CompilerGenerated]
		public ClanEmblemDescription get_Emblem() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_InvitingNickname() { }

		[CompilerGenerated]
		public int get_ReputationPoints() { }

		[CompilerGenerated]
		public string get_Tag() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Clan left, Clan right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Clan left, Clan right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanId(string value) { }

		[CompilerGenerated]
		public void set_ClanName(string value) { }

		[CompilerGenerated]
		public void set_Emblem(ClanEmblemDescription value) { }

		[CompilerGenerated]
		public void set_InvitingNickname(string value) { }

		[CompilerGenerated]
		public void set_ReputationPoints(int value) { }

		[CompilerGenerated]
		public void set_Tag(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Default : PopupNotification, IEquatable<Default>
	{
		[CompilerGenerated]
		private readonly TextModel <Text>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly Action <Accept>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly Action <Decline>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly SoundType <SoundOnShow>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly PartyAccessTipState <PartyAccessTip>k__BackingField; //Field offset: 0x3C

		public Action Accept
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Action Decline
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public PartyAccessTipState PartyAccessTip
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public SoundType SoundOnShow
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public TextModel Text
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Default(long EndTs, long Duration, TextModel Text, Action Accept, Action Decline, SoundType SoundOnShow, PartyAccessTipState PartyAccessTip) { }

		[CompilerGenerated]
		protected Default(Default original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual PopupNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long EndTs, out long Duration, out TextModel Text, out Action Accept, out Action Decline, out SoundType SoundOnShow, out PartyAccessTipState PartyAccessTip) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Default other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PopupNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public Action get_Accept() { }

		[CompilerGenerated]
		public Action get_Decline() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public PartyAccessTipState get_PartyAccessTip() { }

		[CompilerGenerated]
		public SoundType get_SoundOnShow() { }

		[CompilerGenerated]
		public TextModel get_Text() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Default left, Default right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Default left, Default right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Accept(Action value) { }

		[CompilerGenerated]
		public void set_Decline(Action value) { }

		[CompilerGenerated]
		public void set_PartyAccessTip(PartyAccessTipState value) { }

		[CompilerGenerated]
		public void set_SoundOnShow(SoundType value) { }

		[CompilerGenerated]
		public void set_Text(TextModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class PoliceReinforcement : PopupNotification, IEquatable<PoliceReinforcement>
	{
		[CompilerGenerated]
		private readonly TextModel <Text>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly Action <Accept>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly Action <Decline>k__BackingField; //Field offset: 0x30

		public Action Accept
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Action Decline
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public TextModel Text
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PoliceReinforcement(long EndTs, long Duration, TextModel Text, Action Accept, Action Decline) { }

		[CompilerGenerated]
		protected PoliceReinforcement(PoliceReinforcement original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual PopupNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long EndTs, out long Duration, out TextModel Text, out Action Accept, out Action Decline) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PopupNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PoliceReinforcement other) { }

		[CompilerGenerated]
		public Action get_Accept() { }

		[CompilerGenerated]
		public Action get_Decline() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public TextModel get_Text() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PoliceReinforcement left, PoliceReinforcement right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PoliceReinforcement left, PoliceReinforcement right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Accept(Action value) { }

		[CompilerGenerated]
		public void set_Decline(Action value) { }

		[CompilerGenerated]
		public void set_Text(TextModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal enum SoundType : int
	{
		Default = 0,
		Invite = 1,
	}

	[CompilerGenerated]
	private readonly long <EndTs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <Duration>k__BackingField; //Field offset: 0x18

	public long Duration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	protected PopupNotification(long EndTs, long Duration) { }

	[CompilerGenerated]
	protected PopupNotification(PopupNotification original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract PopupNotification <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out long EndTs, out long Duration) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PopupNotification other) { }

	[CompilerGenerated]
	public long get_Duration() { }

	[CompilerGenerated]
	public long get_EndTs() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PopupNotification left, PopupNotification right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PopupNotification left, PopupNotification right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Duration(long value) { }

	[CompilerGenerated]
	public void set_EndTs(long value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

