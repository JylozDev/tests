namespace Tripolygon.UModelerX.Runtime;

public class ShaderChannelEntry
{
	public string channelName; //Field offset: 0x10
	public string shaderProperty; //Field offset: 0x18
	public ChannelMask mask; //Field offset: 0x20
	public ChannelFormat format; //Field offset: 0x24
	public string scalarProperty; //Field offset: 0x28
	public bool invertValue; //Field offset: 0x30

	public ShaderChannelEntry(string channelName, string shaderProperty, ChannelMask mask, ChannelFormat format = 10, string scalarProperty = null, bool invertValue = false) { }

}

