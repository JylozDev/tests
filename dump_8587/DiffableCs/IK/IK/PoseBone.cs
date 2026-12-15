namespace IK;

public abstract class PoseBone : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private VisibleDistance <Distance>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <Mute>k__BackingField; //Field offset: 0x24

	public private VisibleDistance Distance
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool Mute
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected PoseBone() { }

	[CompilerGenerated]
	public VisibleDistance get_Distance() { }

	[CompilerGenerated]
	public bool get_Mute() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	private void set_Distance(VisibleDistance value) { }

	[CompilerGenerated]
	public void set_Mute(bool value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

}

