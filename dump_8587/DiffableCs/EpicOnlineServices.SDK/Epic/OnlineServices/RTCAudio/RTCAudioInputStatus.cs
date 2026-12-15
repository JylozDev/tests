namespace Epic.OnlineServices.RTCAudio;

public enum RTCAudioInputStatus : int
{
	Idle = 0,
	Recording = 1,
	RecordingSilent = 2,
	RecordingDisconnected = 3,
	Failed = 4,
}

