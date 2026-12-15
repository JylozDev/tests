namespace UnityEngine.SceneManagement;

[NativeClass("UnitySceneHandle")]
[NativeHeader("Runtime/SceneManager/UnitySceneHandle.h")]
[UsedByNativeCode]
public struct SceneHandle : IEquatable<SceneHandle>
{
	internal EntityId m_Value; //Field offset: 0x0

	public virtual bool Equals(object obj) { }

	public override bool Equals(SceneHandle other) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SceneHandle left, SceneHandle right) { }

	public virtual string ToString() { }

}

