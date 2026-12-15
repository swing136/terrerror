using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000137 RID: 311
	internal class UInt32Reader : ContentTypeReader<uint>
	{
		// Token: 0x06001789 RID: 6025 RVA: 0x0003B4D8 File Offset: 0x000396D8
		internal UInt32Reader()
		{
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0003B4E0 File Offset: 0x000396E0
		protected internal override uint Read(ContentReader input, uint existingInstance)
		{
			return input.ReadUInt32();
		}
	}
}
