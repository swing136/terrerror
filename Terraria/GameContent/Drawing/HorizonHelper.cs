using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008C4 RID: 2244
	public class HorizonHelper
	{
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06004579 RID: 17785 RVA: 0x00654D01 File Offset: 0x00652F01
		public bool SunVisibilityEnabled
		{
			get
			{
				return this._targetUpToDate;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600457A RID: 17786 RVA: 0x00654D09 File Offset: 0x00652F09
		public Texture2D SunVisibilityPixelTexture
		{
			get
			{
				return this._pixelTarget;
			}
		}

		// Token: 0x0600457C RID: 17788 RVA: 0x00654D64 File Offset: 0x00652F64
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

		// Token: 0x0600457D RID: 17789 RVA: 0x00654F18 File Offset: 0x00653118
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

		// Token: 0x0600457E RID: 17790 RVA: 0x00655142 File Offset: 0x00653342
		public static void GetCelestialBodyColors(out Color sunColor, out Color moonColor)
		{
			sunColor = new Color(255, 246, 204);
			moonColor = HorizonHelper.GetMoonColor() * HorizonHelper.GetMoonStrength();
		}

		// Token: 0x0600457F RID: 17791 RVA: 0x00655174 File Offset: 0x00653374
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

		// Token: 0x06004580 RID: 17792 RVA: 0x00655217 File Offset: 0x00653417
		public static float GetMoonStrength()
		{
			return Utils.Remap((float)Math.Abs(4 - Main.moonPhase), 0f, 4f, 0f, 1f, true);
		}

		// Token: 0x04006FD3 RID: 28627
		public static bool DebugSunVisibility = false;

		// Token: 0x04006FD4 RID: 28628
		private readonly int SampleAreaSize = 128;

		// Token: 0x04006FD5 RID: 28629
		private readonly int SmallTextureSize = 64;

		// Token: 0x04006FD6 RID: 28630
		private RenderTarget2D _tinyTarget;

		// Token: 0x04006FD7 RID: 28631
		private RenderTarget2D _pixelTarget;

		// Token: 0x04006FD8 RID: 28632
		private bool _targetUpToDate;

		// Token: 0x04006FD9 RID: 28633
		private BlendState _horizonBlendState = new BlendState
		{
			AlphaSourceBlend = Blend.Zero,
			AlphaDestinationBlend = Blend.InverseSourceAlpha,
			ColorSourceBlend = Blend.Zero,
			ColorDestinationBlend = Blend.InverseSourceAlpha
		};

		// Token: 0x04006FDA RID: 28634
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
