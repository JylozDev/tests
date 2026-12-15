namespace Epic.OnlineServices.RTC;

[Flags]
public enum JoinRoomFlags : uint
{
	None = 0,
	EnableEcho = 1,
	EnableDatachannel = 4,
	ReservedVoiceFeature = 8,
	ReservedVoiceFeature2 = 16,
}

