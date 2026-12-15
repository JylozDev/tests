namespace DevToDev.Analytics.UnityWrapper.Windows;

internal sealed class DTDFinishProgressionEventParameters
{
	[CompilerGenerated]
	private bool <SuccessfulCompletion>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Duration>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private IDictionary<String, Int64> <Spent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IDictionary<String, Int64> <Earned>k__BackingField; //Field offset: 0x20

	public int Duration
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IDictionary<String, Int64> Earned
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IDictionary<String, Int64> Spent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool SuccessfulCompletion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DTDFinishProgressionEventParameters() { }

	internal DTDFinishProgressionEventParameters Clone() { }

	[CompilerGenerated]
	public int get_Duration() { }

	[CompilerGenerated]
	public IDictionary<String, Int64> get_Earned() { }

	[CompilerGenerated]
	public IDictionary<String, Int64> get_Spent() { }

	[CompilerGenerated]
	public bool get_SuccessfulCompletion() { }

	internal IReadOnlyDictionary<String, Int64> GetEarned() { }

	internal IReadOnlyDictionary<String, Int64> GetSpent() { }

	[CompilerGenerated]
	public void set_Duration(int value) { }

	[CompilerGenerated]
	public void set_Earned(IDictionary<String, Int64> value) { }

	[CompilerGenerated]
	public void set_Spent(IDictionary<String, Int64> value) { }

	[CompilerGenerated]
	public void set_SuccessfulCompletion(bool value) { }

	public virtual string ToString() { }

}

