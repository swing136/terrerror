using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000929 RID: 2345
	public class LeashedKite : LeashedEntity
	{
		// Token: 0x0600487E RID: 18558 RVA: 0x00691901 File Offset: 0x0068FB01
		public void SetDefaults(int projType)
		{
			this.projType = projType;
			LeashedKite._dummy.SetDefaults(projType);
			base.Size = LeashedKite._dummy.Size;
		}

		// Token: 0x0600487F RID: 18559 RVA: 0x00691928 File Offset: 0x0068FB28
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

		// Token: 0x06004880 RID: 18560 RVA: 0x006919A0 File Offset: 0x0068FBA0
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

		// Token: 0x06004881 RID: 18561 RVA: 0x00691A67 File Offset: 0x0068FC67
		private void FixFirstTimeAppearance()
		{
			if (!WorldGen.InAPlaceWithWind(this.position, this.width, this.height))
			{
				this.projectileLocalAI0 = 300f;
				this.projectileLocalAI1 = 1f;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06004882 RID: 18562 RVA: 0x00691A98 File Offset: 0x0068FC98
		private Vector2 AnchorWorldPosition
		{
			get
			{
				return base.AnchorPosition.ToWorldCoordinates(8f, 8f);
			}
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x00691AB0 File Offset: 0x0068FCB0
		public override void Draw()
		{
			Main.instance.LoadProjectile(this.projType);
			this.CopyToDummy();
			LeashedKite._dummy.position += this.netOffset;
			Main.DrawKite(LeashedKite._dummy, this.AnchorWorldPosition, this.windCurrent);
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x00691B04 File Offset: 0x0068FD04
		public override void Update()
		{
			this.Update(false);
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x00691B10 File Offset: 0x0068FD10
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

		// Token: 0x06004886 RID: 18566 RVA: 0x00691CAC File Offset: 0x0068FEAC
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

		// Token: 0x06004887 RID: 18567 RVA: 0x006920C0 File Offset: 0x006902C0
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

		// Token: 0x06004888 RID: 18568 RVA: 0x00692170 File Offset: 0x00690370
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

		// Token: 0x06004889 RID: 18569 RVA: 0x00692288 File Offset: 0x00690488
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

		// Token: 0x040071F1 RID: 29169
		public static LeashedKite Prototype;

		// Token: 0x040071F2 RID: 29170
		private static Projectile _dummy = new Projectile();

		// Token: 0x040071F3 RID: 29171
		public int projType;

		// Token: 0x040071F4 RID: 29172
		public int frame;

		// Token: 0x040071F5 RID: 29173
		public int frameCounter;

		// Token: 0x040071F6 RID: 29174
		public float rotation;

		// Token: 0x040071F7 RID: 29175
		public int spriteDirection = 1;

		// Token: 0x040071F8 RID: 29176
		public float kiteDistance = 250f;

		// Token: 0x040071F9 RID: 29177
		public float windTarget;

		// Token: 0x040071FA RID: 29178
		public float windCurrent;

		// Token: 0x040071FB RID: 29179
		public float timeCounter;

		// Token: 0x040071FC RID: 29180
		public float cloudAlpha;

		// Token: 0x040071FD RID: 29181
		public int timeWithoutWind;

		// Token: 0x040071FE RID: 29182
		public float projectileLocalAI0;

		// Token: 0x040071FF RID: 29183
		public float projectileLocalAI1;

		// Token: 0x04007200 RID: 29184
		public Vector2[] oldPos;

		// Token: 0x04007201 RID: 29185
		public float[] oldRot;

		// Token: 0x04007202 RID: 29186
		public int[] oldSpriteDirection;

		// Token: 0x04007203 RID: 29187
		public Vector2 netOffset;
	}
}
