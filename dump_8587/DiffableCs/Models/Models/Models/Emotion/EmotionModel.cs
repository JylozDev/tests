namespace Models.Models.Emotion;

public class EmotionModel
{
	private readonly IPrimitiveData<EmotionDescription> _emotion; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x18
	[CompilerGenerated]
	private long <PreCastDuration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <CastDuration>k__BackingField; //Field offset: 0x28

	public long CastDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public EmotionDescription Description
	{
		 get { } //Length: 181
		 set { } //Length: 73
	}

	public long EndTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public long PreCastDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public EmotionModel(IPrimitiveData<EmotionDescription> emotion, IPrimitiveData<Int64> endTs) { }

	[CompilerGenerated]
	public long get_CastDuration() { }

	public EmotionDescription get_Description() { }

	public long get_EndTs() { }

	[CompilerGenerated]
	public long get_PreCastDuration() { }

	[CompilerGenerated]
	public void set_CastDuration(long value) { }

	public void set_Description(EmotionDescription value) { }

	public void set_EndTs(long value) { }

	[CompilerGenerated]
	public void set_PreCastDuration(long value) { }

}

