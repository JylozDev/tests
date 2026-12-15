namespace Sentry.PlatformAbstractions;

[Nullable(0)]
[NullableContext(2)]
public class FrameworkInstallation
{
	[CompilerGenerated]
	private string <ShortName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Version <Version>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Int32> <ServicePack>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Nullable<FrameworkProfile> <Profile>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<Int32> <Release>k__BackingField; //Field offset: 0x30

	public Nullable<FrameworkProfile> Profile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Int32> Release
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Int32> ServicePack
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string ShortName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Version Version
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public FrameworkInstallation() { }

	[CompilerGenerated]
	public Nullable<FrameworkProfile> get_Profile() { }

	[CompilerGenerated]
	public Nullable<Int32> get_Release() { }

	[CompilerGenerated]
	public Nullable<Int32> get_ServicePack() { }

	[CompilerGenerated]
	public string get_ShortName() { }

	[CompilerGenerated]
	public Version get_Version() { }

	[CompilerGenerated]
	public void set_Profile(Nullable<FrameworkProfile> value) { }

	[CompilerGenerated]
	public void set_Release(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_ServicePack(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_ShortName(string value) { }

	[CompilerGenerated]
	public void set_Version(Version value) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

