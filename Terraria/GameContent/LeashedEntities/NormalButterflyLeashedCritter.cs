using System;
using System.IO;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200091B RID: 2331
	public class NormalButterflyLeashedCritter : FlyLeashedCritter
	{
		// Token: 0x06004830 RID: 18480 RVA: 0x0068FB9A File Offset: 0x0068DD9A
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			this.variant = (byte)sample.placeStyle;
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x0068FBB0 File Offset: 0x0068DDB0
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			LeashedCritter._dummy.ai[2] = (float)this.variant;
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x0068FBCB File Offset: 0x0068DDCB
		public override void NetSend(BinaryWriter writer, bool full)
		{
			base.NetSend(writer, full);
			if (full)
			{
				writer.Write(this.variant);
			}
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x0068FBE4 File Offset: 0x0068DDE4
		public override void NetReceive(BinaryReader reader, bool full)
		{
			base.NetReceive(reader, full);
			if (full)
			{
				this.variant = reader.ReadByte();
			}
		}

		// Token: 0x040071BF RID: 29119
		public new static NormalButterflyLeashedCritter Prototype = new NormalButterflyLeashedCritter();

		// Token: 0x040071C0 RID: 29120
		protected byte variant;
	}
}
