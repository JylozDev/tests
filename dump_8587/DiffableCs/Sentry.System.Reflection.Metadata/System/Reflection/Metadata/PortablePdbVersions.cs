namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal static class PortablePdbVersions
{
	internal const string DefaultMetadataVersion = "PDB v1.0"; //Field offset: 0x0
	internal const ushort DefaultFormatVersion = 256; //Field offset: 0x0
	internal const ushort MinFormatVersion = 256; //Field offset: 0x0
	internal const ushort MinEmbeddedVersion = 256; //Field offset: 0x0
	internal const ushort DefaultEmbeddedVersion = 256; //Field offset: 0x0
	internal const ushort MinUnsupportedEmbeddedVersion = 512; //Field offset: 0x0
	internal const uint DebugDirectoryEmbeddedSignature = 1111773261; //Field offset: 0x0
	internal const ushort PortableCodeViewVersionMagic = 20557; //Field offset: 0x0

	internal static uint DebugDirectoryEmbeddedVersion(ushort portablePdbVersion) { }

	internal static uint DebugDirectoryEntryVersion(ushort portablePdbVersion) { }

	internal static string Format(ushort version) { }

}

