namespace Game.Realm.Map.Camera;

public class MapCameraModel
{
	private const float _positionSqrTollerance = 0,01; //Field offset: 0x0
	private const float _distanceTollerance = 0,1; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3 <CurrentPosition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector3 <TargetPosition>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IsDragged>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsZoomSliderDragged>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private float <CurrentDistance>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private float <TargetDistance>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <PositionSpeed>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private float <ZoomSpeed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Vector2 <TargetDistanceScreenPosition>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private float <NormalizedZoom>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private float <NormalizedDistance>k__BackingField; //Field offset: 0x48

	public private float CurrentDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public Vector3 CurrentPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public bool IsCurrentDistanceOnTarget
	{
		 get { } //Length: 32
	}

	public bool IsCurrentPositionOnTarget
	{
		 get { } //Length: 83
	}

	public bool IsDragged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsZoomSliderDragged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private float NormalizedDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float NormalizedZoom
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float PositionSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float TargetDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector2 TargetDistanceScreenPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector3 TargetPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private float ZoomSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public MapCameraModel() { }

	[CompilerGenerated]
	public float get_CurrentDistance() { }

	[CompilerGenerated]
	public Vector3 get_CurrentPosition() { }

	public bool get_IsCurrentDistanceOnTarget() { }

	public bool get_IsCurrentPositionOnTarget() { }

	[CompilerGenerated]
	public bool get_IsDragged() { }

	[CompilerGenerated]
	public bool get_IsZoomSliderDragged() { }

	[CompilerGenerated]
	public float get_NormalizedDistance() { }

	[CompilerGenerated]
	public float get_NormalizedZoom() { }

	[CompilerGenerated]
	public float get_PositionSpeed() { }

	[CompilerGenerated]
	public float get_TargetDistance() { }

	[CompilerGenerated]
	public Vector2 get_TargetDistanceScreenPosition() { }

	[CompilerGenerated]
	public Vector3 get_TargetPosition() { }

	[CompilerGenerated]
	public float get_ZoomSpeed() { }

	[CompilerGenerated]
	private void set_CurrentDistance(float value) { }

	[CompilerGenerated]
	public void set_CurrentPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_IsDragged(bool value) { }

	[CompilerGenerated]
	public void set_IsZoomSliderDragged(bool value) { }

	[CompilerGenerated]
	private void set_NormalizedDistance(float value) { }

	[CompilerGenerated]
	private void set_NormalizedZoom(float value) { }

	[CompilerGenerated]
	private void set_PositionSpeed(float value) { }

	[CompilerGenerated]
	private void set_TargetDistance(float value) { }

	[CompilerGenerated]
	private void set_TargetDistanceScreenPosition(Vector2 value) { }

	[CompilerGenerated]
	private void set_TargetPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_ZoomSpeed(float value) { }

	public void SetCurrentDistance(float distance, float normalizedZoom, float normalizedDistance) { }

	public void SetTargetDistance(float distance, Vector2 targetDistanceScreenPosition, float speed) { }

	public void SetTargetPosition(Vector3 targetPosition, float speed) { }

}

