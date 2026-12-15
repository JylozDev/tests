namespace Models.Replication;

public static class ReplicationUtil
{
	public const float Epsilon = 1E-05; //Field offset: 0x0
	public static readonly long MinTs; //Field offset: 0x0
	public const long MaxTickIndex = 536870911; //Field offset: 0x0
	public const int MaxInputsCount = 15; //Field offset: 0x0
	public const int MaxEntitiesCount = 255; //Field offset: 0x0
	public const int MinEntityIndex = -1; //Field offset: 0x0
	public const int MaxEntityIndex = 1048574; //Field offset: 0x0
	public const int MinInputBufferTime = -512; //Field offset: 0x0
	public const int MaxInputBufferTime = 511; //Field offset: 0x0
	public const int MaxEntityBytesLength = 1023; //Field offset: 0x0
	public const int MaxDamageHits = 18; //Field offset: 0x0
	public const byte BattleNetworkPacketTypeMinValue = 0; //Field offset: 0x0
	public const int MaxLastCreatedRealmsCount = 5; //Field offset: 0x0
	public static readonly long MaxTs; //Field offset: 0x8
	public static readonly byte BattleNetworkPacketTypeMaxValue; //Field offset: 0x10
	public static readonly byte RealmInfoSourceMaxValue; //Field offset: 0x11

	public static ReplicationGridLayer LootReplicationGridLayer
	{
		 get { } //Length: 3
	}

	public static int MaxInventoryTakeCommandsCount
	{
		 get { } //Length: 195
	}

	public static int MaxMailClaimItemAttachmentCommandsCount
	{
		 get { } //Length: 441
	}

	private static ReplicationUtil() { }

	public static ReplicationGridLayer get_LootReplicationGridLayer() { }

	public static int get_MaxInventoryTakeCommandsCount() { }

	public static int get_MaxMailClaimItemAttachmentCommandsCount() { }

}

