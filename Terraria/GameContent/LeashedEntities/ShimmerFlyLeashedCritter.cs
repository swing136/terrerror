using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200091F RID: 2335
	public class ShimmerFlyLeashedCritter : FlyLeashedCritter
	{
		// Token: 0x06004844 RID: 18500 RVA: 0x00690162 File Offset: 0x0068E362
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			if (Main.netMode == 0)
			{
				this.oldPositions = LeashedCritter._dummy.oldPos;
			}
			this.oldPositionsLength = (byte)LeashedCritter._dummy.oldPos.Length;
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x00690195 File Offset: 0x0068E395
		public override void NetSend(BinaryWriter writer, bool full)
		{
			base.NetSend(writer, full);
			if (full)
			{
				writer.Write(this.oldPositionsLength);
			}
		}

		// Token: 0x06004846 RID: 18502 RVA: 0x006901AE File Offset: 0x0068E3AE
		public override void NetReceive(BinaryReader reader, bool full)
		{
			base.NetReceive(reader, full);
			if (full)
			{
				this.oldPositionsLength = reader.ReadByte();
				this.oldPositions = new Vector2[(int)this.oldPositionsLength];
			}
		}

		// Token: 0x06004847 RID: 18503 RVA: 0x006901D8 File Offset: 0x0068E3D8
		protected override void VisualEffects()
		{
			base.VisualEffects();
			if (this.oldPositions == null)
			{
				return;
			}
			for (int i = this.oldPositions.Length - 1; i > 0; i--)
			{
				this.oldPositions[i] = this.oldPositions[i - 1];
			}
			this.oldPositions[0] = this.position + this.netOffset;
		}

		// Token: 0x06004848 RID: 18504 RVA: 0x00690240 File Offset: 0x0068E440
		public override void Draw()
		{
			Vector2[] oldPos = LeashedCritter._dummy.oldPos;
			LeashedCritter._dummy.oldPos = this.oldPositions;
			Main.instance.LoadNPC(this.npcType);
			int num = 4;
			this.frame = new Rectangle(this.frame.X, this.frame.Y, TextureAssets.Npc[this.npcType].Width() / num, TextureAssets.Npc[this.npcType].Height() / Main.npcFrameCount[this.npcType]);
			base.Draw();
			LeashedCritter._dummy.oldPos = oldPos;
		}

		// Token: 0x040071C8 RID: 29128
		public new static ShimmerFlyLeashedCritter Prototype = new ShimmerFlyLeashedCritter();

		// Token: 0x040071C9 RID: 29129
		private byte oldPositionsLength;

		// Token: 0x040071CA RID: 29130
		private Vector2[] oldPositions;
	}
}
