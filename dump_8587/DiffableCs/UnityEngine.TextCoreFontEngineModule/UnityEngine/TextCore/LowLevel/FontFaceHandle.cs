namespace UnityEngine.TextCore.LowLevel;

[UsedByNativeCode]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
internal struct FontFaceHandle : IEquatable<FontFaceHandle>
{
	internal long fontInstanceID; //Field offset: 0x0
	internal int faceIndex; //Field offset: 0x8
	internal int pointSize; //Field offset: 0xC

	public override bool Equals(FontFaceHandle other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

}

