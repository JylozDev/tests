namespace UnityEngine;

[StaticAccessor("GetAudioManager()", StaticAccessorType::Dot (0))]
public sealed class Microphone
{

	public static String[] devices
	{
		[NativeName("GetRecordDevices")]
		 get { } //Length: 42
	}

	[NativeName("GetRecordDevices")]
	public static String[] get_devices() { }

}

