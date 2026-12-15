namespace Game;

[CreateAssetMenu(fileName = "CanvasScalerViewDescription", menuName = "ScriptableObjects/ViewDescription/CanvasScalerViewDescription")]
public class CanvasScalerViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	private class DeviceCanvasScaler : ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _title; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private DeviceId <DeviceId>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <ReferenceResolution>k__BackingField; //Field offset: 0x1C

		public private DeviceId DeviceId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private Vector2 ReferenceResolution
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public DeviceCanvasScaler() { }

		[CompilerGenerated]
		public DeviceId get_DeviceId() { }

		[CompilerGenerated]
		public Vector2 get_ReferenceResolution() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_DeviceId(DeviceId value) { }

		[CompilerGenerated]
		private void set_ReferenceResolution(Vector2 value) { }

	}

	[SerializeField]
	private DeviceCanvasScaler[] _deviceCanvasScalers; //Field offset: 0x18
	private readonly Dictionary<DeviceId, Vector2> _referenceResolutions; //Field offset: 0x20

	public CanvasScalerViewDescription() { }

	public Vector2 GetReferenceResolution(DeviceId deviceId) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

