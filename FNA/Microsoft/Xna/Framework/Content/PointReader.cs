using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000125 RID: 293
	internal class PointReader : ContentTypeReader<Point>
	{
		// Token: 0x0600175E RID: 5982 RVA: 0x0003A78D File Offset: 0x0003898D
		internal PointReader()
		{
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x0003A798 File Offset: 0x00038998
		protected internal override Point Read(ContentReader input, Point existingInstance)
		{
			int x = input.ReadInt32();
			int y = input.ReadInt32();
			return new Point(x, y);
		}
	}
}
