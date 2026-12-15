using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000126 RID: 294
	internal class QuaternionReader : ContentTypeReader<Quaternion>
	{
		// Token: 0x06001760 RID: 5984 RVA: 0x0003A7B8 File Offset: 0x000389B8
		internal QuaternionReader()
		{
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x0003A7C0 File Offset: 0x000389C0
		protected internal override Quaternion Read(ContentReader input, Quaternion existingInstance)
		{
			return input.ReadQuaternion();
		}
	}
}
