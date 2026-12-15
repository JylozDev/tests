namespace Game.Global.Dithering;

public class DitheringModel
{
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <Alpha>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Vector3 <OffsetByState>k__BackingField; //Field offset: 0x18
	private int _disableCounter; //Field offset: 0x24

	public float Alpha
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public bool Enabled
	{
		 get { } //Length: 8
	}

	public bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Vector3 OffsetByState
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public DitheringModel() { }

	[CompilerGenerated]
	public float get_Alpha() { }

	public bool get_Enabled() { }

	[CompilerGenerated]
	public bool get_IsActive() { }

	[CompilerGenerated]
	public Vector3 get_OffsetByState() { }

	public void RemoveDisabled() { }

	[CompilerGenerated]
	public void set_Alpha(float value) { }

	[CompilerGenerated]
	public void set_IsActive(bool value) { }

	[CompilerGenerated]
	public void set_OffsetByState(Vector3 value) { }

	public void SetDisabled() { }

}

