namespace Framework.ENetCS.Interop;

public static class Native
{
	[Nullable(1)]
	private const string LIB = "enet"; //Field offset: 0x0
	public const int ENET_PROTOCOL_MINIMUM_CHANNEL_COUNT = 1; //Field offset: 0x0
	public const int ENET_PROTOCOL_MAXIMUM_CHANNEL_COUNT = 255; //Field offset: 0x0
	public const int ENET_PROTOCOL_MAXIMUM_PEER_ID = 4095; //Field offset: 0x0
	public const uint ENET_VERSION = 66322; //Field offset: 0x0

	public static int enet_address_get_host_ip(ref ENetAddress address, Byte* hostIp, UIntPtr ipLength) { }

	[NullableContext(1)]
	public static void enet_address_set_host_ip_v4(ref ENetAddress address, Byte[] ip) { }

	[NullableContext(1)]
	public static void enet_address_set_host_ip_v6(ref ENetAddress address, Byte[] ip) { }

	public static void enet_deinitialize() { }

	public static int enet_host_check_events(ENetHost* host, out ENetEvent event) { }

	public static void enet_host_checksum(ENetHost* host, int enabled) { }

	public static void enet_host_compress(ENetHost* host, ENetCompressor* compressor) { }

	public static int enet_host_compress_with_range_coder(ENetHost* host) { }

	public static ENetPeer* enet_host_connect(ENetHost* host, ref ENetAddress address, byte channelCount, uint data) { }

	public static ENetHost* enet_host_create_v4(ENetAddress* address, UIntPtr peerLimit, UIntPtr channelLimit, uint incomingBandwidth, uint outgoingBandwidth, int receiveBufferSize, int sendBufferSize) { }

	public static ENetHost* enet_host_create_v6(ENetAddress* address, UIntPtr peerLimit, UIntPtr channelLimit, uint incomingBandwidth, uint outgoingBandwidth, int receiveBufferSize, int sendBufferSize) { }

	public static void enet_host_destroy(ENetHost* host) { }

	public static UIntPtr enet_host_get_connected_peers(ENetHost* host) { }

	public static int enet_host_get_last_socket_error(ENetHost* host) { }

	public static uint enet_host_get_mtu(ENetHost* host) { }

	public static uint enet_host_get_service_time(ENetHost* host) { }

	public static uint enet_host_get_total_queued(ENetHost* host) { }

	public static uint enet_host_get_total_received_data(ENetHost* host) { }

	public static uint enet_host_get_total_received_packets(ENetHost* host) { }

	public static uint enet_host_get_total_sent_data(ENetHost* host) { }

	public static uint enet_host_get_total_sent_packets(ENetHost* host) { }

	public static void enet_host_reset_total_received_data(ENetHost* host) { }

	public static void enet_host_reset_total_received_packets(ENetHost* host) { }

	public static void enet_host_reset_total_sent_data(ENetHost* host) { }

	public static void enet_host_reset_total_sent_packets(ENetHost* host) { }

	public static int enet_host_service(ENetHost* host, ENetEvent* event, uint timeout) { }

	public static int enet_initialize_with_callbacks(uint version, ref ENetCallbacks inits) { }

	public static ENetPacket* enet_packet_create(Void* data, UIntPtr dataLength, PacketFlags flags) { }

	public static void enet_packet_destroy(ENetPacket* packet) { }

	public static void enet_peer_disconnect(ENetPeer* peer, uint data) { }

	public static void enet_peer_disconnect_later(ENetPeer* peer, uint data) { }

	public static void enet_peer_disconnect_now(ENetPeer* peer, uint data) { }

	public static void enet_peer_ping_interval(ENetPeer* peer, uint pingInterval) { }

	public static int enet_peer_send(ENetPeer* peer, byte channelId, ENetPacket* packet) { }

	public static void enet_peer_throttle_configure(ENetPeer* peer, uint interval, uint acceleration, uint deceleration) { }

	public static void enet_peer_timeout(ENetPeer* peer, uint timeoutLimit, uint timeoutMinimum, uint timeoutMaximum) { }

}

