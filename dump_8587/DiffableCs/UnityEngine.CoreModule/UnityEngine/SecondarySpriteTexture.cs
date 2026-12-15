namespace UnityEngine;

public struct SecondarySpriteTexture : IEquatable<SecondarySpriteTexture>
{
	public string name; //Field offset: 0x0
	public Texture2D texture; //Field offset: 0x8

	public override bool Equals(SecondarySpriteTexture other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SecondarySpriteTexture lhs, SecondarySpriteTexture rhs) { }

	public static bool op_Inequality(SecondarySpriteTexture lhs, SecondarySpriteTexture rhs) { }

}

