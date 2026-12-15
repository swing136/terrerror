using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000139 RID: 313
	internal class Vector2Reader : ContentTypeReader<Vector2>
	{
		// Token: 0x0600178D RID: 6029 RVA: 0x0003B4F8 File Offset: 0x000396F8
		internal Vector2Reader()
		{
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x0003B500 File Offset: 0x00039700
		protected internal override Vector2 Read(ContentReader input, Vector2 existingInstance)
		{
			return input.ReadVector2();
		}
	}
}
