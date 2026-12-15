namespace Game.Realm.Map.Camera;

[CreateAssetMenu(fileName = "MapCameraSettingsViewDescription", menuName = "ScriptableObjects/ViewDescription/MapCameraSettingsViewDescription", order = 0)]
public class MapCameraSettingsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private float <MinDistance>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <MaxDistance>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private float <DetailDistance>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private float <DragInertia>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private float <ZoomSpeed>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <ZoomLerpSpeed>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private Vector2 <BordersCenter>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <BordersSize>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <BorderRubberbandDrag>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private float <StartDistance>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <LookPositionStart>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Location")]
	[SerializeField]
	private float <LocationSpeed>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[Header("Sector")]
	[SerializeField]
	private float <SectorDistance>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private float <SectorSpeed>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private float <SectorZoomSpeed>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Vector2 <BordersMin>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private Vector2 <BordersMax>k__BackingField; //Field offset: 0x6C

	public private float BorderRubberbandDrag
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector2 BordersCenter
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 BordersMax
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 BordersMin
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 BordersSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private float DetailDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float DragInertia
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float LocationSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector3 LookPositionStart
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private float MaxDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SectorDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SectorSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SectorZoomSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float StartDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float ZoomLerpSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float ZoomSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public MapCameraSettingsViewDescription() { }

	public Vector3 ClampByBorders(Vector3 value) { }

	public float ClampByDistance(float value) { }

	[CompilerGenerated]
	public float get_BorderRubberbandDrag() { }

	[CompilerGenerated]
	public Vector2 get_BordersCenter() { }

	[CompilerGenerated]
	public Vector2 get_BordersMax() { }

	[CompilerGenerated]
	public Vector2 get_BordersMin() { }

	[CompilerGenerated]
	public Vector2 get_BordersSize() { }

	[CompilerGenerated]
	public float get_DetailDistance() { }

	[CompilerGenerated]
	public float get_DragInertia() { }

	[CompilerGenerated]
	public float get_LocationSpeed() { }

	[CompilerGenerated]
	public Vector3 get_LookPositionStart() { }

	[CompilerGenerated]
	public float get_MaxDistance() { }

	[CompilerGenerated]
	public float get_MinDistance() { }

	[CompilerGenerated]
	public float get_SectorDistance() { }

	[CompilerGenerated]
	public float get_SectorSpeed() { }

	[CompilerGenerated]
	public float get_SectorZoomSpeed() { }

	[CompilerGenerated]
	public float get_StartDistance() { }

	[CompilerGenerated]
	public float get_ZoomLerpSpeed() { }

	[CompilerGenerated]
	public float get_ZoomSpeed() { }

	public float GetDistanceByNormalizedValue(float normalizedValue) { }

	public float GetNormalizedDistance(float distanceValue) { }

	public float GetNormalizedZoomByDistance(float distanceValue) { }

	public bool IsDetailDistance(float distance) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BorderRubberbandDrag(float value) { }

	[CompilerGenerated]
	private void set_BordersCenter(Vector2 value) { }

	[CompilerGenerated]
	private void set_BordersMax(Vector2 value) { }

	[CompilerGenerated]
	private void set_BordersMin(Vector2 value) { }

	[CompilerGenerated]
	private void set_BordersSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_DetailDistance(float value) { }

	[CompilerGenerated]
	private void set_DragInertia(float value) { }

	[CompilerGenerated]
	private void set_LocationSpeed(float value) { }

	[CompilerGenerated]
	private void set_LookPositionStart(Vector3 value) { }

	[CompilerGenerated]
	private void set_MaxDistance(float value) { }

	[CompilerGenerated]
	private void set_MinDistance(float value) { }

	[CompilerGenerated]
	private void set_SectorDistance(float value) { }

	[CompilerGenerated]
	private void set_SectorSpeed(float value) { }

	[CompilerGenerated]
	private void set_SectorZoomSpeed(float value) { }

	[CompilerGenerated]
	private void set_StartDistance(float value) { }

	[CompilerGenerated]
	private void set_ZoomLerpSpeed(float value) { }

	[CompilerGenerated]
	private void set_ZoomSpeed(float value) { }

}

