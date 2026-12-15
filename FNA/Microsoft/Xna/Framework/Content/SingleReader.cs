using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200012B RID: 299
	internal class SingleReader : ContentTypeReader<float>
	{
		// Token: 0x0600176D RID: 5997 RVA: 0x0003AC6B File Offset: 0x00038E6B
		internal SingleReader()
		{
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0003AC73 File Offset: 0x00038E73
		protected internal override float Read(ContentReader input, float existingInstance)
		{
			return input.ReadSingle();
		}
	}
}
