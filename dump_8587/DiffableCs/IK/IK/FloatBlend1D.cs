namespace IK;

public class FloatBlend1D : Blend1D<Single>
{

	public FloatBlend1D() { }

	protected virtual float Multiply(float data, float multiplier) { }

	protected virtual float Sum(float x, float y) { }

}

