using System;
using System.IO;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200079A RID: 1946
	public class NormalButterflyLeashedCritter : FlyLeashedCritter
	{
		// Token: 0x06003FDD RID: 16349 RVA: 0x00636812 File Offset: 0x00634A12
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			this.variant = (byte)sample.placeStyle;
		}

		// Token: 0x06003FDE RID: 16350 RVA: 0x00636828 File Offset: 0x00634A28
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			LeashedCritter._dummy.ai[2] = (float)this.variant;
		}

		// Token: 0x06003FDF RID: 16351 RVA: 0x00636843 File Offset: 0x00634A43
		public override void NetSend(BinaryWriter writer, bool full)
		{
			base.NetSend(writer, full);
			if (full)
			{
				writer.Write(this.variant);
			}
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x0063685C File Offset: 0x00634A5C
		public override void NetReceive(BinaryReader reader, bool full)
		{
			base.NetReceive(reader, full);
			if (full)
			{
				this.variant = reader.ReadByte();
			}
		}

		// Token: 0x04006D2B RID: 27947
		public new static NormalButterflyLeashedCritter Prototype = new NormalButterflyLeashedCritter();

		// Token: 0x04006D2C RID: 27948
		protected byte variant;
	}
}
