//Type is in global namespace

public class AkChannelConfig : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint eConfigType
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uChannelMask
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uFullCfg
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uNumChannels
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkChannelConfig(IntPtr cPtr, bool cMemoryOwn) { }

	public AkChannelConfig(uint in_uNumChannels, uint in_uChannelMask) { }

	public AkChannelConfig(AkChannelConfig rCopy) { }

	public AkChannelConfig() { }

	public static AkChannelConfig Ambisonic(uint in_uNumChannels) { }

	public static AkChannelConfig Anonymous(uint in_uNumChannels) { }

	public void Clear() { }

	public void Deserialize(uint in_uChannelConfig) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	public uint get_eConfigType() { }

	public uint get_uChannelMask() { }

	public uint get_uFullCfg() { }

	public uint get_uNumChannels() { }

	internal static IntPtr getCPtr(AkChannelConfig obj) { }

	public bool IsValid() { }

	public static AkChannelConfig Object() { }

	public AkChannelConfig RemoveCenter() { }

	public AkChannelConfig RemoveLFE() { }

	public uint Serialize() { }

	public void set_eConfigType(uint value) { }

	public void set_uChannelMask(uint value) { }

	public void set_uFullCfg(uint value) { }

	public void set_uNumChannels(uint value) { }

	public void SetAmbisonic(uint in_uNumChannels) { }

	public void SetAnonymous(uint in_uNumChannels) { }

	internal override void setCPtr(IntPtr cPtr) { }

	public void SetObject() { }

	public void SetSameAsMainMix() { }

	public void SetSameAsPassthrough() { }

	public void SetStandard(uint in_uChannelMask) { }

	public void SetStandardOrAnonymous(uint in_uNumChannels, uint in_uChannelMask) { }

	public static AkChannelConfig Standard(uint in_uChannelMask) { }

}

