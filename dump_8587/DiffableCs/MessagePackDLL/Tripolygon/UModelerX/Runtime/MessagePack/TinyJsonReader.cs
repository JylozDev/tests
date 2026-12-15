namespace Tripolygon.UModelerX.Runtime.MessagePack;

internal class TinyJsonReader : IDisposable
{
	private readonly TextReader reader; //Field offset: 0x10
	private readonly bool disposeInnerReader; //Field offset: 0x18
	private StringBuilder reusableBuilder; //Field offset: 0x20
	[CompilerGenerated]
	private TinyJsonToken <TokenType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ValueType <ValueType>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private double <DoubleValue>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <LongValue>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ulong <ULongValue>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private decimal <DecimalValue>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <StringValue>k__BackingField; //Field offset: 0x58

	public private decimal DecimalValue
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private double DoubleValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private long LongValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private string StringValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TinyJsonToken TokenType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ulong ULongValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private ValueType ValueType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TinyJsonReader(TextReader reader, bool disposeInnerReader = true) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public decimal get_DecimalValue() { }

	[CompilerGenerated]
	public double get_DoubleValue() { }

	[CompilerGenerated]
	public long get_LongValue() { }

	[CompilerGenerated]
	public string get_StringValue() { }

	[CompilerGenerated]
	public TinyJsonToken get_TokenType() { }

	[CompilerGenerated]
	public ulong get_ULongValue() { }

	[CompilerGenerated]
	public ValueType get_ValueType() { }

	private static bool IsWordBreak(char c) { }

	public bool Read() { }

	private char ReadChar() { }

	private void ReadNextToken() { }

	private void ReadNumber() { }

	private void ReadString() { }

	private void ReadValue() { }

	[CompilerGenerated]
	private void set_DecimalValue(decimal value) { }

	[CompilerGenerated]
	private void set_DoubleValue(double value) { }

	[CompilerGenerated]
	private void set_LongValue(long value) { }

	[CompilerGenerated]
	private void set_StringValue(string value) { }

	[CompilerGenerated]
	private void set_TokenType(TinyJsonToken value) { }

	[CompilerGenerated]
	private void set_ULongValue(ulong value) { }

	[CompilerGenerated]
	private void set_ValueType(ValueType value) { }

	private void SkipWhiteSpace() { }

}

