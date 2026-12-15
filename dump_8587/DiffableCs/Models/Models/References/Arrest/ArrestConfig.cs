namespace Models.References.Arrest;

[BinarySerializable]
public class ArrestConfig
{
	[CompilerGenerated]
	private readonly long <HandcuffTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ArrestingTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <InterruptArrestingTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <GettingUpTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <SitTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <ForceArrestTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly long <SitFromKnockoutTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <ArrestFinishedHideDelay>k__BackingField; //Field offset: 0x48

	public long ArrestFinishedHideDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ArrestingTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ForceArrestTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long GettingUpTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long HandcuffTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long InterruptArrestingTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SitFromKnockoutTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SitTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ArrestConfig(long handcuffTime, long arrestingTime, long interruptArrestingTime, long gettingUpTime, long sitTime, long forceArrestTime, long sitFromKnockoutTime, long arrestFinishedHideDelay) { }

	[CompilerGenerated]
	public long get_ArrestFinishedHideDelay() { }

	[CompilerGenerated]
	public long get_ArrestingTime() { }

	[CompilerGenerated]
	public long get_ForceArrestTime() { }

	[CompilerGenerated]
	public long get_GettingUpTime() { }

	[CompilerGenerated]
	public long get_HandcuffTime() { }

	[CompilerGenerated]
	public long get_InterruptArrestingTime() { }

	[CompilerGenerated]
	public long get_SitFromKnockoutTime() { }

	[CompilerGenerated]
	public long get_SitTime() { }

}

