using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000112 RID: 274
	internal class DateTimeReader : ContentTypeReader<DateTime>
	{
		// Token: 0x06001731 RID: 5937 RVA: 0x00039C24 File Offset: 0x00037E24
		internal DateTimeReader()
		{
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x00039C2C File Offset: 0x00037E2C
		protected internal override DateTime Read(ContentReader input, DateTime existingInstance)
		{
			ulong num = input.ReadUInt64();
			ulong num2 = 13835058055282163712UL;
			long ticks = (long)(num & ~(long)num2);
			DateTimeKind kind = (DateTimeKind)(num >> 62 & 3UL);
			return new DateTime(ticks, kind);
		}
	}
}
