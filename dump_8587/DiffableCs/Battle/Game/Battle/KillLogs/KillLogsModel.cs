namespace Game.Battle.KillLogs;

public class KillLogsModel
{
	internal class KillLog : IEquatable<KillLog>
	{
		[CompilerGenerated]
		private readonly string <KillerName>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Color <KillerColor>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <VictimName>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly Color <VictimColor>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly KillLogIconSize <IconSize>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private readonly Sprite <Icon>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		private readonly bool <HasKnocked>k__BackingField; //Field offset: 0x50

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public bool HasKnocked
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Sprite Icon
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public KillLogIconSize IconSize
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Color KillerColor
		{
			[CompilerGenerated]
			 get { } //Length: 11
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public string KillerName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Color VictimColor
		{
			[CompilerGenerated]
			 get { } //Length: 11
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public string VictimName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public KillLog(string KillerName, Color KillerColor, string VictimName, Color VictimColor, KillLogIconSize IconSize, Sprite Icon, bool HasKnocked = false) { }

		[CompilerGenerated]
		protected KillLog(KillLog original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public override KillLog <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string KillerName, out Color KillerColor, out string VictimName, out Color VictimColor, out KillLogIconSize IconSize, out Sprite Icon, out bool HasKnocked) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KillLog other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_HasKnocked() { }

		[CompilerGenerated]
		public Sprite get_Icon() { }

		[CompilerGenerated]
		public KillLogIconSize get_IconSize() { }

		[CompilerGenerated]
		public Color get_KillerColor() { }

		[CompilerGenerated]
		public string get_KillerName() { }

		[CompilerGenerated]
		public Color get_VictimColor() { }

		[CompilerGenerated]
		public string get_VictimName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KillLog left, KillLog right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KillLog left, KillLog right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_HasKnocked(bool value) { }

		[CompilerGenerated]
		public void set_Icon(Sprite value) { }

		[CompilerGenerated]
		public void set_IconSize(KillLogIconSize value) { }

		[CompilerGenerated]
		public void set_KillerColor(Color value) { }

		[CompilerGenerated]
		public void set_KillerName(string value) { }

		[CompilerGenerated]
		public void set_VictimColor(Color value) { }

		[CompilerGenerated]
		public void set_VictimName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	public readonly Queue<KillLog> KillLogs; //Field offset: 0x10

	public KillLogsModel() { }

}

