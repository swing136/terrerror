using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200013B RID: 315
	internal class Vector4Reader : ContentTypeReader<Vector4>
	{
		// Token: 0x06001791 RID: 6033 RVA: 0x0003B518 File Offset: 0x00039718
		internal Vector4Reader()
		{
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x0003B520 File Offset: 0x00039720
		protected internal override Vector4 Read(ContentReader input, Vector4 existingInstance)
		{
			return input.ReadVector4();
		}
	}
}
