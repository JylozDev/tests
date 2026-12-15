namespace Game.Battle.UiUpdater;

public class HintParamsModel
{
	[CompilerGenerated]
	private Vector3 <GlobalPosition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector3 <ScreenNormalizedPosition>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IsHovered>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <Alpha>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <LastUpdateFrame>k__BackingField; //Field offset: 0x30

	public private float Alpha
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector3 GlobalPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private bool IsHovered
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int LastUpdateFrame
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private Vector3 ScreenNormalizedPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public HintParamsModel() { }

	public HintParamsModel(Vector3 pos, Vector3 screenNormalizedPosition) { }

	[CompilerGenerated]
	public float get_Alpha() { }

	[CompilerGenerated]
	public Vector3 get_GlobalPosition() { }

	[CompilerGenerated]
	public bool get_IsHovered() { }

	[CompilerGenerated]
	public int get_LastUpdateFrame() { }

	[CompilerGenerated]
	public Vector3 get_ScreenNormalizedPosition() { }

	[CompilerGenerated]
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	private void set_GlobalPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_IsHovered(bool value) { }

	[CompilerGenerated]
	public void set_LastUpdateFrame(int value) { }

	[CompilerGenerated]
	private void set_ScreenNormalizedPosition(Vector3 value) { }

	public void SetAlpha(float value) { }

	public void SetIsHovered(bool value) { }

	public void SetPositions(Vector3 globalPosition, Vector3 screenNormalizedPosition) { }

}

