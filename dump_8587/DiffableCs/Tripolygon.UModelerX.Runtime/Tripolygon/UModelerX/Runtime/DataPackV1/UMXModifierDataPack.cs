namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
[Union(0, typeof(BendModifierDataPack))]
[Union(1, typeof(FFD2x2x2ModifierDataPack))]
[Union(2, typeof(FFD3x3x3ModifierDataPack))]
[Union(3, typeof(FFD4x4x4ModifierDataPack))]
[Union(4, typeof(MirrorModifierDataPack))]
[Union(5, typeof(PushModifierDataPack))]
[Union(6, typeof(ShellModifierDataPack))]
[Union(7, typeof(SubdivideModifierDataPack))]
[Union(8, typeof(DecimateModifierDataPack))]
[Union(9, typeof(LinearArrayModifierDataPack))]
[Union(10, typeof(RadialArrayModifierDataPack))]
public abstract class UMXModifierDataPack
{
	[CompilerGenerated]
	private bool <IsEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsObjectMode>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private string <BuildVersion>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <InBuildVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x28

	[Key(2)]
	public string BuildVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Key(3)]
	public string InBuildVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Key(0)]
	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Key(1)]
	public bool IsObjectMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public abstract Type ModifierType
	{
		 get { } //Length: 0
	}

	[Key(100)]
	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected UMXModifierDataPack() { }

	public override void Deserialize(OperatorModifier operatorModifier) { }

	[CompilerGenerated]
	public string get_BuildVersion() { }

	[CompilerGenerated]
	public string get_InBuildVersion() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public bool get_IsObjectMode() { }

	public abstract Type get_ModifierType() { }

	[CompilerGenerated]
	public string get_Name() { }

	public override void Serialize(OperatorModifier operatorModifier) { }

	[CompilerGenerated]
	public void set_BuildVersion(string value) { }

	[CompilerGenerated]
	public void set_InBuildVersion(string value) { }

	[CompilerGenerated]
	public void set_IsEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IsObjectMode(bool value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

}

