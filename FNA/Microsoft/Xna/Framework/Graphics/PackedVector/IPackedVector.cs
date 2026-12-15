using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000EB RID: 235
	public interface IPackedVector
	{
		// Token: 0x06001635 RID: 5685
		void PackFromVector4(Vector4 vector);

		// Token: 0x06001636 RID: 5686
		Vector4 ToVector4();
	}
}
