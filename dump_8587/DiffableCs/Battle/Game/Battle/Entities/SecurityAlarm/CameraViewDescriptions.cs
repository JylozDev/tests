namespace Game.Battle.Entities.SecurityAlarm;

[CreateAssetMenu(fileName = "CameraViewDescriptions", menuName = "ScriptableObjects/ViewDescription/CameraViewDescriptions")]
public class CameraViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReference _explosion; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <MarkerPosOffset>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <Broken>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <Hacked>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <Detected>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <Explosion>k__BackingField; //Field offset: 0x48

	public private Event Broken
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event Detected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> Explosion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event Hacked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector3 MarkerPosOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public CameraViewDescriptions() { }

	[CompilerGenerated]
	public Event get_Broken() { }

	[CompilerGenerated]
	public Event get_Detected() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_Explosion() { }

	[CompilerGenerated]
	public Event get_Hacked() { }

	[CompilerGenerated]
	public Vector3 get_MarkerPosOffset() { }

	[CompilerGenerated]
	private void set_Broken(Event value) { }

	[CompilerGenerated]
	private void set_Detected(Event value) { }

	[CompilerGenerated]
	private void set_Explosion(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_Hacked(Event value) { }

	[CompilerGenerated]
	private void set_MarkerPosOffset(Vector3 value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

