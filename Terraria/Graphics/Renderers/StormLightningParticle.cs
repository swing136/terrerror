using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.Utilities;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004B0 RID: 1200
	public class StormLightningParticle : IPooledParticle, IParticle
	{
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x005A919F File Offset: 0x005A739F
		// (set) Token: 0x06002D91 RID: 11665 RVA: 0x005A91A7 File Offset: 0x005A73A7
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06002D92 RID: 11666 RVA: 0x005A91B0 File Offset: 0x005A73B0
		private LightningGenerator.Bolt MainBolt
		{
			get
			{
				return this.bolts.Last<LightningGenerator.Bolt>();
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06002D93 RID: 11667 RVA: 0x005A91BD File Offset: 0x005A73BD
		public Vector2 EndPosition
		{
			get
			{
				return this.MainBolt.positions.Last<Vector2>();
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06002D94 RID: 11668 RVA: 0x005A91CF File Offset: 0x005A73CF
		// (set) Token: 0x06002D95 RID: 11669 RVA: 0x005A91D7 File Offset: 0x005A73D7
		public bool IsRestingInPool { get; private set; }

		// Token: 0x06002D96 RID: 11670 RVA: 0x005A91E0 File Offset: 0x005A73E0
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x005A91E9 File Offset: 0x005A73E9
		public virtual void FetchFromPool()
		{
			this.AnchorToPlayerHand = -1;
			this._lifeTimeCounted = 0;
			this._lifeTimeTotal = 0;
			this.IsRestingInPool = false;
			this.ShouldBeRemovedFromRenderer = false;
			this.bolts.Clear();
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x005A921C File Offset: 0x005A741C
		public void Prepare(LightningGenerator generator, uint seed, Vector2 sourcePosition, Vector2 targetPosition, int lifeTimeTotal, Color color, float width, float intensity, StormLightningDrawer.AnimParams animParams, int anchorToPlayer, bool steadyLight)
		{
			this._Prepare(generator, seed, targetPosition, new Vector2?(targetPosition - sourcePosition), lifeTimeTotal, color, width, intensity, animParams, new int?(anchorToPlayer), steadyLight);
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x005A9254 File Offset: 0x005A7454
		public void Prepare(LightningGenerator generator, uint seed, Vector2 targetPosition, int lifeTimeTotal, Color color, float width, StormLightningDrawer.AnimParams animParams)
		{
			this._Prepare(generator, seed, targetPosition, null, lifeTimeTotal, color, width, 1f, animParams, null, false);
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x005A928C File Offset: 0x005A748C
		private void _Prepare(LightningGenerator generator, uint seed, Vector2 targetPosition, Vector2? fromDirection, int lifeTimeTotal, Color color, float width, float intensity, StormLightningDrawer.AnimParams animParams, int? anchorToPlayerHand, bool steadyLight)
		{
			this.AnchorToPlayerHand = (anchorToPlayerHand ?? -1);
			this.Color = color;
			this.Width = width;
			this.Intensity = intensity;
			this.SteadyLight = steadyLight;
			this._animParams = animParams;
			this._lifeTimeTotal = lifeTimeTotal;
			LightningGenerator.Bolt mainBolt = generator.Generate(this.bolts, seed, targetPosition, fromDirection, true, true);
			this.EmitSpawnDust(seed, color, mainBolt);
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x005A9304 File Offset: 0x005A7504
		private void EmitSpawnDust(uint seed, Color color, LightningGenerator.Bolt mainBolt)
		{
			LCG32Random lcg32Random = new LCG32Random(seed);
			short type = 226;
			float num = 1f;
			float num2 = 0.4f;
			int num3 = 6;
			float num4 = 10f;
			bool flag = this.AnchorToPlayerHand >= 0;
			if (flag)
			{
				num4 = Utils.Remap(Vector2.Distance(mainBolt.positions.Last<Vector2>(), mainBolt.positions.First<Vector2>()), 100f, 500f, 2f, 5f, true);
				type = 278;
				num2 = 0.7f;
				color *= 1.2f;
				num = 1.2f;
				num3 = 2;
			}
			int maxValue = (int)Math.Ceiling((double)((float)mainBolt.positions.Length / num4));
			for (int i = 5; i < mainBolt.positions.Length - 5; i++)
			{
				if (lcg32Random.Next(maxValue) == 0)
				{
					Vector2 position = mainBolt.positions[i];
					Vector2 velocity = Vector2.UnitY;
					if (mainBolt.rotations != null)
					{
						velocity = -mainBolt.rotations[i].ToRotationVector2();
					}
					Dust dust = Dust.NewDustPerfect(position, (int)type, null, 0, default(Color), 1f);
					dust.HackFrame(278);
					dust.color = color;
					dust.velocity = velocity;
					dust.velocity *= (3f + lcg32Random.NextFloat() * 6.5f) * num;
					dust.fadeIn = 0f;
					dust.scale = num2 + lcg32Random.NextFloat() * 0.5f;
					dust.noGravity = true;
					if (this.SteadyLight)
					{
						dust.noLight = (dust.noLightEmittance = true);
					}
					dust.position -= dust.velocity * (float)num3;
					if (this.AnchorToPlayerHand >= 0 && lcg32Random.Next(mainBolt.positions.Length) >= i)
					{
						dust.customData = Main.player[this.AnchorToPlayerHand];
					}
					Dust dust2 = Dust.CloneDust(dust);
					dust2.velocity *= 0.5f;
					dust2.scale -= 0.3f;
					if (flag)
					{
						dust2.velocity = dust.velocity;
						dust2.scale = dust.scale * 0.66f;
						dust2.color = new Color(255, 255, 255, 0);
					}
				}
			}
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x005A9584 File Offset: 0x005A7784
		public static Vector2 GetPlayerAnchorPos(Player player)
		{
			return player.RotatedRelativePoint(player.HandPosition ?? player.MountedCenter, false, true, 0);
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x005A95BC File Offset: 0x005A77BC
		public void Update(ref ParticleRendererSettings settings)
		{
			bool flag = true;
			Vector2 vector = this.MainBolt.positions.First<Vector2>();
			Vector2 movementVector = Vector2.Zero;
			if (this.AnchorToPlayerHand >= 0)
			{
				Player player = Main.player[this.AnchorToPlayerHand];
				vector = StormLightningParticle.GetPlayerAnchorPos(player);
				movementVector = player.velocity;
				flag = false;
			}
			Color color = this.Color;
			float num = (float)this._lifeTimeCounted / (float)this._lifeTimeTotal;
			float num2 = Utils.Remap(num, 0f, 0.4f, 1f, 0f, true);
			if (this.SteadyLight)
			{
				Vector2[] positions = this.MainBolt.positions;
				Vector3 rgb = this.Color.ToVector3() * Utils.Remap(num, 0f, 0.3f, 0f, 1f, true) * Utils.Remap(num, 0.7f, 1f, 1f, 0f, true);
				for (int i = 0; i < positions.Length; i += 20)
				{
					Lighting.AddLight(positions[i], rgb);
				}
			}
			if (flag)
			{
				if (num < 0.3f)
				{
					ParticleOrchestrator.RequestParticleSpawn(true, ParticleOrchestraType.StormlightningWindup, new ParticleOrchestraSettings
					{
						PositionInWorld = vector,
						MovementVector = movementVector,
						UniqueInfoPiece = (int)color.PackedValue
					}, null);
				}
				if (num < 0.5f)
				{
					for (int j = 0; j < 3; j++)
					{
						if (Main.rand.Next(4) == 0 && Main.rand.NextFloat() <= num2 * 0.13f)
						{
							Dust dust = Dust.NewDustDirect(vector, 16, 16, 306, 0f, 0f, 0, new Color((int)color.R, (int)color.G, (int)color.B, 0), 1f);
							dust.velocity = new Vector2(0f, -4f).RotatedByRandom(1.5707963705062866) * (0.5f + 0.2f * Main.rand.NextFloatDirection());
							dust.scale = 1.8f;
							dust.fadeIn = 0f;
							dust.noGravity = (Main.rand.Next(3) != 0);
							dust.noLight = (dust.noLightEmittance = true);
							Dust dust2 = Dust.CloneDust(dust);
							dust2.color = new Color(255, 255, 255, 0);
							dust2.scale = 1.3f;
						}
					}
					for (int k = -1; k <= 1; k += 2)
					{
						if (Main.rand.Next(4) == 0 && Main.rand.NextFloat() <= num2 * 0.2f)
						{
							Dust dust3 = Dust.NewDustPerfect(vector, 306, new Vector2?(new Vector2(0f, -4f).RotatedBy((double)(0.7853982f * (float)k * 1f), default(Vector2))), 0, default(Color), 1f);
							dust3.color = new Color((int)color.R, (int)color.G, (int)color.B, 0);
							dust3.scale = 1.8f;
							dust3.fadeIn = 0f;
							dust3.noGravity = (Main.rand.Next(3) != 0);
							dust3.noLight = (dust3.noLightEmittance = true);
							Dust dust4 = Dust.CloneDust(dust3);
							dust4.color = new Color(255, 255, 255, 0);
							dust4.scale = 1.3f;
						}
					}
					for (int l = 0; l < 2; l++)
					{
						if (Main.rand.Next(4) == 0 && Main.rand.NextFloat() <= 0.2f)
						{
							Dust dust5 = Dust.NewDustPerfect(vector, 226, null, 0, default(Color), 1f);
							dust5.HackFrame(278);
							dust5.color = color;
							dust5.customData = dust5.color;
							dust5.velocity *= 1f + Main.rand.NextFloat() * 2.5f;
							dust5.velocity += new Vector2(0f, -2f);
							dust5.fadeIn = 0f;
							dust5.scale = 0.4f + Main.rand.NextFloat() * 0.5f;
							Dust dust6 = dust5;
							dust6.velocity.X = dust6.velocity.X * 2f;
							dust5.velocity = Main.rand.NextVector2Circular(3f, 2f) + new Vector2(0f, -2f);
							dust5.noLight = (dust5.noLightEmittance = true);
							dust5.position -= dust5.velocity * 3f;
						}
					}
				}
			}
			int num3 = this._lifeTimeCounted + 1;
			this._lifeTimeCounted = num3;
			if (num3 >= this._lifeTimeTotal)
			{
				this.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x005A9AE4 File Offset: 0x005A7CE4
		public void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			LightningGenerator.Bolt mainBolt = this.MainBolt;
			if (this.AnchorToPlayerHand >= 0)
			{
				Vector2 vector = this.MainBolt.positions.First<Vector2>();
				Vector2 value = this.MainBolt.positions.Last<Vector2>();
				float num = Vector2.DistanceSquared(vector, value);
				Vector2 value2 = StormLightningParticle.GetPlayerAnchorPos(Main.player[this.AnchorToPlayerHand]) - vector;
				foreach (LightningGenerator.Bolt bolt in this.bolts)
				{
					for (int i = 0; i < bolt.positions.Length; i++)
					{
						float num2 = MathHelper.Clamp(1f - Vector2.DistanceSquared(bolt.positions[i], vector) / num, 0f, 1f);
						num2 *= num2;
						bolt.positions[i] += num2 * value2;
					}
					LightningGenerator.CalcRotations(bolt.positions, bolt.rotations);
				}
			}
			StormLightningDrawer stormLightningDrawer = default(StormLightningDrawer);
			float progress = (float)this._lifeTimeCounted / (float)this._lifeTimeTotal;
			foreach (LightningGenerator.Bolt bolt2 in this.bolts)
			{
				float num3 = bolt2.IsMainBolt ? 1f : (0.5f * (float)Math.Pow(0.8, (double)(bolt2.forkDepth - 1)));
				num3 *= this.Intensity;
				stormLightningDrawer.Draw(bolt2.positions, bolt2.rotations, this.Width, this.Color, progress, bolt2.IsMainBolt, bolt2.progressRange, num3, this._animParams, default(Vector2));
			}
		}

		// Token: 0x04005E30 RID: 24112
		public Color Color;

		// Token: 0x04005E31 RID: 24113
		public float Width;

		// Token: 0x04005E32 RID: 24114
		private List<LightningGenerator.Bolt> bolts = new List<LightningGenerator.Bolt>();

		// Token: 0x04005E34 RID: 24116
		public int AnchorToPlayerHand = -1;

		// Token: 0x04005E35 RID: 24117
		private float Intensity = 1f;

		// Token: 0x04005E36 RID: 24118
		private bool SteadyLight;

		// Token: 0x04005E37 RID: 24119
		private int _lifeTimeCounted;

		// Token: 0x04005E38 RID: 24120
		private int _lifeTimeTotal;

		// Token: 0x04005E39 RID: 24121
		private StormLightningDrawer.AnimParams _animParams;
	}
}
