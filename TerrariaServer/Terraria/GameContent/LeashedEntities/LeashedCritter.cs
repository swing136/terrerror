using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Utilities;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A7 RID: 1959
	public abstract class LeashedCritter : LeashedEntity
	{
		// Token: 0x06004019 RID: 16409 RVA: 0x00637C2B File Offset: 0x00635E2B
		public void SetDefaults(int itemType)
		{
			this.SetDefaults(ContentSamples.ItemsByType[itemType]);
		}

		// Token: 0x0600401A RID: 16410 RVA: 0x00637C40 File Offset: 0x00635E40
		protected virtual void SetDefaults(Item sample)
		{
			this.npcType = (int)sample.makeNPC;
			LeashedCritter._dummy.SetDefaults(this.npcType, default(NPCSpawnParams));
			base.Size = LeashedCritter._dummy.Size;
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x00637C84 File Offset: 0x00635E84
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

		// Token: 0x0600401C RID: 16412 RVA: 0x00637D48 File Offset: 0x00635F48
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

		// Token: 0x0600401D RID: 16413 RVA: 0x00637E3D File Offset: 0x0063603D
		public override void Spawn(bool newlyAdded)
		{
			base.Center = base.AnchorPosition.ToWorldCoordinates(8f, 8f);
			this.TargetPosition = base.AnchorPosition;
			this.rand = new LCG32Random((uint)Main.rand.Next());
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x00637E7B File Offset: 0x0063607B
		public override void Update()
		{
			this.netOffset = this.netOffset.MoveTowards(Vector2.Zero, 2f);
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x00637E98 File Offset: 0x00636098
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

		// Token: 0x06004020 RID: 16416 RVA: 0x00637EFC File Offset: 0x006360FC
		private void Recall_CreateDustAtLocation()
		{
			for (int i = 0; i < 10; i++)
			{
				Dust dust = Dust.NewDustDirect(this.position, this.width, this.height, 15, 0f, 0f, 150, default(Color), 1.1f);
				dust.noLight = (dust.noLightEmittance = true);
			}
		}

		// Token: 0x06004021 RID: 16417 RVA: 0x00637F5C File Offset: 0x0063615C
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

		// Token: 0x06004022 RID: 16418 RVA: 0x0063809C File Offset: 0x0063629C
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

		// Token: 0x06004023 RID: 16419 RVA: 0x006381D0 File Offset: 0x006363D0
		protected void CopyFromDummy()
		{
			this.frame = LeashedCritter._dummy.frame;
			this.frameCounter = LeashedCritter._dummy.frameCounter;
			this.spriteDirection = LeashedCritter._dummy.spriteDirection;
		}

		// Token: 0x06004024 RID: 16420 RVA: 0x00638204 File Offset: 0x00636404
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

		// Token: 0x06004025 RID: 16421 RVA: 0x006382CC File Offset: 0x006364CC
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

		// Token: 0x06004026 RID: 16422 RVA: 0x0063841C File Offset: 0x0063661C
		private bool TileRequiresBubble(Tile tile)
		{
			byte liquid = tile.liquid;
			return (this.isAquatic && liquid < byte.MaxValue) || (!this.isAquatic && liquid > 0);
		}

		// Token: 0x06004027 RID: 16423 RVA: 0x00638450 File Offset: 0x00636650
		public virtual Vector2 GetDrawOffset()
		{
			return Vector2.Zero;
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x00638458 File Offset: 0x00636658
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

		// Token: 0x04006D4A RID: 27978
		protected static NPC _dummy = new NPC();

		// Token: 0x04006D4B RID: 27979
		public int anchorStyle;

		// Token: 0x04006D4C RID: 27980
		protected int npcType;

		// Token: 0x04006D4D RID: 27981
		protected int spriteDirection;

		// Token: 0x04006D4E RID: 27982
		protected Rectangle frame;

		// Token: 0x04006D4F RID: 27983
		protected double frameCounter;

		// Token: 0x04006D50 RID: 27984
		protected LCG32Random rand;

		// Token: 0x04006D51 RID: 27985
		protected short WaitTime;

		// Token: 0x04006D52 RID: 27986
		protected byte State;

		// Token: 0x04006D53 RID: 27987
		protected Point16 TargetPosition;

		// Token: 0x04006D54 RID: 27988
		protected Vector2 netOffset;

		// Token: 0x04006D55 RID: 27989
		protected float scale = 1f;

		// Token: 0x04006D56 RID: 27990
		protected int strayingRangeInBlocksX;

		// Token: 0x04006D57 RID: 27991
		protected int strayingRangeInBlocksY;

		// Token: 0x04006D58 RID: 27992
		protected bool isAquatic;

		// Token: 0x04006D59 RID: 27993
		protected bool drawBubble = true;

		// Token: 0x04006D5A RID: 27994
		protected static readonly float gravity = 0.3f;

		// Token: 0x04006D5B RID: 27995
		protected static readonly float maxFallSpeed = 10f;

		// Token: 0x04006D5C RID: 27996
		protected const int RecallDuration = 20;
	}
}
