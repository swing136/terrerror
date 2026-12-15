using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000128 RID: 296
	internal class RectangleReader : ContentTypeReader<Rectangle>
	{
		// Token: 0x06001764 RID: 5988 RVA: 0x0003A7F0 File Offset: 0x000389F0
		internal RectangleReader()
		{
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x0003A7F8 File Offset: 0x000389F8
		protected internal override Rectangle Read(ContentReader input, Rectangle existingInstance)
		{
			int x = input.ReadInt32();
			int y = input.ReadInt32();
			int width = input.ReadInt32();
			int height = input.ReadInt32();
			return new Rectangle(x, y, width, height);
		}
	}
}
