using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Utilities;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000928 RID: 2344
	public abstract class LeashedCritter : LeashedEntity
	{
		// Token: 0x0600486C RID: 18540 RVA: 0x00690FB3 File Offset: 0x0068F1B3
		public void SetDefaults(int itemType)
		{
			this.SetDefaults(ContentSamples.ItemsByType[itemType]);
		}

		// Token: 0x0600486D RID: 18541 RVA: 0x00690FC8 File Offset: 0x0068F1C8
		protected virtual void SetDefaults(Item sample)
		{
			this.npcType = (int)sample.makeNPC;
			LeashedCritter._dummy.SetDefaults(this.npcType, default(NPCSpawnParams));
			base.Size = LeashedCritter._dummy.Size;
		}

		// Token: 0x0600486E RID: 18542 RVA: 0x0069100C File Offset: 0x0068F20C
		public override void NetSend(BinaryWriter writer, bool full)
		{
			if (full)
			{
				writer.Write7BitEncodedInt(this.npcType);
				writer.WriteVector2(base.Size);
			}
			writer.WritePackedVector2(this.position - base.AnchorPosition.ToWorldCoordinates(8f, 8f));
			writer.Write(this.direction > 0);
			writer.Write(this.rand.state);
			writer.Write(this.WaitTime);
			writer.Write(this.State);
			writer.Write((sbyte)(this.TargetPosition.X - base.AnchorPosition.X));
			writer.Write((sbyte)(this.TargetPosition.Y - base.AnchorPosition.Y));
		}

		// Token: 0x0600486F RID: 18543 RVA: 0x006910D0 File Offset: 0x0068F2D0
		public override void NetReceive(BinaryReader reader, bool full)
		{
			if (full)
			{
				this.npcType = reader.Read7BitEncodedInt();
				base.Size = reader.ReadVector2();
			}
			Vector2 position = this.position;
			this.position = reader.ReadPackedVector2() + base.AnchorPosition.ToWorldCoordinates(8f, 8f);
			this.direction = (reader.ReadBoolean() ? 1 : -1);
			this.rand.state = reader.ReadUInt32();
			this.WaitTime = reader.ReadInt16();
			this.State = reader.ReadByte();
			this.TargetPosition = new Point16((int)(base.AnchorPosition.X + (short)reader.ReadSByte()), (int)(base.AnchorPosition.Y + (short)reader.ReadSByte()));
			if (full)
			{
				this.netOffset = Vector2.Zero;
			}
			else
			{
				this.netOffset += position - this.position;
			}
			if (full)
			{
				this.Update();
			}
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x006911C5 File Offset: 0x0068F3C5
		public override void Spawn(bool newlyAdded)
		{
			base.Center = base.AnchorPosition.ToWorldCoordinates(8f, 8f);
			this.TargetPosition = base.AnchorPosition;
			this.rand = new LCG32Random((uint)Main.rand.Next());
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x00691203 File Offset: 0x0068F403
		public override void Update()
		{
			this.netOffset = this.netOffset.MoveTowards(Vector2.Zero, 2f);
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x00691220 File Offset: 0x0068F420
		protected void Recall()
		{
			bool flag = Main.netMode != 2;
			if (flag)
			{
				this.Recall_CreateDustAtLocation();
			}
			base.Center = base.AnchorPosition.ToWorldCoordinates(8f, 8f) - new Vector2(0f, 16f);
			this.velocity = Vector2.Zero;
			if (flag)
			{
				this.Recall_CreateDustAtLocation();
			}
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x00691284 File Offset: 0x0068F484
		private void Recall_CreateDustAtLocation()
		{
			for (int i = 0; i < 10; i++)
			{
				Dust dust = Dust.NewDustDirect(this.position, this.width, this.height, 15, 0f, 0f, 150, default(Color), 1.1f);
				dust.noLight = (dust.noLightEmittance = true);
			}
		}

		// Token: 0x06004874 RID: 18548 RVA: 0x006912E4 File Offset: 0x0068F4E4
		protected virtual void VisualEffects()
		{
			if (this.npcType >= 0 && NPCID.Sets.IsGoldCritter[this.npcType])
			{
				this.position += this.netOffset;
				Color color = Lighting.GetColor((int)base.Center.X / 16, (int)base.Center.Y / 16);
				if (color.R > 20 || color.B > 20 || color.G > 20)
				{
					int num = (int)color.R;
					if ((int)color.G > num)
					{
						num = (int)color.G;
					}
					if ((int)color.B > num)
					{
						num = (int)color.B;
					}
					num /= 30;
					if (Main.rand.Next(300) < num)
					{
						int num2 = Dust.NewDust(this.position, this.width, this.height, 43, 0f, 0f, 254, new Color(255, 255, 0), 0.5f);
						Main.dust[num2].velocity *= 0f;
					}
				}
				this.position -= this.netOffset;
			}
		}

		// Token: 0x06004875 RID: 18549 RVA: 0x00691424 File Offset: 0x0068F624
		protected virtual void CopyToDummy()
		{
			LeashedCritter._dummy.type = this.npcType;
			LeashedCritter._dummy.Size = base.Size;
			LeashedCritter._dummy.frame = this.frame;
			LeashedCritter._dummy.frameCounter = this.frameCounter;
			LeashedCritter._dummy.position = base.Center + new Vector2(0f, 8f) - new Vector2(base.Size.X / 2f, base.Size.Y);
			LeashedCritter._dummy.velocity = this.velocity;
			LeashedCritter._dummy.direction = this.direction;
			LeashedCritter._dummy.spriteDirection = this.spriteDirection;
			LeashedCritter._dummy.scale = this.scale;
			LeashedCritter._dummy.rotation = 0f;
			LeashedCritter._dummy.alpha = 0;
			LeashedCritter._dummy.wet = false;
			Array.Clear(LeashedCritter._dummy.ai, 0, LeashedCritter._dummy.ai.Length);
			Array.Clear(LeashedCritter._dummy.localAI, 0, LeashedCritter._dummy.localAI.Length);
		}

		// Token: 0x06004876 RID: 18550 RVA: 0x00691558 File Offset: 0x0068F758
		protected void CopyFromDummy()
		{
			this.frame = LeashedCritter._dummy.frame;
			this.frameCounter = LeashedCritter._dummy.frameCounter;
			this.spriteDirection = LeashedCritter._dummy.spriteDirection;
		}

		// Token: 0x06004877 RID: 18551 RVA: 0x0069158C File Offset: 0x0068F78C
		public override void Draw()
		{
			Main.instance.LoadNPC(this.npcType);
			if (this.frame.Width == 0 || this.frame.Height == 0)
			{
				this.frame = new Rectangle(0, 0, TextureAssets.Npc[this.npcType].Width(), TextureAssets.Npc[this.npcType].Height() / Main.npcFrameCount[this.npcType]);
			}
			this.CopyToDummy();
			LeashedCritter._dummy.position += this.netOffset + this.GetDrawOffset();
			Main.instance.DrawNPCDirect(Main.spriteBatch, LeashedCritter._dummy, true, Main.screenPosition);
			if (this.ShouldDrawBubble())
			{
				this.DrawBubble();
			}
		}

		// Token: 0x06004878 RID: 18552 RVA: 0x00691654 File Offset: 0x0068F854
		private bool ShouldDrawBubble()
		{
			if (!this.drawBubble)
			{
				return false;
			}
			Point point = base.Center.ToTileCoordinates();
			Tile tileSafely = Framing.GetTileSafely(point.X, point.Y);
			if (!tileSafely.nactive() || !Main.tileSolid[(int)tileSafely.type] || TileID.Sets.Platforms[(int)tileSafely.type])
			{
				return this.TileRequiresBubble(tileSafely);
			}
			bool flag = tileSafely.halfBrick();
			byte b = tileSafely.slope();
			if (b == 0 && !flag)
			{
				return false;
			}
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			if (flag)
			{
				flag4 = (flag2 = (flag5 = true));
			}
			else
			{
				switch (b)
				{
				case 1:
					flag5 = (flag2 = true);
					break;
				case 2:
					flag4 = (flag2 = true);
					break;
				case 3:
					flag5 = (flag3 = true);
					break;
				case 4:
					flag4 = (flag3 = true);
					break;
				}
			}
			return (flag2 && this.TileRequiresBubble(Framing.GetTileSafely(point.X, point.Y - 1))) || (flag3 && this.TileRequiresBubble(Framing.GetTileSafely(point.X, point.Y + 1))) || (flag4 && this.TileRequiresBubble(Framing.GetTileSafely(point.X - 1, point.Y))) || (flag5 && this.TileRequiresBubble(Framing.GetTileSafely(point.X + 1, point.Y)));
		}

		// Token: 0x06004879 RID: 18553 RVA: 0x006917A4 File Offset: 0x0068F9A4
		private bool TileRequiresBubble(Tile tile)
		{
			byte liquid = tile.liquid;
			return (this.isAquatic && liquid < byte.MaxValue) || (!this.isAquatic && liquid > 0);
		}

		// Token: 0x0600487A RID: 18554 RVA: 0x006917D8 File Offset: 0x0068F9D8
		public virtual Vector2 GetDrawOffset()
		{
			return Vector2.Zero;
		}

		// Token: 0x0600487B RID: 18555 RVA: 0x006917E0 File Offset: 0x0068F9E0
		protected void DrawBubble()
		{
			Main.instance.LoadGore(413);
			Texture2D value = TextureAssets.Gore[413].Value;
			Rectangle rectangle = value.Frame(1, 1, 0, 0, 0, 0);
			Vector2 origin = rectangle.Size() / 2f;
			Vector2 center = LeashedCritter._dummy.Center;
			Point tileCoords = center.ToTileCoordinates();
			int num = 4;
			Vector2 vector = this.frame.Size() * LeashedCritter._dummy.scale / (rectangle.Size() - new Vector2((float)(num * 2)));
			float num2 = Math.Max(1f, Math.Max(vector.X, vector.Y));
			Main.spriteBatch.Draw(value, center - Main.screenPosition, new Rectangle?(rectangle), Lighting.GetColor(tileCoords), 0f, origin, num2, SpriteEffects.None, 0f);
		}

		// Token: 0x040071DE RID: 29150
		protected static NPC _dummy = new NPC();

		// Token: 0x040071DF RID: 29151
		public int anchorStyle;

		// Token: 0x040071E0 RID: 29152
		protected int npcType;

		// Token: 0x040071E1 RID: 29153
		protected int spriteDirection;

		// Token: 0x040071E2 RID: 29154
		protected Rectangle frame;

		// Token: 0x040071E3 RID: 29155
		protected double frameCounter;

		// Token: 0x040071E4 RID: 29156
		protected LCG32Random rand;

		// Token: 0x040071E5 RID: 29157
		protected short WaitTime;

		// Token: 0x040071E6 RID: 29158
		protected byte State;

		// Token: 0x040071E7 RID: 29159
		protected Point16 TargetPosition;

		// Token: 0x040071E8 RID: 29160
		protected Vector2 netOffset;

		// Token: 0x040071E9 RID: 29161
		protected float scale = 1f;

		// Token: 0x040071EA RID: 29162
		protected int strayingRangeInBlocksX;

		// Token: 0x040071EB RID: 29163
		protected int strayingRangeInBlocksY;

		// Token: 0x040071EC RID: 29164
		protected bool isAquatic;

		// Token: 0x040071ED RID: 29165
		protected bool drawBubble = true;

		// Token: 0x040071EE RID: 29166
		protected static readonly float gravity = 0.3f;

		// Token: 0x040071EF RID: 29167
		protected static readonly float maxFallSpeed = 10f;

		// Token: 0x040071F0 RID: 29168
		protected const int RecallDuration = 20;
	}
}
