namespace UI.NumberSuffix;

public class NumberSuffixViewDescription
{
	internal class Threshold
	{
		[CompilerGenerated]
		[SerializeField]
		private long <Value>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private bool <NeedRemainder>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private string <Suffix>k__BackingField; //Field offset: 0x20

		public private bool NeedRemainder
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private string Suffix
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private long Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public Threshold() { }

		[CompilerGenerated]
		public bool get_NeedRemainder() { }

		[CompilerGenerated]
		public string get_Suffix() { }

		[CompilerGenerated]
		public long get_Value() { }

		[CompilerGenerated]
		private void set_NeedRemainder(bool value) { }

		[CompilerGenerated]
		private void set_Suffix(string value) { }

		[CompilerGenerated]
		private void set_Value(long value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private string <LocaleCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Threshold[] <Thresholds>k__BackingField; //Field offset: 0x18

	public private string LocaleCode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Threshold[] Thresholds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NumberSuffixViewDescription() { }

	[CompilerGenerated]
	public string get_LocaleCode() { }

	[CompilerGenerated]
	public Threshold[] get_Thresholds() { }

	[CompilerGenerated]
	private void set_LocaleCode(string value) { }

	[CompilerGenerated]
	private void set_Thresholds(Threshold[] value) { }

}

