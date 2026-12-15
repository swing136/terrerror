using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200013A RID: 314
	internal class Vector3Reader : ContentTypeReader<Vector3>
	{
		// Token: 0x0600178F RID: 6031 RVA: 0x0003B508 File Offset: 0x00039708
		internal Vector3Reader()
		{
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x0003B510 File Offset: 0x00039710
		protected internal override Vector3 Read(ContentReader input, Vector3 existingInstance)
		{
			return input.ReadVector3();
		}
	}
}
