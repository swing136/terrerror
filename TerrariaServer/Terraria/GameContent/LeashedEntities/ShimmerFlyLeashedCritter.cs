using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200079E RID: 1950
	public class ShimmerFlyLeashedCritter : FlyLeashedCritter
	{
		// Token: 0x06003FF1 RID: 16369 RVA: 0x00636DDA File Offset: 0x00634FDA
		protected override void SetDefaults(Item sample)
		{
			base.SetDefaults(sample);
			if (Main.netMode == 0)
			{
				this.oldPositions = LeashedCritter._dummy.oldPos;
			}
			this.oldPositionsLength = (byte)LeashedCritter._dummy.oldPos.Length;
		}

		// Token: 0x06003FF2 RID: 16370 RVA: 0x00636E0D File Offset: 0x0063500D
		public override void NetSend(BinaryWriter writer, bool full)
		{
			base.NetSend(writer, full);
			if (full)
			{
				writer.Write(this.oldPositionsLength);
			}
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x00636E26 File Offset: 0x00635026
		public override void NetReceive(BinaryReader reader, bool full)
		{
			base.NetReceive(reader, full);
			if (full)
			{
				this.oldPositionsLength = reader.ReadByte();
				this.oldPositions = new Vector2[(int)this.oldPositionsLength];
			}
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x00636E50 File Offset: 0x00635050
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

		// Token: 0x06003FF5 RID: 16373 RVA: 0x00636EB8 File Offset: 0x006350B8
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

		// Token: 0x04006D34 RID: 27956
		public new static ShimmerFlyLeashedCritter Prototype = new ShimmerFlyLeashedCritter();

		// Token: 0x04006D35 RID: 27957
		private byte oldPositionsLength;

		// Token: 0x04006D36 RID: 27958
		private Vector2[] oldPositions;
	}
}
