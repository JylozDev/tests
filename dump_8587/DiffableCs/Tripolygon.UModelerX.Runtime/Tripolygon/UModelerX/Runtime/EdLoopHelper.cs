namespace Tripolygon.UModelerX.Runtime;

public struct EdLoopHelper
{
	public EdMesh edMesh; //Field offset: 0x0
	public int loopID; //Field offset: 0x8

	public int EdgeID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public int FaceHoleID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public int FaceID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public bool IsAlive
	{
		 get { } //Length: 81
	}

	public int LoopNextID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public int LoopPrevID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public int RadialNextID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public int RadialPrevID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	[Obsolete("멀티UV 이전 코드")]
	public Vector2 UV
	{
		 get { } //Length: 69
	}

	[Obsolete("멀티UV 이전 코드")]
	public int UVID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public Color VertexColor
	{
		 get { } //Length: 94
	}

	public int VertexID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public Vector3 VertexPos
	{
		 get { } //Length: 112
	}

	public EdLoopHelper(EdMesh inEdMesh, int inLoopID) { }

	public void BuildRadialCycle(int inEdgeID) { }

	public int get_EdgeID() { }

	public int get_FaceHoleID() { }

	public int get_FaceID() { }

	public bool get_IsAlive() { }

	public int get_LoopNextID() { }

	public int get_LoopPrevID() { }

	public int get_RadialNextID() { }

	public int get_RadialPrevID() { }

	public Vector2 get_UV() { }

	public int get_UVID() { }

	public Color get_VertexColor() { }

	public int get_VertexID() { }

	public Vector3 get_VertexPos() { }

	public Vector3 GetDirection() { }

	public EdMesh GetEdMesh() { }

	public int GetID() { }

	public EdLoop GetLoop() { }

	public int GetNextLoopEdgeID() { }

	public Vector2 GetNextLoopUV(int uvChannel) { }

	public int GetNextLoopUVID(int uvChannel) { }

	public int GetNextLoopVertexID() { }

	public Vector3 GetNextLoopVertexPos() { }

	public Vector2 GetNextUV(int uvChannel) { }

	public int GetPrevLoopEdgeID() { }

	[Obsolete("멀티UV 이전 코드")]
	public Vector2 GetPrevLoopUV() { }

	public Vector2 GetPrevLoopUV(int uvChannel) { }

	public int GetPrevLoopUVID(int uvChannel) { }

	[Obsolete("멀티UV 이전 코드")]
	public int GetPrevLoopUVID() { }

	public int GetPrevLoopVertexID() { }

	public Vector3 GetPrevLoopVertexPos() { }

	public Vector2 GetPrevUV(int uvChannel) { }

	internal bool GetUnwrappedChannel(int uvChannel) { }

	public Vector2 GetUV(int uvChannel) { }

	public int GetUVID(int uvChannel) { }

	public void Init(EdMesh inEdMesh, int inLoopID) { }

	public bool IsLoopNextStrait() { }

	public bool IsLoopNextStraitUV(int uvChannel) { }

	public bool IsUVSharedLoop(ref EdLoopHelper targetLoop, int uvChannel) { }

	public Vector3 MiddlePos() { }

	public void set_EdgeID(int value) { }

	public void set_FaceHoleID(int value) { }

	public void set_FaceID(int value) { }

	public void set_LoopNextID(int value) { }

	public void set_LoopPrevID(int value) { }

	public void set_RadialNextID(int value) { }

	public void set_RadialPrevID(int value) { }

	public void set_UVID(int value) { }

	public void set_VertexID(int value) { }

	public void SetUVID(int uvID, int uvChannel) { }

	public virtual string ToString() { }

	public void UpdatePosNormalUV() { }

}

