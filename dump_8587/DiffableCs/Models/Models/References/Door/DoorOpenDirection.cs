namespace Models.References.Door;

[BinarySerializable]
[Flags]
public enum DoorOpenDirection : byte
{
	OnlyForward = 1,
	OnlyBackward = 2,
	BothSides = 3,
}

