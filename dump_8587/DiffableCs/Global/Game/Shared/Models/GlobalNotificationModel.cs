namespace Game.Shared.Models;

public class GlobalNotificationModel
{
	internal abstract class GlobalNotification : IEquatable<GlobalNotification>
	{
		internal class AchievementUnlocked : GlobalNotification, IEquatable<AchievementUnlocked>
		{
			[CompilerGenerated]
			private readonly string <Text>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly string <ColorText>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly bool <ShouldPlaySound>k__BackingField; //Field offset: 0x28

			public string ColorText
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

			public bool ShouldPlaySound
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public string Text
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public AchievementUnlocked(string Text, string ColorText, bool ShouldPlaySound) { }

			[CompilerGenerated]
			protected AchievementUnlocked(AchievementUnlocked original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Text, out string ColorText, out bool ShouldPlaySound) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(AchievementUnlocked other) { }

			[CompilerGenerated]
			public string get_ColorText() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public bool get_ShouldPlaySound() { }

			[CompilerGenerated]
			public string get_Text() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(AchievementUnlocked left, AchievementUnlocked right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(AchievementUnlocked left, AchievementUnlocked right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ColorText(string value) { }

			[CompilerGenerated]
			public void set_ShouldPlaySound(bool value) { }

			[CompilerGenerated]
			public void set_Text(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class AddObjectByAppointmentWin : GlobalNotification, IEquatable<AddObjectByAppointmentWin>
		{
			[CompilerGenerated]
			private readonly ClanConquestObjectTypeDescription <ConquestObject>k__BackingField; //Field offset: 0x18

			public ClanConquestObjectTypeDescription ConquestObject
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

			public AddObjectByAppointmentWin(ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			protected AddObjectByAppointmentWin(AddObjectByAppointmentWin original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(AddObjectByAppointmentWin other) { }

			[CompilerGenerated]
			public ClanConquestObjectTypeDescription get_ConquestObject() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(AddObjectByAppointmentWin left, AddObjectByAppointmentWin right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(AddObjectByAppointmentWin left, AddObjectByAppointmentWin right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestObject(ClanConquestObjectTypeDescription value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class AddObjectByBetWin : GlobalNotification, IEquatable<AddObjectByBetWin>
		{
			[CompilerGenerated]
			private readonly ClanConquestObjectTypeDescription <ConquestObject>k__BackingField; //Field offset: 0x18

			public ClanConquestObjectTypeDescription ConquestObject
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

			public AddObjectByBetWin(ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			protected AddObjectByBetWin(AddObjectByBetWin original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(AddObjectByBetWin other) { }

			[CompilerGenerated]
			public ClanConquestObjectTypeDescription get_ConquestObject() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(AddObjectByBetWin left, AddObjectByBetWin right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(AddObjectByBetWin left, AddObjectByBetWin right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestObject(ClanConquestObjectTypeDescription value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class AddSectorByAppointmentWin : GlobalNotification, IEquatable<AddSectorByAppointmentWin>
		{
			[CompilerGenerated]
			private readonly SectorDescription <ConquestSector>k__BackingField; //Field offset: 0x18

			public SectorDescription ConquestSector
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

			public AddSectorByAppointmentWin(SectorDescription ConquestSector) { }

			[CompilerGenerated]
			protected AddSectorByAppointmentWin(AddSectorByAppointmentWin original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription ConquestSector) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(AddSectorByAppointmentWin other) { }

			[CompilerGenerated]
			public SectorDescription get_ConquestSector() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(AddSectorByAppointmentWin left, AddSectorByAppointmentWin right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(AddSectorByAppointmentWin left, AddSectorByAppointmentWin right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestSector(SectorDescription value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class AddSectorByBetWin : GlobalNotification, IEquatable<AddSectorByBetWin>
		{
			[CompilerGenerated]
			private readonly SectorDescription <ConquestSector>k__BackingField; //Field offset: 0x18

			public SectorDescription ConquestSector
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

			public AddSectorByBetWin(SectorDescription ConquestSector) { }

			[CompilerGenerated]
			protected AddSectorByBetWin(AddSectorByBetWin original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription ConquestSector) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(AddSectorByBetWin other) { }

			[CompilerGenerated]
			public SectorDescription get_ConquestSector() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(AddSectorByBetWin left, AddSectorByBetWin right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(AddSectorByBetWin left, AddSectorByBetWin right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestSector(SectorDescription value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class ClanBattlePhase : GlobalNotification, IEquatable<ClanBattlePhase>
		{
			[CompilerGenerated]
			private readonly string <Text>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly string <ColorText>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly long <ActualityEndTs>k__BackingField; //Field offset: 0x28
			[CompilerGenerated]
			private readonly NotificationType <notificationType>k__BackingField; //Field offset: 0x30

			public long ActualityEndTs
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 5
			}

			public string ColorText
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

			public NotificationType notificationType
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public string Text
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public ClanBattlePhase(string Text, string ColorText, long ActualityEndTs, NotificationType notificationType) { }

			[CompilerGenerated]
			protected ClanBattlePhase(ClanBattlePhase original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Text, out string ColorText, out long ActualityEndTs, out NotificationType notificationType) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(ClanBattlePhase other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			public long get_ActualityEndTs() { }

			[CompilerGenerated]
			public string get_ColorText() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public NotificationType get_notificationType() { }

			[CompilerGenerated]
			public string get_Text() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(ClanBattlePhase left, ClanBattlePhase right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(ClanBattlePhase left, ClanBattlePhase right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ActualityEndTs(long value) { }

			[CompilerGenerated]
			public void set_ColorText(string value) { }

			[CompilerGenerated]
			public void set_notificationType(NotificationType value) { }

			[CompilerGenerated]
			public void set_Text(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		[Nullable(0)]
		[NullableContext(1)]
		internal class ClanShowdown : GlobalNotification, IEquatable<ClanShowdown>
		{
			[CompilerGenerated]
			private readonly int <AttackersCap>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly int <DefendersCap>k__BackingField; //Field offset: 0x1C
			[CompilerGenerated]
			private readonly long <EndTs>k__BackingField; //Field offset: 0x20

			public int AttackersCap
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public int DefendersCap
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public long EndTs
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 5
			}

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				 get { } //Length: 77
			}

			public ClanShowdown(int AttackersCap, int DefendersCap, long EndTs) { }

			[CompilerGenerated]
			protected ClanShowdown(ClanShowdown original) { }

			[CompilerGenerated]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out int AttackersCap, out int DefendersCap, out long EndTs) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(ClanShowdown other) { }

			[CompilerGenerated]
			public int get_AttackersCap() { }

			[CompilerGenerated]
			public int get_DefendersCap() { }

			[CompilerGenerated]
			public long get_EndTs() { }

			[CompilerGenerated]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(ClanShowdown left, ClanShowdown right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(ClanShowdown left, ClanShowdown right) { }

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_AttackersCap(int value) { }

			[CompilerGenerated]
			public void set_DefendersCap(int value) { }

			[CompilerGenerated]
			public void set_EndTs(long value) { }

			[CompilerGenerated]
			public virtual string ToString() { }

		}

		[Nullable(0)]
		[NullableContext(1)]
		internal class Confiscation : GlobalNotification, IEquatable<Confiscation>
		{
			[CompilerGenerated]
			private readonly long <Time>k__BackingField; //Field offset: 0x18

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				 get { } //Length: 77
			}

			public long Time
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 5
			}

			public Confiscation(long Time) { }

			[CompilerGenerated]
			protected Confiscation(Confiscation original) { }

			[CompilerGenerated]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out long Time) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(Confiscation other) { }

			[CompilerGenerated]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public long get_Time() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(Confiscation left, Confiscation right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(Confiscation left, Confiscation right) { }

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_Time(long value) { }

			[CompilerGenerated]
			public virtual string ToString() { }

		}

		internal class ConquestTaxPoint : GlobalNotification, IEquatable<ConquestTaxPoint>
		{
			[CompilerGenerated]
			private readonly string <Message>k__BackingField; //Field offset: 0x18

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string Message
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public ConquestTaxPoint(string Message) { }

			[CompilerGenerated]
			protected ConquestTaxPoint(ConquestTaxPoint original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Message) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(ConquestTaxPoint other) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_Message() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(ConquestTaxPoint left, ConquestTaxPoint right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(ConquestTaxPoint left, ConquestTaxPoint right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_Message(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class DebtNotification : GlobalNotification, IEquatable<DebtNotification>
		{
			[CompilerGenerated]
			private readonly string <Text>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly string <ColorText>k__BackingField; //Field offset: 0x20

			public string ColorText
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

			public string Text
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public DebtNotification(string Text, string ColorText) { }

			[CompilerGenerated]
			protected DebtNotification(DebtNotification original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Text, out string ColorText) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(DebtNotification other) { }

			[CompilerGenerated]
			public string get_ColorText() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_Text() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(DebtNotification left, DebtNotification right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(DebtNotification left, DebtNotification right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ColorText(string value) { }

			[CompilerGenerated]
			public void set_Text(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class Default : GlobalNotification, IEquatable<Default>
		{
			[CompilerGenerated]
			private readonly string <Message>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly string <Title>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly ColorType <ColorType>k__BackingField; //Field offset: 0x28
			[CompilerGenerated]
			private readonly bool <NeedIcon>k__BackingField; //Field offset: 0x2C

			public ColorType ColorType
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string Message
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public bool NeedIcon
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public string Title
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public Default(string Message, string Title, ColorType ColorType, bool NeedIcon = true) { }

			[CompilerGenerated]
			protected Default(Default original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Message, out string Title, out ColorType ColorType, out bool NeedIcon) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(Default other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			public ColorType get_ColorType() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_Message() { }

			[CompilerGenerated]
			public bool get_NeedIcon() { }

			[CompilerGenerated]
			public string get_Title() { }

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
			public void set_ColorType(ColorType value) { }

			[CompilerGenerated]
			public void set_Message(string value) { }

			[CompilerGenerated]
			public void set_NeedIcon(bool value) { }

			[CompilerGenerated]
			public void set_Title(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		[Nullable(0)]
		[NullableContext(1)]
		internal class EvictedNotification : GlobalNotification, IEquatable<EvictedNotification>
		{

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				 get { } //Length: 77
			}

			public EvictedNotification() { }

			[CompilerGenerated]
			protected EvictedNotification(EvictedNotification original) { }

			[CompilerGenerated]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(EvictedNotification other) { }

			[CompilerGenerated]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(EvictedNotification left, EvictedNotification right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(EvictedNotification left, EvictedNotification right) { }

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public virtual string ToString() { }

		}

		internal class LocationEvent : GlobalNotification, IEquatable<LocationEvent>
		{
			[CompilerGenerated]
			private readonly bool <IsStarted>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly string <EventName>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly Sprite <Icon>k__BackingField; //Field offset: 0x28

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string EventName
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public Sprite Icon
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public bool IsStarted
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public LocationEvent(bool IsStarted, string EventName, Sprite Icon) { }

			[CompilerGenerated]
			protected LocationEvent(LocationEvent original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out bool IsStarted, out string EventName, out Sprite Icon) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(LocationEvent other) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_EventName() { }

			[CompilerGenerated]
			public Sprite get_Icon() { }

			[CompilerGenerated]
			public bool get_IsStarted() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(LocationEvent left, LocationEvent right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(LocationEvent left, LocationEvent right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_EventName(string value) { }

			[CompilerGenerated]
			public void set_Icon(Sprite value) { }

			[CompilerGenerated]
			public void set_IsStarted(bool value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class NewRealmCreated : GlobalNotification, IEquatable<NewRealmCreated>
		{
			[CompilerGenerated]
			private readonly RealmTypeDescription <RealmType>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly int <FirstWordIndex>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly int <SecondWordIndex>k__BackingField; //Field offset: 0x24

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public int FirstWordIndex
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public RealmTypeDescription RealmType
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public int SecondWordIndex
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public NewRealmCreated(RealmTypeDescription RealmType, int FirstWordIndex, int SecondWordIndex) { }

			[CompilerGenerated]
			protected NewRealmCreated(NewRealmCreated original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out RealmTypeDescription RealmType, out int FirstWordIndex, out int SecondWordIndex) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(NewRealmCreated other) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public int get_FirstWordIndex() { }

			[CompilerGenerated]
			public RealmTypeDescription get_RealmType() { }

			[CompilerGenerated]
			public int get_SecondWordIndex() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(NewRealmCreated left, NewRealmCreated right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(NewRealmCreated left, NewRealmCreated right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_FirstWordIndex(int value) { }

			[CompilerGenerated]
			public void set_RealmType(RealmTypeDescription value) { }

			[CompilerGenerated]
			public void set_SecondWordIndex(int value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		[Nullable(0)]
		[NullableContext(1)]
		internal class NewSettlementsUnlockedNotification : GlobalNotification, IEquatable<NewSettlementsUnlockedNotification>
		{

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				 get { } //Length: 77
			}

			public NewSettlementsUnlockedNotification() { }

			[CompilerGenerated]
			protected NewSettlementsUnlockedNotification(NewSettlementsUnlockedNotification original) { }

			[CompilerGenerated]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(NewSettlementsUnlockedNotification other) { }

			[CompilerGenerated]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(NewSettlementsUnlockedNotification left, NewSettlementsUnlockedNotification right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(NewSettlementsUnlockedNotification left, NewSettlementsUnlockedNotification right) { }

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public virtual string ToString() { }

		}

		internal class Notification : GlobalNotification, IEquatable<Notification>
		{
			[CompilerGenerated]
			private readonly string <Message>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly string <Title>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly long <Time>k__BackingField; //Field offset: 0x28
			[CompilerGenerated]
			private readonly Sprite <Sprite>k__BackingField; //Field offset: 0x30
			[CompilerGenerated]
			private readonly ColorType <ColorType>k__BackingField; //Field offset: 0x38
			[CompilerGenerated]
			private readonly Nullable<GlobalUISoundType> <NotificationSound>k__BackingField; //Field offset: 0x3C

			public ColorType ColorType
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string Message
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public Nullable<GlobalUISoundType> NotificationSound
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 5
			}

			public Sprite Sprite
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public long Time
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 5
			}

			public string Title
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public Notification(string Message, string Title, long Time, Sprite Sprite, ColorType ColorType, Nullable<GlobalUISoundType> NotificationSound) { }

			[CompilerGenerated]
			protected Notification(Notification original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Message, out string Title, out long Time, out Sprite Sprite, out ColorType ColorType, out Nullable<GlobalUISoundType>& NotificationSound) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(Notification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			public ColorType get_ColorType() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_Message() { }

			[CompilerGenerated]
			public Nullable<GlobalUISoundType> get_NotificationSound() { }

			[CompilerGenerated]
			public Sprite get_Sprite() { }

			[CompilerGenerated]
			public long get_Time() { }

			[CompilerGenerated]
			public string get_Title() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(Notification left, Notification right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(Notification left, Notification right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ColorType(ColorType value) { }

			[CompilerGenerated]
			public void set_Message(string value) { }

			[CompilerGenerated]
			public void set_NotificationSound(Nullable<GlobalUISoundType> value) { }

			[CompilerGenerated]
			public void set_Sprite(Sprite value) { }

			[CompilerGenerated]
			public void set_Time(long value) { }

			[CompilerGenerated]
			public void set_Title(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class ObjectClanAppointment : GlobalNotification, IEquatable<ObjectClanAppointment>
		{
			[CompilerGenerated]
			private readonly bool <IsWin>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly ClanConquestObjectTypeDescription <ConquestObject>k__BackingField; //Field offset: 0x20

			public ClanConquestObjectTypeDescription ConquestObject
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

			public bool IsWin
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public ObjectClanAppointment(bool IsWin, ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			protected ObjectClanAppointment(ObjectClanAppointment original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(ObjectClanAppointment other) { }

			[CompilerGenerated]
			public ClanConquestObjectTypeDescription get_ConquestObject() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public bool get_IsWin() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(ObjectClanAppointment left, ObjectClanAppointment right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(ObjectClanAppointment left, ObjectClanAppointment right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestObject(ClanConquestObjectTypeDescription value) { }

			[CompilerGenerated]
			public void set_IsWin(bool value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class ObjectClanBet : GlobalNotification, IEquatable<ObjectClanBet>
		{
			[CompilerGenerated]
			private readonly bool <IsWin>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly ClanConquestObjectTypeDescription <ConquestObject>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly long <AppointmentStartTs>k__BackingField; //Field offset: 0x28

			public long AppointmentStartTs
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 5
			}

			public ClanConquestObjectTypeDescription ConquestObject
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

			public bool IsWin
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public ObjectClanBet(bool IsWin, ClanConquestObjectTypeDescription ConquestObject, long AppointmentStartTs) { }

			[CompilerGenerated]
			protected ObjectClanBet(ObjectClanBet original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out ClanConquestObjectTypeDescription ConquestObject, out long AppointmentStartTs) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(ObjectClanBet other) { }

			[CompilerGenerated]
			public long get_AppointmentStartTs() { }

			[CompilerGenerated]
			public ClanConquestObjectTypeDescription get_ConquestObject() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public bool get_IsWin() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(ObjectClanBet left, ObjectClanBet right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(ObjectClanBet left, ObjectClanBet right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_AppointmentStartTs(long value) { }

			[CompilerGenerated]
			public void set_ConquestObject(ClanConquestObjectTypeDescription value) { }

			[CompilerGenerated]
			public void set_IsWin(bool value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class PlotAlarm : GlobalNotification, IEquatable<PlotAlarm>
		{
			[CompilerGenerated]
			private readonly PlotAlarmNotification <AlarmNotification>k__BackingField; //Field offset: 0x18

			public PlotAlarmNotification AlarmNotification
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

			public PlotAlarm(PlotAlarmNotification AlarmNotification) { }

			[CompilerGenerated]
			protected PlotAlarm(PlotAlarm original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out PlotAlarmNotification AlarmNotification) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(PlotAlarm other) { }

			[CompilerGenerated]
			public PlotAlarmNotification get_AlarmNotification() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(PlotAlarm left, PlotAlarm right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(PlotAlarm left, PlotAlarm right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_AlarmNotification(PlotAlarmNotification value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class RemoveObjectByAppointmentLose : GlobalNotification, IEquatable<RemoveObjectByAppointmentLose>
		{
			[CompilerGenerated]
			private readonly ClanConquestObjectTypeDescription <ConquestObject>k__BackingField; //Field offset: 0x18

			public ClanConquestObjectTypeDescription ConquestObject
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

			public RemoveObjectByAppointmentLose(ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			protected RemoveObjectByAppointmentLose(RemoveObjectByAppointmentLose original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(RemoveObjectByAppointmentLose other) { }

			[CompilerGenerated]
			public ClanConquestObjectTypeDescription get_ConquestObject() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(RemoveObjectByAppointmentLose left, RemoveObjectByAppointmentLose right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(RemoveObjectByAppointmentLose left, RemoveObjectByAppointmentLose right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestObject(ClanConquestObjectTypeDescription value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class RemoveSectorByAppointmentLose : GlobalNotification, IEquatable<RemoveSectorByAppointmentLose>
		{
			[CompilerGenerated]
			private readonly SectorDescription <ConquestSector>k__BackingField; //Field offset: 0x18

			public SectorDescription ConquestSector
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

			public RemoveSectorByAppointmentLose(SectorDescription ConquestSector) { }

			[CompilerGenerated]
			protected RemoveSectorByAppointmentLose(RemoveSectorByAppointmentLose original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription ConquestSector) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(RemoveSectorByAppointmentLose other) { }

			[CompilerGenerated]
			public SectorDescription get_ConquestSector() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(RemoveSectorByAppointmentLose left, RemoveSectorByAppointmentLose right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(RemoveSectorByAppointmentLose left, RemoveSectorByAppointmentLose right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestSector(SectorDescription value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		[Nullable(0)]
		[NullableContext(1)]
		internal class RouletteWinnerNumber : GlobalNotification, IEquatable<RouletteWinnerNumber>
		{
			[CompilerGenerated]
			private readonly int <WinnerNumber>k__BackingField; //Field offset: 0x18

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				 get { } //Length: 77
			}

			public int WinnerNumber
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public RouletteWinnerNumber(int WinnerNumber) { }

			[CompilerGenerated]
			protected RouletteWinnerNumber(RouletteWinnerNumber original) { }

			[CompilerGenerated]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out int WinnerNumber) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(RouletteWinnerNumber other) { }

			[CompilerGenerated]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public int get_WinnerNumber() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(RouletteWinnerNumber left, RouletteWinnerNumber right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(RouletteWinnerNumber left, RouletteWinnerNumber right) { }

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_WinnerNumber(int value) { }

			[CompilerGenerated]
			public virtual string ToString() { }

		}

		internal class RouletteWinners : GlobalNotification, IEquatable<RouletteWinners>
		{
			[CompilerGenerated]
			private readonly string <WinnersList>k__BackingField; //Field offset: 0x18

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string WinnersList
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public RouletteWinners(string WinnersList) { }

			[CompilerGenerated]
			protected RouletteWinners(RouletteWinners original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string WinnersList) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(RouletteWinners other) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_WinnersList() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(RouletteWinners left, RouletteWinners right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(RouletteWinners left, RouletteWinners right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_WinnersList(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class SectorClanAppointment : GlobalNotification, IEquatable<SectorClanAppointment>
		{
			[CompilerGenerated]
			private readonly bool <IsWin>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly SectorDescription <ConquestSector>k__BackingField; //Field offset: 0x20

			public SectorDescription ConquestSector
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

			public bool IsWin
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public SectorClanAppointment(bool IsWin, SectorDescription ConquestSector) { }

			[CompilerGenerated]
			protected SectorClanAppointment(SectorClanAppointment original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out SectorDescription ConquestSector) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(SectorClanAppointment other) { }

			[CompilerGenerated]
			public SectorDescription get_ConquestSector() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public bool get_IsWin() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(SectorClanAppointment left, SectorClanAppointment right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(SectorClanAppointment left, SectorClanAppointment right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ConquestSector(SectorDescription value) { }

			[CompilerGenerated]
			public void set_IsWin(bool value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class SectorClanBet : GlobalNotification, IEquatable<SectorClanBet>
		{
			[CompilerGenerated]
			private readonly bool <IsWin>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly SectorDescription <ConquestSector>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly long <AppointmentStartTs>k__BackingField; //Field offset: 0x28

			public long AppointmentStartTs
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 5
			}

			public SectorDescription ConquestSector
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

			public bool IsWin
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public SectorClanBet(bool IsWin, SectorDescription ConquestSector, long AppointmentStartTs) { }

			[CompilerGenerated]
			protected SectorClanBet(SectorClanBet original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out SectorDescription ConquestSector, out long AppointmentStartTs) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(SectorClanBet other) { }

			[CompilerGenerated]
			public long get_AppointmentStartTs() { }

			[CompilerGenerated]
			public SectorDescription get_ConquestSector() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public bool get_IsWin() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(SectorClanBet left, SectorClanBet right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(SectorClanBet left, SectorClanBet right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_AppointmentStartTs(long value) { }

			[CompilerGenerated]
			public void set_ConquestSector(SectorDescription value) { }

			[CompilerGenerated]
			public void set_IsWin(bool value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class SectorConquestNotification : GlobalNotification, IEquatable<SectorConquestNotification>
		{
			[CompilerGenerated]
			private readonly string <ClanName>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly Sprite <ClanEmblem>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly string <SectorName>k__BackingField; //Field offset: 0x28

			public Sprite ClanEmblem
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

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string SectorName
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public SectorConquestNotification(string ClanName, Sprite ClanEmblem, string SectorName) { }

			[CompilerGenerated]
			protected SectorConquestNotification(SectorConquestNotification original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string ClanName, out Sprite ClanEmblem, out string SectorName) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(SectorConquestNotification other) { }

			[CompilerGenerated]
			public Sprite get_ClanEmblem() { }

			[CompilerGenerated]
			public string get_ClanName() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_SectorName() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(SectorConquestNotification left, SectorConquestNotification right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(SectorConquestNotification left, SectorConquestNotification right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ClanEmblem(Sprite value) { }

			[CompilerGenerated]
			public void set_ClanName(string value) { }

			[CompilerGenerated]
			public void set_SectorName(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class SomeoneIsTakingTax : GlobalNotification, IEquatable<SomeoneIsTakingTax>
		{
			[CompilerGenerated]
			private readonly string <Message>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly string <Title>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private readonly ColorType <ColorType>k__BackingField; //Field offset: 0x28

			public ColorType ColorType
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string Message
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public string Title
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public SomeoneIsTakingTax(string Message, string Title, ColorType ColorType) { }

			[CompilerGenerated]
			protected SomeoneIsTakingTax(SomeoneIsTakingTax original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Message, out string Title, out ColorType ColorType) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(SomeoneIsTakingTax other) { }

			[CompilerGenerated]
			public ColorType get_ColorType() { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_Message() { }

			[CompilerGenerated]
			public string get_Title() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(SomeoneIsTakingTax left, SomeoneIsTakingTax right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(SomeoneIsTakingTax left, SomeoneIsTakingTax right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_ColorType(ColorType value) { }

			[CompilerGenerated]
			public void set_Message(string value) { }

			[CompilerGenerated]
			public void set_Title(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class TaxPoint : GlobalNotification, IEquatable<TaxPoint>
		{
			[CompilerGenerated]
			private readonly string <Message>k__BackingField; //Field offset: 0x18

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public string Message
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public TaxPoint(string Message) { }

			[CompilerGenerated]
			protected TaxPoint(TaxPoint original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Message) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(TaxPoint other) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_Message() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(TaxPoint left, TaxPoint right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(TaxPoint left, TaxPoint right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_Message(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		internal class VendorTreeNodeAvailable : GlobalNotification, IEquatable<VendorTreeNodeAvailable>
		{
			[CompilerGenerated]
			private readonly string <Message>k__BackingField; //Field offset: 0x18

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 2643
			}

			public string Message
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public VendorTreeNodeAvailable(string Message) { }

			[CompilerGenerated]
			protected VendorTreeNodeAvailable(VendorTreeNodeAvailable original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual GlobalNotification <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out string Message) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(GlobalNotification other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(VendorTreeNodeAvailable other) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public string get_Message() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(VendorTreeNodeAvailable left, VendorTreeNodeAvailable right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(VendorTreeNodeAvailable left, VendorTreeNodeAvailable right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_Message(string value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		[CompilerGenerated]
		private readonly bool <SkipSimilarByType>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public bool SkipSimilarByType
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		protected GlobalNotification(bool SkipSimilarByType) { }

		[CompilerGenerated]
		protected GlobalNotification(GlobalNotification original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public abstract GlobalNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out bool SkipSimilarByType) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(GlobalNotification other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_SkipSimilarByType() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(GlobalNotification left, GlobalNotification right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(GlobalNotification left, GlobalNotification right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_SkipSimilarByType(bool value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	private readonly Queue<GlobalNotification> _messages; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsFinalCountdownActive>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private GlobalNotification <Current>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private GlobalNotification <LastNotification>k__BackingField; //Field offset: 0x28

	public int Count
	{
		 get { } //Length: 60
	}

	public GlobalNotification Current
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsFinalCountdownActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Obsolete("Only for testers and cheats")]
	public private GlobalNotification LastNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GlobalNotificationModel() { }

	public void Clear() { }

	public bool ContainsInQueueOrCurrent(Type notificationType) { }

	public GlobalNotification Dequeue() { }

	public void Enqueue(GlobalNotification notification) { }

	public int get_Count() { }

	[CompilerGenerated]
	public GlobalNotification get_Current() { }

	[CompilerGenerated]
	public bool get_IsFinalCountdownActive() { }

	[CompilerGenerated]
	public GlobalNotification get_LastNotification() { }

	public void NotificationProcessed() { }

	[CompilerGenerated]
	public void set_Current(GlobalNotification value) { }

	[CompilerGenerated]
	public void set_IsFinalCountdownActive(bool value) { }

	[CompilerGenerated]
	private void set_LastNotification(GlobalNotification value) { }

}

