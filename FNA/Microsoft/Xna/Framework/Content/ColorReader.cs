using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000110 RID: 272
	internal class ColorReader : ContentTypeReader<Color>
	{
		// Token: 0x0600172D RID: 5933 RVA: 0x00039B60 File Offset: 0x00037D60
		internal ColorReader()
		{
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00039B68 File Offset: 0x00037D68
		protected internal override Color Read(ContentReader input, Color existingInstance)
		{
			int r = (int)input.ReadByte();
			byte g = input.ReadByte();
			byte b = input.ReadByte();
			byte alpha = input.ReadByte();
			return new Color(r, (int)g, (int)b, (int)alpha);
		}
	}
}
