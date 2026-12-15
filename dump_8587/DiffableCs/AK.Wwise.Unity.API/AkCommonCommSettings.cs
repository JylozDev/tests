//Type is in global namespace

public class AkCommonCommSettings
{
	public static ushort DefaultDiscoveryBroadcastPort; //Field offset: 0x0
	[Tooltip("Size of the communication pool.")]
	public uint m_PoolSize; //Field offset: 0x10
	[Tooltip("The port where the authoring application broadcasts \"Game Discovery\" requests to discover games running on the network. Default value: 24024. (Cannot be set to 0)")]
	public ushort m_DiscoveryBroadcastPort; //Field offset: 0x14
	[Tooltip("The \"command\" channel port. Set to 0 to request a dynamic/ephemeral port.")]
	public ushort m_CommandPort; //Field offset: 0x16
	[Tooltip("The \"notification\" channel port. Set to 0 to request a dynamic/ephemeral port.")]
	public ushort m_NotificationPort; //Field offset: 0x18
	[Tooltip("Indicates whether or not to initialize the communication system. Some consoles have critical requirements for initialization of their communications system. Set to false only if your game already uses sockets before sound engine initialization.")]
	public bool m_InitializeSystemComms; //Field offset: 0x1A
	[Tooltip("The name used to identify this game within the authoring application. Leave empty to use \"UnityEngine.Application.productName\".")]
	public string m_NetworkName; //Field offset: 0x20
	[Tooltip("HTCS communication can only be used with a Nintendo Switch Development Build")]
	public AkCommSystem m_commSystem; //Field offset: 0x28

	private static AkCommonCommSettings() { }

	public AkCommonCommSettings() { }

	public override void CopyTo(AkCommunicationSettings settings) { }

	public override void Validate() { }

}

