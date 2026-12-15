namespace UnityEngine;

public class Collision
{
	private ContactPairHeader m_Header; //Field offset: 0x10
	private ContactPair m_Pair; //Field offset: 0x58
	private bool m_Flipped; //Field offset: 0x80
	private ContactPoint[] m_LegacyContacts; //Field offset: 0x88

	public Component body
	{
		 get { } //Length: 118
	}

	public Collider collider
	{
		 get { } //Length: 41
	}

	internal bool Flipped
	{
		internal set { } //Length: 7
	}

	public GameObject gameObject
	{
		 get { } //Length: 178
	}

	public Vector3 relativeVelocity
	{
		 get { } //Length: 107
	}

	public Collision() { }

	internal Collision(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	public Component get_body() { }

	public Collider get_collider() { }

	public GameObject get_gameObject() { }

	public Vector3 get_relativeVelocity() { }

	internal void Reuse(in ContactPairHeader header, in ContactPair pair) { }

	internal void set_Flipped(bool value) { }

}

