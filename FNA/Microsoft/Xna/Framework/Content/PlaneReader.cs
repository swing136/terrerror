using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000124 RID: 292
	internal class PlaneReader : ContentTypeReader<Plane>
	{
		// Token: 0x0600175C RID: 5980 RVA: 0x0003A768 File Offset: 0x00038968
		internal PlaneReader()
		{
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0003A770 File Offset: 0x00038970
		protected internal override Plane Read(ContentReader input, Plane existingInstance)
		{
			existingInstance.Normal = input.ReadVector3();
			existingInstance.D = input.ReadSingle();
			return existingInstance;
		}
	}
}
