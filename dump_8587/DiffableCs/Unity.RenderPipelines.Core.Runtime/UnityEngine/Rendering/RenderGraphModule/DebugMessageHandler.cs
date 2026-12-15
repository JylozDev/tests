namespace UnityEngine.Rendering.RenderGraphModule;

internal class DebugMessageHandler : ScriptableObject
{
	internal class AnalyticsPayload : IPayload
	{
		public GraphicsDeviceType graphicsDeviceType; //Field offset: 0x18
		public DeviceType deviceType; //Field offset: 0x1C
		public string deviceModel; //Field offset: 0x20
		public string gpuVendor; //Field offset: 0x28
		public string gpuName; //Field offset: 0x30

		public AnalyticsPayload() { }

	}

	internal class DebugDataPayload : IPayload
	{
		public string graphName; //Field offset: 0x18
		public EntityId executionId; //Field offset: 0x20
		public DebugData debugData; //Field offset: 0x28

		public DebugDataPayload() { }

	}

	internal abstract class IPayload
	{
		public int version; //Field offset: 0x10

		public bool isCompatible
		{
			 get { } //Length: 8
		}

		protected IPayload() { }

		public bool get_isCompatible() { }

	}

	internal enum MessageType : byte
	{
		Activate = 0,
		DebugData = 1,
		AnalyticsData = 2,
	}

	internal const int k_Version = 1; //Field offset: 0x0
	private static readonly Guid s_EditorToPlayerGuid; //Field offset: 0x0
	private static readonly Guid s_PlayerToEditorGuid; //Field offset: 0x10
	private Action<MessageType, IPayload> m_UserCallback; //Field offset: 0x18

	private static DebugMessageHandler() { }

	public DebugMessageHandler() { }

	internal static ValueTuple<MessageType, IPayload> DeserializeMessage(Byte[] data) { }

	private void InternalCallback(MessageEventArgs msg) { }

	public void Register(Action<MessageType, IPayload> callback) { }

	public void Send(MessageType messageType, IPayload payload = null) { }

	internal static Byte[] SerializeMessage(MessageType type, IPayload payload = null) { }

	public void UnregisterAll() { }

}

