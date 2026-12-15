namespace Framework.ENetCS.Managed;

[Flags]
public enum PacketFlags : uint
{
	None = 0,
	Reliable = 1,
	Unsequenced = 2,
	UnreliableFragmented = 8,
}

