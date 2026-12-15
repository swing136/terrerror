using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008EE RID: 2286
	public class HorizonHelper
	{
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06004665 RID: 18021 RVA: 0x00673392 File Offset: 0x00671592
		public bool SunVisibilityEnabled
		{
			get
			{
				return this._targetUpToDate;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06004666 RID: 18022 RVA: 0x0067339A File Offset: 0x0067159A
		public Texture2D SunVisibilityPixelTexture
		{
			get
			{
				return this._pixelTarget;
			}
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x006733F4 File Offset: 0x006715F4
		public void UpdateSunVisibility(RenderTarget2D bigTarget)
		{
			this._targetUpToDate = false;
			if (!Main.ForegroundSunlightEffects || bigTarget == null)
			{
				return;
			}
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
			if (this._tinyTarget == null || this._tinyTarget.IsContentLost)
			{
				this._tinyTarget = new RenderTarget2D(graphicsDevice, this.SmallTextureSize, this.SmallTextureSize, true, SurfaceFormat.Alpha8, DepthFormat.None);
			}
			if (this._pixelTarget == null || this._pixelTarget.IsContentLost)
			{
				this._pixelTarget = new RenderTarget2D(graphicsDevice, 1, 1, false, SurfaceFormat.Alpha8, DepthFormat.None);
			}
			Rectangle rectangle = Utils.CenteredRectangle(Main.ReverseGravitySupport(Main.LastCelestialBodyPosition * Main.ScreenSize.ToVector2(), 0f), new Vector2((float)this.SampleAreaSize) * Main.BackgroundViewMatrix.RenderZoom);
			if (HorizonHelper.DebugSunVisibility)
			{
				this.Test_DrawSmallTarget(bigTarget, rectangle);
			}
			graphicsDevice.SetRenderTarget(this._tinyTarget);
			graphicsDevice.Clear(Color.Transparent);
			Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
			Main.spriteBatch.Draw(bigTarget, this._tinyTarget.Bounds, new Rectangle?(rectangle), Color.White);
			Main.spriteBatch.End();
			graphicsDevice.SetRenderTarget(this._pixelTarget);
			graphicsDevice.Clear(Color.White);
			Main.spriteBatch.Begin(SpriteSortMode.Immediate, this._horizonBlendState, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
			Main.spriteBatch.Draw(this._tinyTarget, this._pixelTarget.Bounds, Color.White);
			Main.spriteBatch.End();
			graphicsDevice.SetRenderTarget(null);
			this._targetUpToDate = true;
			TimeLogger.SunVisibility.AddTime(fromTimestamp);
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x006735A8 File Offset: 0x006717A8
		private void Test_DrawSmallTarget(RenderTarget2D bigTarget, Rectangle sunSampleRect)
		{
			GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
			graphicsDevice.SetRenderTarget(bigTarget);
			Main.spriteBatch.Begin(SpriteSortMode.Immediate, new BlendState
			{
				ColorDestinationBlend = Blend.Zero,
				ColorSourceBlend = Blend.SourceAlpha,
				AlphaDestinationBlend = Blend.Zero,
				AlphaSourceBlend = Blend.SourceAlpha
			}, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
			Main.spriteBatch.Draw(this._tinyTarget, new Rectangle(0, 0, sunSampleRect.Width, sunSampleRect.Height), Color.White);
			Main.spriteBatch.End();
			Main.spriteBatch.Begin();
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(sunSampleRect.Left, sunSampleRect.Top, 1, sunSampleRect.Height), Color.Red);
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(sunSampleRect.Right, sunSampleRect.Top, 1, sunSampleRect.Height), Color.Red);
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(sunSampleRect.Left, sunSampleRect.Top, sunSampleRect.Width, 1), Color.Red);
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(sunSampleRect.Left, sunSampleRect.Bottom, sunSampleRect.Width, 1), Color.Red);
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(sunSampleRect.Width, 0, 1, sunSampleRect.Height), Color.Red);
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, sunSampleRect.Height, sunSampleRect.Width, 1), Color.Red);
			byte[] array = new byte[1];
			this._pixelTarget.GetData<byte>(array);
			float num = (float)array[0] / 255f;
			Utils.DrawBorderString(Main.spriteBatch, string.Format("{0:F3}", num), new Vector2(10f, (float)(sunSampleRect.Height + 20)), Color.White, 1f, 0f, 0f, -1);
			Main.spriteBatch.End();
			graphicsDevice.SetRenderTarget(null);
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x006737D2 File Offset: 0x006719D2
		public static void GetCelestialBodyColors(out Color sunColor, out Color moonColor)
		{
			sunColor = new Color(255, 246, 204);
			moonColor = HorizonHelper.GetMoonColor() * HorizonHelper.GetMoonStrength();
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x00673804 File Offset: 0x00671A04
		private static Color GetMoonColor()
		{
			Color result = new Color(230, 235, 255);
			int num = Main.moonType;
			if (!TextureAssets.Moon.IndexInRange(num))
			{
				num = Utils.Clamp<int>(num, 0, 8);
			}
			result = HorizonHelper.MoonColors[num];
			if (Main.pumpkinMoon)
			{
				result = new Color(255, 225, 180);
			}
			if (Main.snowMoon)
			{
				result = new Color(220, 220, 255);
			}
			if (WorldGen.drunkWorldGen)
			{
				result = new Color(255, 255, 255);
			}
			return result;
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x006738A7 File Offset: 0x00671AA7
		public static float GetMoonStrength()
		{
			return Utils.Remap((float)Math.Abs(4 - Main.moonPhase), 0f, 4f, 0f, 1f, true);
		}

		// Token: 0x04007116 RID: 28950
		public static bool DebugSunVisibility = false;

		// Token: 0x04007117 RID: 28951
		private readonly int SampleAreaSize = 128;

		// Token: 0x04007118 RID: 28952
		private readonly int SmallTextureSize = 64;

		// Token: 0x04007119 RID: 28953
		private RenderTarget2D _tinyTarget;

		// Token: 0x0400711A RID: 28954
		private RenderTarget2D _pixelTarget;

		// Token: 0x0400711B RID: 28955
		private bool _targetUpToDate;

		// Token: 0x0400711C RID: 28956
		private BlendState _horizonBlendState = new BlendState
		{
			AlphaSourceBlend = Blend.Zero,
			AlphaDestinationBlend = Blend.InverseSourceAlpha,
			ColorSourceBlend = Blend.Zero,
			ColorDestinationBlend = Blend.InverseSourceAlpha
		};

		// Token: 0x0400711D RID: 28957
		private static Color[] MoonColors = new Color[]
		{
			new Color(230, 235, 255),
			new Color(250, 235, 160),
			new Color(230, 255, 230),
			new Color(160, 240, 255),
			new Color(180, 255, 255),
			new Color(230, 255, 230),
			new Color(255, 180, 255),
			new Color(255, 200, 180),
			new Color(225, 180, 255)
		};
	}
}
