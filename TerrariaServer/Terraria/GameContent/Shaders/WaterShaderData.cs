using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.GameContent.Liquid;
using Terraria.Graphics;
using Terraria.Graphics.Light;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020006F9 RID: 1785
	public class WaterShaderData : ScreenShaderData
	{
		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06003DAB RID: 15787 RVA: 0x00628C78 File Offset: 0x00626E78
		// (remove) Token: 0x06003DAC RID: 15788 RVA: 0x00628CB0 File Offset: 0x00626EB0
		public event Action<TileBatch> OnWaveDraw;

		// Token: 0x06003DAD RID: 15789 RVA: 0x00628CE8 File Offset: 0x00626EE8
		public WaterShaderData(string passName) : base(passName)
		{
			Main.OnRenderTargetsInitialized += this.InitRenderTargets;
			Main.OnRenderTargetsReleased += this.ReleaseRenderTargets;
			this._rippleShapeTexture = Main.Assets.Request<Texture2D>("Images/Misc/Ripples", 1);
			Main.OnPreDraw += this.PreDraw;
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x00628DAC File Offset: 0x00626FAC
		public override void Update(GameTime gameTime)
		{
			this._useViscosityFilter = (Main.WaveQuality >= 3);
			this._useProjectileWaves = (Main.WaveQuality >= 3);
			this._usePlayerWaves = (Main.WaveQuality >= 2);
			this._useRippleWaves = (Main.WaveQuality >= 2);
			this._useCustomWaves = (Main.WaveQuality >= 2);
			if (FocusHelper.PauseLiquidRenderer)
			{
				return;
			}
			this._progress += (float)gameTime.ElapsedGameTime.TotalSeconds * base.Intensity * 0.75f;
			this._progress %= 86400f;
			if (this._useProjectileWaves || this._useRippleWaves || this._useCustomWaves || this._usePlayerWaves)
			{
				this._queuedSteps++;
			}
			base.Update(gameTime);
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x00628E88 File Offset: 0x00627088
		private void StepLiquids()
		{
			this._isWaveBufferDirty = true;
			Vector2 vector = Main.drawToScreen ? Vector2.Zero : new Vector2((float)Main.offScreenRange, (float)Main.offScreenRange);
			Vector2 vector2 = vector - Main.screenPosition;
			TileBatch tileBatch = Main.tileBatch;
			GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
			graphicsDevice.SetRenderTarget(this._distortionTarget);
			if (this._clearNextFrame)
			{
				graphicsDevice.Clear(new Color(0.5f, 0.5f, 0f, 1f));
				this._clearNextFrame = false;
			}
			this.DrawWaves();
			graphicsDevice.SetRenderTarget(this._distortionTargetSwap);
			graphicsDevice.Clear(new Color(0.5f, 0.5f, 0.5f, 1f));
			Main.tileBatch.Begin();
			vector2 *= 0.25f;
			vector2.X = (float)Math.Floor((double)vector2.X);
			vector2.Y = (float)Math.Floor((double)vector2.Y);
			Vector2 vector3 = vector2 - this._lastDistortionDrawOffset;
			this._lastDistortionDrawOffset = vector2;
			tileBatch.Draw(this._distortionTarget, new Vector4(vector3.X, vector3.Y, (float)this._distortionTarget.Width, (float)this._distortionTarget.Height), new VertexColors(Color.White));
			GameShaders.Misc["WaterProcessor"].Apply(new DrawData?(new DrawData(this._distortionTarget, Vector2.Zero, Color.White)));
			tileBatch.End();
			RenderTarget2D distortionTarget = this._distortionTarget;
			this._distortionTarget = this._distortionTargetSwap;
			this._distortionTargetSwap = distortionTarget;
			if (this._useViscosityFilter)
			{
				LiquidRenderer.Instance.SetWaveMaskData(ref this._viscosityMaskChain[this._activeViscosityMask]);
				tileBatch.Begin();
				Rectangle cachedDrawArea = LiquidRenderer.Instance.GetCachedDrawArea();
				Rectangle rectangle = new Rectangle(0, 0, cachedDrawArea.Height, cachedDrawArea.Width);
				Vector4 vector4 = new Vector4((float)(cachedDrawArea.X + cachedDrawArea.Width), (float)cachedDrawArea.Y, (float)cachedDrawArea.Height, (float)cachedDrawArea.Width);
				vector4 *= 16f;
				vector4.X -= vector.X;
				vector4.Y -= vector.Y;
				vector4 *= 0.25f;
				vector4.X += vector2.X;
				vector4.Y += vector2.Y;
				graphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
				tileBatch.Draw(this._viscosityMaskChain[this._activeViscosityMask], vector4, rectangle, new VertexColors(Color.White), rectangle.Size(), SpriteEffects.FlipHorizontally, -1.5707964f);
				tileBatch.End();
				this._activeViscosityMask++;
				this._activeViscosityMask %= this._viscosityMaskChain.Length;
			}
			graphicsDevice.SetRenderTarget(null);
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x00629178 File Offset: 0x00627378
		private void DrawWaves()
		{
			Vector2 screenPosition = Main.screenPosition;
			Vector2 value = Main.drawToScreen ? Vector2.Zero : new Vector2((float)Main.offScreenRange, (float)Main.offScreenRange);
			Vector2 value2 = -this._lastDistortionDrawOffset / 0.25f + value;
			TileBatch tileBatch = Main.tileBatch;
			GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
			Vector2 dimensions = new Vector2((float)Main.screenWidth, (float)Main.screenHeight);
			Vector2 value3 = new Vector2(16f, 16f);
			tileBatch.Begin();
			GameShaders.Misc["WaterDistortionObject"].Apply(null);
			if (this._useNPCWaves)
			{
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					if (Main.npc[i] != null && Main.npc[i].active && (Main.npc[i].wet || Main.npc[i].wetCount != 0) && Collision.CheckAABBvAABBCollision(screenPosition, dimensions, Main.npc[i].position - value3, Main.npc[i].Size + value3))
					{
						NPC npc = Main.npc[i];
						Vector2 vector = npc.Center - value2;
						Vector2 vector2 = npc.velocity.RotatedBy((double)(-(double)npc.rotation), default(Vector2)) / new Vector2((float)npc.height, (float)npc.width);
						float num = vector2.LengthSquared();
						num = num * 0.3f + 0.7f * num * (1024f / (float)(npc.height * npc.width));
						num = Math.Min(num, 0.08f);
						num += (npc.velocity - npc.oldVelocity).Length() * 0.5f;
						vector2.Normalize();
						Vector2 velocity = npc.velocity;
						velocity.Normalize();
						vector -= velocity * 10f;
						if (!this._useViscosityFilter && (npc.honeyWet || npc.lavaWet))
						{
							num *= 0.3f;
						}
						if (npc.wet)
						{
							tileBatch.Draw(TextureAssets.MagicPixel.Value, new Vector4(vector.X, vector.Y, (float)npc.width * 2f, (float)npc.height * 2f) * 0.25f, new VertexColors(new Color(vector2.X * 0.5f + 0.5f, vector2.Y * 0.5f + 0.5f, 0.5f * num)), new Vector2((float)TextureAssets.MagicPixel.Width() / 2f, (float)TextureAssets.MagicPixel.Height() / 2f), SpriteEffects.None, npc.rotation);
						}
						if (npc.wetCount != 0)
						{
							num = npc.velocity.Length();
							num = 0.195f * (float)Math.Sqrt((double)num);
							float scaleFactor = 5f;
							if (!npc.wet)
							{
								scaleFactor = -20f;
							}
							this.QueueRipple(npc.Center + velocity * scaleFactor, new Color(0.5f, (npc.wet ? num : (-num)) * 0.5f + 0.5f, 0f, 1f) * 0.5f, new Vector2((float)npc.width, (float)npc.height * ((float)npc.wetCount / 9f)) * MathHelper.Clamp(num * 10f, 0f, 1f), RippleShape.Circle, 0f);
						}
					}
				}
			}
			if (this._usePlayerWaves)
			{
				for (int j = 0; j < 255; j++)
				{
					if (Main.player[j] != null && Main.player[j].active && (Main.player[j].wet || Main.player[j].wetCount != 0) && Collision.CheckAABBvAABBCollision(screenPosition, dimensions, Main.player[j].position - value3, Main.player[j].Size + value3))
					{
						Player player = Main.player[j];
						Vector2 vector3 = player.Center - value2;
						float num2 = player.velocity.Length();
						num2 = 0.05f * (float)Math.Sqrt((double)num2);
						Vector2 velocity2 = player.velocity;
						velocity2.Normalize();
						vector3 -= velocity2 * 10f;
						if (!this._useViscosityFilter && (player.honeyWet || player.lavaWet))
						{
							num2 *= 0.3f;
						}
						if (player.wet)
						{
							tileBatch.Draw(TextureAssets.MagicPixel.Value, new Vector4(vector3.X - (float)player.width * 2f * 0.5f, vector3.Y - (float)player.height * 2f * 0.5f, (float)player.width * 2f, (float)player.height * 2f) * 0.25f, new VertexColors(new Color(velocity2.X * 0.5f + 0.5f, velocity2.Y * 0.5f + 0.5f, 0.5f * num2)));
						}
						if (player.wetCount != 0)
						{
							float scaleFactor2 = 5f;
							if (!player.wet)
							{
								scaleFactor2 = -20f;
							}
							num2 *= 3f;
							this.QueueRipple(player.Center + velocity2 * scaleFactor2, player.wet ? num2 : (-num2), new Vector2((float)player.width, (float)player.height * ((float)player.wetCount / 9f)) * MathHelper.Clamp(num2 * 10f, 0f, 1f), RippleShape.Circle, 0f);
						}
					}
				}
			}
			if (this._useProjectileWaves)
			{
				for (int k = 0; k < 1000; k++)
				{
					Projectile projectile = Main.projectile[k];
					if (projectile.wet && !projectile.lavaWet)
					{
						bool flag = !projectile.honeyWet;
					}
					bool flag2 = projectile.lavaWet;
					bool flag3 = projectile.honeyWet;
					bool flag4 = projectile.wet;
					if (projectile.ignoreWater)
					{
						flag4 = true;
					}
					if (projectile != null && projectile.active && ProjectileID.Sets.CanDistortWater[projectile.type] && flag4 && !ProjectileID.Sets.NoLiquidDistortion[projectile.type] && Collision.CheckAABBvAABBCollision(screenPosition, dimensions, projectile.position - value3, projectile.Size + value3))
					{
						if (projectile.ignoreWater)
						{
							bool flag5 = Collision.LavaCollision(projectile.position, projectile.width, projectile.height);
							flag2 = Collision.WetCollision(projectile.position, projectile.width, projectile.height);
							flag3 = Collision.honey;
							flag4 = (flag5 || flag2 || flag3);
							if (!flag4)
							{
								goto IL_86F;
							}
						}
						Vector2 vector4 = projectile.Center - value2;
						float num3 = projectile.velocity.Length();
						num3 = 2f * (float)Math.Sqrt((double)(0.05f * num3));
						Vector2 velocity3 = projectile.velocity;
						velocity3.Normalize();
						if (!this._useViscosityFilter && (flag3 || flag2))
						{
							num3 *= 0.3f;
						}
						float num4 = Math.Max(12f, (float)projectile.width * 0.75f);
						float num5 = Math.Max(12f, (float)projectile.height * 0.75f);
						tileBatch.Draw(TextureAssets.MagicPixel.Value, new Vector4(vector4.X - num4 * 0.5f, vector4.Y - num5 * 0.5f, num4, num5) * 0.25f, new VertexColors(new Color(velocity3.X * 0.5f + 0.5f, velocity3.Y * 0.5f + 0.5f, num3 * 0.5f)));
					}
					IL_86F:;
				}
			}
			tileBatch.End();
			if (this._useRippleWaves)
			{
				tileBatch.Begin();
				for (int l = 0; l < this._rippleQueueCount; l++)
				{
					Vector2 vector5 = this._rippleQueue[l].Position - value2;
					Vector2 size = this._rippleQueue[l].Size;
					Rectangle sourceRectangle = this._rippleQueue[l].SourceRectangle;
					Texture2D value4 = this._rippleShapeTexture.Value;
					tileBatch.Draw(value4, new Vector4(vector5.X, vector5.Y, size.X, size.Y) * 0.25f, sourceRectangle, new VertexColors(this._rippleQueue[l].WaveData), new Vector2((float)(sourceRectangle.Width / 2), (float)(sourceRectangle.Height / 2)), SpriteEffects.None, this._rippleQueue[l].Rotation);
				}
				tileBatch.End();
			}
			this._rippleQueueCount = 0;
			if (this._useCustomWaves && this.OnWaveDraw != null)
			{
				tileBatch.Begin();
				this.OnWaveDraw(tileBatch);
				tileBatch.End();
			}
		}

		// Token: 0x06003DB1 RID: 15793 RVA: 0x00629B38 File Offset: 0x00627D38
		private void PreDraw(GameTime gameTime)
		{
			this.ValidateRenderTargets();
			if (!this._usingRenderTargets || !Main.IsGraphicsDeviceAvailable)
			{
				return;
			}
			if (this._useProjectileWaves || this._useRippleWaves || this._useCustomWaves || this._usePlayerWaves)
			{
				for (int i = 0; i < Math.Min(this._queuedSteps, 2); i++)
				{
					this.StepLiquids();
				}
			}
			else if (this._isWaveBufferDirty || this._clearNextFrame)
			{
				GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
				graphicsDevice.SetRenderTarget(this._distortionTarget);
				graphicsDevice.Clear(new Color(0.5f, 0.5f, 0f, 1f));
				this._clearNextFrame = false;
				this._isWaveBufferDirty = false;
				graphicsDevice.SetRenderTarget(null);
			}
			this._queuedSteps = 0;
		}

		// Token: 0x06003DB2 RID: 15794 RVA: 0x00629BFC File Offset: 0x00627DFC
		public override void Apply()
		{
			if (!this._usingRenderTargets || !Main.IsGraphicsDeviceAvailable)
			{
				return;
			}
			base.UseProgress(this._progress);
			Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
			Vector2 vector = new Vector2((float)Main.offScreenRange, (float)Main.offScreenRange);
			Vector2 unscaledScreenPosition = ScreenShaderData.UnscaledScreenPosition;
			Vector2 value = (Main.drawToScreen ? Vector2.Zero : vector) - unscaledScreenPosition;
			base.UseImage(this.DrawRipples ? this._distortionTarget : this._noDistortionTexture, 1, null);
			base.UseImage(Main.waterTarget.Texture, 2, SamplerState.PointClamp);
			base.UseTargetPosition(unscaledScreenPosition + vector - Main.waterTarget.Position);
			base.UseImageOffset(-(value - this._lastDistortionDrawOffset / 0.25f));
			base.Apply();
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x00629CEC File Offset: 0x00627EEC
		private void ValidateRenderTargets()
		{
			int backBufferWidth = Main.instance.GraphicsDevice.PresentationParameters.BackBufferWidth;
			int backBufferHeight = Main.instance.GraphicsDevice.PresentationParameters.BackBufferHeight;
			bool flag = !Main.drawToScreen;
			if (this._usingRenderTargets && !flag)
			{
				this.ReleaseRenderTargets();
				return;
			}
			if (!this._usingRenderTargets && flag)
			{
				this.InitRenderTargets(backBufferWidth, backBufferHeight);
				return;
			}
			if (this._usingRenderTargets && flag && (this._distortionTarget.IsContentLost || this._distortionTargetSwap.IsContentLost))
			{
				this._clearNextFrame = true;
			}
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x00629D80 File Offset: 0x00627F80
		private void InitRenderTargets(int width, int height)
		{
			this._lastScreenWidth = width;
			this._lastScreenHeight = height;
			width = (int)((float)width * 0.25f);
			height = (int)((float)height * 0.25f);
			try
			{
				this._noDistortionTexture = new Texture2D(Main.instance.GraphicsDevice, 1, 1, false, SurfaceFormat.Color);
				this._noDistortionTexture.SetData<Color>(new Color[]
				{
					new Color(0.5f, 0.5f, 0f, 1f)
				});
				this._distortionTarget = new RenderTarget2D(Main.instance.GraphicsDevice, width, height, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
				this._distortionTargetSwap = new RenderTarget2D(Main.instance.GraphicsDevice, width, height, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
				this._usingRenderTargets = true;
				this._clearNextFrame = true;
			}
			catch (Exception arg)
			{
				Lighting.Mode = LightMode.Retro;
				this._usingRenderTargets = false;
				Console.WriteLine("Failed to create water distortion render targets. " + arg);
			}
		}

		// Token: 0x06003DB5 RID: 15797 RVA: 0x00629E74 File Offset: 0x00628074
		private void ReleaseRenderTargets()
		{
			try
			{
				if (this._distortionTarget != null)
				{
					this._distortionTarget.Dispose();
				}
				if (this._distortionTargetSwap != null)
				{
					this._distortionTargetSwap.Dispose();
				}
			}
			catch (Exception arg)
			{
				Console.WriteLine("Error disposing of water distortion render targets. " + arg);
			}
			this._distortionTarget = null;
			this._distortionTargetSwap = null;
			this._usingRenderTargets = false;
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x00629EE4 File Offset: 0x006280E4
		public void QueueRipple(Vector2 position, float strength = 1f, RippleShape shape = RippleShape.Square, float rotation = 0f)
		{
			float g = strength * 0.5f + 0.5f;
			float scale = Math.Min(Math.Abs(strength), 1f);
			this.QueueRipple(position, new Color(0.5f, g, 0f, 1f) * scale, new Vector2(4f * Math.Max(Math.Abs(strength), 1f)), shape, rotation);
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x00629F50 File Offset: 0x00628150
		public void QueueRipple(Vector2 position, float strength, Vector2 size, RippleShape shape = RippleShape.Square, float rotation = 0f)
		{
			float g = strength * 0.5f + 0.5f;
			float scale = Math.Min(Math.Abs(strength), 1f);
			this.QueueRipple(position, new Color(0.5f, g, 0f, 1f) * scale, size, shape, rotation);
		}

		// Token: 0x06003DB8 RID: 15800 RVA: 0x00629FA4 File Offset: 0x006281A4
		public void QueueRipple(Vector2 position, Color waveData, Vector2 size, RippleShape shape = RippleShape.Square, float rotation = 0f)
		{
			if (!this._useRippleWaves || Main.drawToScreen)
			{
				this._rippleQueueCount = 0;
				return;
			}
			if (this._rippleQueueCount < this._rippleQueue.Length)
			{
				WaterShaderData.Ripple[] rippleQueue = this._rippleQueue;
				int rippleQueueCount = this._rippleQueueCount;
				this._rippleQueueCount = rippleQueueCount + 1;
				rippleQueue[rippleQueueCount] = new WaterShaderData.Ripple(position, waveData, size, shape, rotation);
			}
		}

		// Token: 0x04006B75 RID: 27509
		private const float DISTORTION_BUFFER_SCALE = 0.25f;

		// Token: 0x04006B76 RID: 27510
		private const float WAVE_FRAMERATE = 0.016666668f;

		// Token: 0x04006B77 RID: 27511
		private const int MAX_RIPPLES_QUEUED = 200;

		// Token: 0x04006B79 RID: 27513
		public bool DrawRipples = true;

		// Token: 0x04006B7A RID: 27514
		public bool _useViscosityFilter = true;

		// Token: 0x04006B7B RID: 27515
		private RenderTarget2D _distortionTarget;

		// Token: 0x04006B7C RID: 27516
		private RenderTarget2D _distortionTargetSwap;

		// Token: 0x04006B7D RID: 27517
		private Texture2D _noDistortionTexture;

		// Token: 0x04006B7E RID: 27518
		private bool _usingRenderTargets;

		// Token: 0x04006B7F RID: 27519
		private Vector2 _lastDistortionDrawOffset = Vector2.Zero;

		// Token: 0x04006B80 RID: 27520
		private float _progress;

		// Token: 0x04006B81 RID: 27521
		private WaterShaderData.Ripple[] _rippleQueue = new WaterShaderData.Ripple[200];

		// Token: 0x04006B82 RID: 27522
		private int _rippleQueueCount;

		// Token: 0x04006B83 RID: 27523
		private int _lastScreenWidth;

		// Token: 0x04006B84 RID: 27524
		private int _lastScreenHeight;

		// Token: 0x04006B85 RID: 27525
		public bool _useProjectileWaves = true;

		// Token: 0x04006B86 RID: 27526
		private bool _useNPCWaves = true;

		// Token: 0x04006B87 RID: 27527
		private bool _usePlayerWaves = true;

		// Token: 0x04006B88 RID: 27528
		private bool _useRippleWaves = true;

		// Token: 0x04006B89 RID: 27529
		private bool _useCustomWaves = true;

		// Token: 0x04006B8A RID: 27530
		private bool _clearNextFrame = true;

		// Token: 0x04006B8B RID: 27531
		private Texture2D[] _viscosityMaskChain = new Texture2D[3];

		// Token: 0x04006B8C RID: 27532
		private int _activeViscosityMask;

		// Token: 0x04006B8D RID: 27533
		private Asset<Texture2D> _rippleShapeTexture;

		// Token: 0x04006B8E RID: 27534
		private bool _isWaveBufferDirty = true;

		// Token: 0x04006B8F RID: 27535
		private int _queuedSteps;

		// Token: 0x04006B90 RID: 27536
		private const int MAX_QUEUED_STEPS = 2;

		// Token: 0x020006FA RID: 1786
		private struct Ripple
		{
			// Token: 0x170004C9 RID: 1225
			// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x0062A000 File Offset: 0x00628200
			public Rectangle SourceRectangle
			{
				get
				{
					return WaterShaderData.Ripple.RIPPLE_SHAPE_SOURCE_RECTS[(int)this.Shape];
				}
			}

			// Token: 0x06003DBA RID: 15802 RVA: 0x0062A012 File Offset: 0x00628212
			public Ripple(Vector2 position, Color waveData, Vector2 size, RippleShape shape, float rotation)
			{
				this.Position = position;
				this.WaveData = waveData;
				this.Size = size;
				this.Shape = shape;
				this.Rotation = rotation;
			}

			// Token: 0x04006B91 RID: 27537
			private static readonly Rectangle[] RIPPLE_SHAPE_SOURCE_RECTS = new Rectangle[]
			{
				new Rectangle(0, 0, 0, 0),
				new Rectangle(1, 1, 62, 62),
				new Rectangle(1, 65, 62, 62)
			};

			// Token: 0x04006B92 RID: 27538
			public readonly Vector2 Position;

			// Token: 0x04006B93 RID: 27539
			public readonly Color WaveData;

			// Token: 0x04006B94 RID: 27540
			public readonly Vector2 Size;

			// Token: 0x04006B95 RID: 27541
			public readonly RippleShape Shape;

			// Token: 0x04006B96 RID: 27542
			public readonly float Rotation;
		}
	}
}
