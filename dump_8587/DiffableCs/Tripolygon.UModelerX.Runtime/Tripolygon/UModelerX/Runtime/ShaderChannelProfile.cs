namespace Tripolygon.UModelerX.Runtime;

public class ShaderChannelProfile
{
	public static readonly ShaderChannelProfile StandardURP; //Field offset: 0x0
	public static readonly ShaderChannelProfile HDRP; //Field offset: 0x8
	public static readonly ShaderChannelProfile GltfShaderGraph; //Field offset: 0x10
	public string profileName; //Field offset: 0x10
	public ShaderChannelEntry[] entries; //Field offset: 0x18

	private static ShaderChannelProfile() { }

	public ShaderChannelProfile(string name, ShaderChannelEntry[] entries) { }

	public static ShaderChannelProfile DetectProfile(Material material) { }

}

