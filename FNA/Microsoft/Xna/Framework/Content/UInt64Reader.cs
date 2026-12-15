using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000138 RID: 312
	internal class UInt64Reader : ContentTypeReader<ulong>
	{
		// Token: 0x0600178B RID: 6027 RVA: 0x0003B4E8 File Offset: 0x000396E8
		internal UInt64Reader()
		{
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x0003B4F0 File Offset: 0x000396F0
		protected internal override ulong Read(ContentReader input, ulong existingInstance)
		{
			return input.ReadUInt64();
		}
	}
}
