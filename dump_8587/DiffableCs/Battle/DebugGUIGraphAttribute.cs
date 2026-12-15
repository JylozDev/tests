//Type is in global namespace

[AttributeUsage(384)]
public class DebugGUIGraphAttribute : Attribute
{
	[CompilerGenerated]
	private float <min>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <max>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Color <color>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <group>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <autoScale>k__BackingField; //Field offset: 0x2C

	public private bool autoScale
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Color color
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int group
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float max
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float min
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public DebugGUIGraphAttribute(float r = 1, float g = 1, float b = 1, float min = 0, float max = 1, int group = 0, bool autoScale = true) { }

	[CompilerGenerated]
	public bool get_autoScale() { }

	[CompilerGenerated]
	public Color get_color() { }

	[CompilerGenerated]
	public int get_group() { }

	[CompilerGenerated]
	public float get_max() { }

	[CompilerGenerated]
	public float get_min() { }

	[CompilerGenerated]
	private void set_autoScale(bool value) { }

	[CompilerGenerated]
	private void set_color(Color value) { }

	[CompilerGenerated]
	private void set_group(int value) { }

	[CompilerGenerated]
	private void set_max(float value) { }

	[CompilerGenerated]
	private void set_min(float value) { }

}

