namespace UnityEngine.Splines;

public struct SplineComputeBufferScope : IDisposable
{
	private T m_Spline; //Field offset: 0x0
	private int m_KnotCount; //Field offset: 0x0
	private ComputeBuffer m_CurveBuffer; //Field offset: 0x0
	private ComputeBuffer m_LengthBuffer; //Field offset: 0x0
	private ComputeShader m_Shader; //Field offset: 0x0
	private string m_Info; //Field offset: 0x0
	private string m_Curves; //Field offset: 0x0
	private string m_CurveLengths; //Field offset: 0x0
	private int m_Kernel; //Field offset: 0x0

	public ComputeBuffer CurveLengths
	{
		 get { } //Length: 69
	}

	public ComputeBuffer Curves
	{
		 get { } //Length: 69
	}

	public Vector4 Info
	{
		 get { } //Length: 891
	}

	public SplineComputeBufferScope`1(T spline) { }

	public void Bind(ComputeShader shader, int kernel, string info, string curves, string lengths) { }

	public override void Dispose() { }

	public ComputeBuffer get_CurveLengths() { }

	public ComputeBuffer get_Curves() { }

	public Vector4 get_Info() { }

	public void Upload() { }

}

