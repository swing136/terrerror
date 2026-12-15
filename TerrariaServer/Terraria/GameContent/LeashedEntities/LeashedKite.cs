using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A8 RID: 1960
	public class LeashedKite : LeashedEntity
	{
		// Token: 0x0600402B RID: 16427 RVA: 0x00638579 File Offset: 0x00636779
		public void SetDefaults(int projType)
		{
			this.projType = projType;
			LeashedKite._dummy.SetDefaults(projType);
			base.Size = LeashedKite._dummy.Size;
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x006385A0 File Offset: 0x006367A0
		public override void NetSend(BinaryWriter writer, bool full)
		{
			if (full)
			{
				writer.Write7BitEncodedInt(this.projType);
			}
			writer.WriteVector2(this.position);
			writer.WritePackedVector2(this.velocity);
			writer.Write((byte)((double)(this.rotation * 256f) / 6.283185307179586));
			writer.Write(this.windTarget);
			writer.Write(this.cloudAlpha);
			writer.Write(this.timeCounter);
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x00638618 File Offset: 0x00636818
		public override void NetReceive(BinaryReader reader, bool full)
		{
			if (full)
			{
				this.SetDefaults(reader.Read7BitEncodedInt());
			}
			Vector2 position = this.position;
			this.position = reader.ReadVector2();
			this.velocity = reader.ReadPackedVector2();
			this.rotation = (float)((double)reader.ReadByte() * 3.141592653589793 * 2.0 / 256.0);
			this.windTarget = reader.ReadSingle();
			this.cloudAlpha = reader.ReadSingle();
			this.timeCounter = reader.ReadSingle();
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
				this.FixFirstTimeAppearance();
			}
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x006386DF File Offset: 0x006368DF
		private void FixFirstTimeAppearance()
		{
			if (!WorldGen.InAPlaceWithWind(this.position, this.width, this.height))
			{
				this.projectileLocalAI0 = 300f;
				this.projectileLocalAI1 = 1f;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600402F RID: 16431 RVA: 0x00638710 File Offset: 0x00636910
		private Vector2 AnchorWorldPosition
		{
			get
			{
				return base.AnchorPosition.ToWorldCoordinates(8f, 8f);
			}
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x00638728 File Offset: 0x00636928
		public override void Draw()
		{
			Main.instance.LoadProjectile(this.projType);
			this.CopyToDummy();
			LeashedKite._dummy.position += this.netOffset;
			Main.DrawKite(LeashedKite._dummy, this.AnchorWorldPosition, this.windCurrent);
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x0063877C File Offset: 0x0063697C
		public override void Update()
		{
			this.Update(false);
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x00638788 File Offset: 0x00636988
		public void Update(bool fastForward)
		{
			if (this.oldPos == null)
			{
				int num = ProjectileID.Sets.TrailCacheLength[this.projType];
				this.oldPos = new Vector2[num];
				this.oldRot = new float[num];
				this.oldSpriteDirection = new int[num];
			}
			if (base.NearbySectionsMissing(3))
			{
				return;
			}
			if (fastForward || Vector2.DistanceSquared(this.position, this.oldPos[0]) > 256f)
			{
				for (int i = 0; i < this.oldPos.Length; i++)
				{
					this.oldPos[i] = this.position;
					this.oldRot[i] = this.rotation;
					this.oldSpriteDirection[i] = this.spriteDirection;
				}
			}
			if (Main.netMode != 1)
			{
				this.windTarget = Main.WindForVisuals;
				this.cloudAlpha = Main.cloudAlpha;
			}
			if (WorldGen.InAPlaceWithWind(this.position, this.width, this.height))
			{
				this.windCurrent = (fastForward ? this.windTarget : MathHelper.Lerp(this.windCurrent, this.windTarget, 0.05f));
			}
			else
			{
				this.windTarget = 0f;
			}
			this.timeWithoutWind = ((Math.Abs(this.windCurrent) >= 0.2f) ? 0 : (fastForward ? 3600 : (this.timeWithoutWind + 1)));
			this.kiteDistance = Utils.Remap((float)this.timeWithoutWind, 120f, 420f, 250f, 48f, true);
			this.MoveKite(fastForward);
			this.netOffset = this.netOffset.MoveTowards(Vector2.Zero, 2f);
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x00638924 File Offset: 0x00636B24
		private void MoveKite(bool fastForward = false)
		{
			this.CopyToDummy();
			LeashedKite._dummy.owner = 255;
			Player player = Main.player[255];
			Vector2 anchorWorldPosition = this.AnchorWorldPosition;
			player.Center = anchorWorldPosition;
			if (this.timeWithoutWind == 0)
			{
				int direction = (LeashedKite._dummy.Center.X - anchorWorldPosition.X < 0f) ? -1 : 1;
				LeashedKite._dummy.spriteDirection = direction;
				player.direction = direction;
			}
			this.timeCounter += 0.016666668f;
			KiteFlyingInfo kiteFlyingInfo = new KiteFlyingInfo
			{
				BobOffset = (anchorWorldPosition.X + anchorWorldPosition.Y * 0.92f) * 0.0025f,
				WindInWorld = this.windCurrent,
				CloudAlpha = this.cloudAlpha,
				GlobalTime = this.timeCounter,
				CanReelThroughBlocks = false
			};
			if (fastForward)
			{
				kiteFlyingInfo.GlobalTime = 0f;
				kiteFlyingInfo.BobOffset = 0f;
				LeashedKite._dummy.localAI[0] = 0f;
				LeashedKite._dummy.localAI[1] = 0f;
				Vector2 position = LeashedKite._dummy.position;
				LeashedKite._dummy.position = anchorWorldPosition + new Vector2((float)Math.Sign(kiteFlyingInfo.WindInWorld), -3f + 2f * kiteFlyingInfo.CloudAlpha).SafeNormalize(Vector2.Zero) * (this.kiteDistance + 2f);
				LeashedKite._dummy.velocity = Vector2.Zero;
				kiteFlyingInfo.CanReelThroughBlocks = true;
				for (int i = 10; i > 0; i--)
				{
					LeashedKite._dummy.KiteLogic(anchorWorldPosition, kiteFlyingInfo);
					LeashedKite._dummy.position += LeashedKite._dummy.velocity * (float)i;
				}
				kiteFlyingInfo.CanReelThroughBlocks = false;
				Vector2 velocity = LeashedKite._dummy.velocity;
				Vector2 value = LeashedKite._dummy.position - anchorWorldPosition;
				LeashedKite._dummy.position = position;
				if (velocity.Y < 0f)
				{
					int num = (int)Math.Ceiling((double)(this.kiteDistance / 16f));
					Vector2 velocity2 = value / (float)num;
					for (int j = 0; j < num; j++)
					{
						LeashedKite._dummy.HandleMovement(LeashedKite._dummy.velocity = velocity2);
					}
					LeashedKite._dummy.velocity = velocity;
				}
				else
				{
					LeashedKite._dummy.localAI[0] = 300f;
					LeashedKite._dummy.localAI[1] = 1f;
					LeashedKite._dummy.HandleMovement(LeashedKite._dummy.velocity = new Vector2((float)(((kiteFlyingInfo.WindInWorld >= 0f) ? 1 : -1) * 16), 8f));
					LeashedKite._dummy.velocity = Vector2.Zero;
				}
				for (int k = this.oldPos.Length - 1; k >= 0; k--)
				{
					this.oldPos[k] = LeashedKite._dummy.position;
					this.oldRot[k] = LeashedKite._dummy.rotation;
					this.oldSpriteDirection[k] = LeashedKite._dummy.spriteDirection;
				}
			}
			else
			{
				Utils.Shift<Vector2>(this.oldPos, 1);
				Utils.Shift<float>(this.oldRot, 1);
				Utils.Shift<int>(this.oldSpriteDirection, 1);
				this.oldPos[0] = this.position;
				this.oldRot[0] = this.rotation;
				this.oldSpriteDirection[0] = this.spriteDirection;
				LeashedKite._dummy.KiteLogic(anchorWorldPosition, kiteFlyingInfo);
				LeashedKite._dummy.HandleMovement(LeashedKite._dummy.velocity);
				Vector2 value2;
				int num2;
				int num3;
				LeashedKite._dummy.GetCollisionParams(out value2, out num2, out num3);
				if (Collision.SolidFullTiles(LeashedKite._dummy.Center - new Vector2((float)num2, (float)num3) * value2, new Vector2((float)num2, (float)num3)))
				{
					LeashedKite._dummy.Bottom = LeashedKite._dummy.Bottom.MoveTowards(anchorWorldPosition, 2f);
				}
			}
			this.CopyFromDummy();
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x00638D38 File Offset: 0x00636F38
		public override void Spawn(bool newlyAdded)
		{
			this.CopyToDummy();
			Vector2 value;
			int num;
			int num2;
			LeashedKite._dummy.GetCollisionParams(out value, out num, out num2);
			base.Center = this.AnchorWorldPosition - new Vector2((float)num, (float)num2) * (new Vector2(0.5f, 1f) - value);
			if (newlyAdded)
			{
				this.velocity = new Vector2(0f, -5f);
			}
			else
			{
				this.velocity = Vector2.Zero;
			}
			this.rotation = 0f;
			this.windCurrent = (this.windTarget = Main.WindForVisuals);
			this.cloudAlpha = Main.cloudAlpha;
			this.Update(!newlyAdded);
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x00638DE8 File Offset: 0x00636FE8
		private void CopyToDummy()
		{
			LeashedKite._dummy.type = this.projType;
			LeashedKite._dummy.Size = base.Size;
			LeashedKite._dummy.frame = this.frame;
			LeashedKite._dummy.frameCounter = this.frameCounter;
			LeashedKite._dummy.position = this.position;
			LeashedKite._dummy.velocity = this.velocity;
			LeashedKite._dummy.rotation = this.rotation;
			LeashedKite._dummy.spriteDirection = this.spriteDirection;
			LeashedKite._dummy.oldPos = this.oldPos;
			LeashedKite._dummy.oldRot = this.oldRot;
			LeashedKite._dummy.oldSpriteDirection = this.oldSpriteDirection;
			LeashedKite._dummy.scale = 1f;
			LeashedKite._dummy.ai[0] = this.kiteDistance;
			LeashedKite._dummy.localAI[0] = this.projectileLocalAI0;
			LeashedKite._dummy.localAI[1] = this.projectileLocalAI1;
			LeashedKite._dummy.extraUpdates = 0;
			LeashedKite._dummy.correctSlopeCollision = true;
		}

		// Token: 0x06004036 RID: 16438 RVA: 0x00638F00 File Offset: 0x00637100
		private void CopyFromDummy()
		{
			this.frame = LeashedKite._dummy.frame;
			this.frameCounter = LeashedKite._dummy.frameCounter;
			this.position = LeashedKite._dummy.position;
			this.velocity = LeashedKite._dummy.velocity;
			this.rotation = LeashedKite._dummy.rotation;
			this.spriteDirection = LeashedKite._dummy.spriteDirection;
			this.projectileLocalAI0 = LeashedKite._dummy.localAI[0];
			this.projectileLocalAI1 = LeashedKite._dummy.localAI[1];
		}

		// Token: 0x04006D5D RID: 27997
		public static LeashedKite Prototype;

		// Token: 0x04006D5E RID: 27998
		private static Projectile _dummy = new Projectile();

		// Token: 0x04006D5F RID: 27999
		public int projType;

		// Token: 0x04006D60 RID: 28000
		public int frame;

		// Token: 0x04006D61 RID: 28001
		public int frameCounter;

		// Token: 0x04006D62 RID: 28002
		public float rotation;

		// Token: 0x04006D63 RID: 28003
		public int spriteDirection = 1;

		// Token: 0x04006D64 RID: 28004
		public float kiteDistance = 250f;

		// Token: 0x04006D65 RID: 28005
		public float windTarget;

		// Token: 0x04006D66 RID: 28006
		public float windCurrent;

		// Token: 0x04006D67 RID: 28007
		public float timeCounter;

		// Token: 0x04006D68 RID: 28008
		public float cloudAlpha;

		// Token: 0x04006D69 RID: 28009
		public int timeWithoutWind;

		// Token: 0x04006D6A RID: 28010
		public float projectileLocalAI0;

		// Token: 0x04006D6B RID: 28011
		public float projectileLocalAI1;

		// Token: 0x04006D6C RID: 28012
		public Vector2[] oldPos;

		// Token: 0x04006D6D RID: 28013
		public float[] oldRot;

		// Token: 0x04006D6E RID: 28014
		public int[] oldSpriteDirection;

		// Token: 0x04006D6F RID: 28015
		public Vector2 netOffset;
	}
}
