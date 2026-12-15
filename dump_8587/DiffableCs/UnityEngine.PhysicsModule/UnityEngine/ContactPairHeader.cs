namespace UnityEngine;

[IsReadOnly]
[UsedByNativeCode]
public struct ContactPairHeader
{
	internal readonly EntityId m_BodyID; //Field offset: 0x0
	internal readonly EntityId m_OtherBodyID; //Field offset: 0x4
	internal readonly IntPtr m_StartPtr; //Field offset: 0x8
	internal readonly uint m_NbPairs; //Field offset: 0x10
	internal readonly CollisionPairHeaderFlags m_Flags; //Field offset: 0x14
	internal readonly Vector3 m_ThisBodyLinearVelocity; //Field offset: 0x18
	internal readonly Vector3 m_ThisBodyAngularVelocity; //Field offset: 0x24
	internal readonly Vector3 m_OtherBodyLinearVelocity; //Field offset: 0x30
	internal readonly Vector3 m_OtherBodyAngularVelocity; //Field offset: 0x3C

	public Component body
	{
		 get { } //Length: 74
	}

	public Vector3 bodyLinearVelocity
	{
		 get { } //Length: 19
	}

	internal bool hasRemovedBody
	{
		internal get { } //Length: 20
	}

	public Component otherBody
	{
		 get { } //Length: 75
	}

	public Vector3 otherBodyLinearVelocity
	{
		 get { } //Length: 19
	}

	public Component get_body() { }

	public Vector3 get_bodyLinearVelocity() { }

	internal bool get_hasRemovedBody() { }

	public Component get_otherBody() { }

	public Vector3 get_otherBodyLinearVelocity() { }

	public ContactPair GetContactPair(int index) { }

	internal ContactPair* GetContactPair_Internal(int index) { }

}

