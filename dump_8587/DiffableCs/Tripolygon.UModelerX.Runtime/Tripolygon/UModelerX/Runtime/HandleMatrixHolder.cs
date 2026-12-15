namespace Tripolygon.UModelerX.Runtime;

public class HandleMatrixHolder : IDisposable
{
	private IHandles handles; //Field offset: 0x10
	private Matrix4x4 matrix; //Field offset: 0x18

	public HandleMatrixHolder(IHandles inHandles) { }

	public HandleMatrixHolder(IHandles inHandles, Matrix4x4 pushMatrix) { }

	public override void Dispose() { }

}

