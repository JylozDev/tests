namespace Game.Global.CustomizeScene;

public class SceneRotationInputModel
{
	public bool IsActive; //Field offset: 0x10
	[CompilerGenerated]
	private Vector2 <ClickPosition>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Vector2 <DragDelta>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsDragged>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <YawInertiaVelocity>k__BackingField; //Field offset: 0x2C

	public private Vector2 ClickPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 DragDelta
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private bool IsClicked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsDragged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float YawInertiaVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public SceneRotationInputModel() { }

	public void ClearClick() { }

	public void ClearRollDrag() { }

	public void ClearYawDrag() { }

	public void DecreaseYawDrag(float stopTimeSeconds, float deltaTime) { }

	public void EndDrag() { }

	[CompilerGenerated]
	public Vector2 get_ClickPosition() { }

	[CompilerGenerated]
	public Vector2 get_DragDelta() { }

	[CompilerGenerated]
	public bool get_IsClicked() { }

	[CompilerGenerated]
	public bool get_IsDragged() { }

	[CompilerGenerated]
	public float get_YawInertiaVelocity() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_ClickPosition(Vector2 value) { }

	[CompilerGenerated]
	private void set_DragDelta(Vector2 value) { }

	[CompilerGenerated]
	private void set_IsClicked(bool value) { }

	[CompilerGenerated]
	private void set_IsDragged(bool value) { }

	[CompilerGenerated]
	private void set_YawInertiaVelocity(float value) { }

	public void SetClick(Vector2 position) { }

	public void SetDelta(Vector2 delta, bool isDrag, float deltaTime) { }

}

