using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.GameContent.Skies;
using Terraria.Graphics;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008CD RID: 2253
	public class NextHorizonRenderer : IHorizonRenderer
	{
		// Token: 0x060045C5 RID: 17861 RVA: 0x00656778 File Offset: 0x00654978
		private void LoadTextures()
		{
			if (NextHorizonRenderer._sunriseTextures != null)
			{
				return;
			}
			NextHorizonRenderer._sunriseTextures = new Asset<Texture2D>[]
			{
				Main.Assets.Request<Texture2D>("Images/Misc/Sunrise/Sunrise_Blue", 1),
				Main.Assets.Request<Texture2D>("Images/Misc/Sunrise/Sunrise_Violet", 1),
				Main.Assets.Request<Texture2D>("Images/Misc/Sunrise/Sunrise_Yellow", 1),
				Main.Assets.Request<Texture2D>("Images/Misc/Sunrise/Sunrise_Aluminum", 1)
			};
			NextHorizonRenderer._sunsetTextures = new Asset<Texture2D>[]
			{
				Main.Assets.Request<Texture2D>("Images/Misc/Sunset/Sunset_Blue", 1),
				Main.Assets.Request<Texture2D>("Images/Misc/Sunset/Sunset_Dark", 1),
				Main.Assets.Request<Texture2D>("Images/Misc/Sunset/Sunset_Pink", 1),
				Main.Assets.Request<Texture2D>("Images/Misc/Sunset/Sunset_Red", 1)
			};
			NextHorizonRenderer._sunflareGradientTexture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/colorgradient", 1);
			NextHorizonRenderer._sunflareGradientDitherTexture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/colorgradientdither", 1);
			NextHorizonRenderer._sunflarePointBlurryTexture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/Lens/PointBlurry", 1);
			NextHorizonRenderer._sunflarePointSharpTexture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/Lens/PointSharp", 1);
			NextHorizonRenderer._sunflare1Texture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/flare1", 1);
			NextHorizonRenderer._sunflare2Texture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/flare2", 1);
			NextHorizonRenderer._bokehTexture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/Lens/Flare1", 1);
			NextHorizonRenderer._spectraTexture = Main.Assets.Request<Texture2D>("Images/Misc/Sunflare/Lens/Flare2", 1);
		}

		// Token: 0x060045C6 RID: 17862 RVA: 0x006568E4 File Offset: 0x00654AE4
		private static Rectangle GetGradientRect()
		{
			int num = 400;
			int val = (int)((1.0 - Utils.GetLerpValue(40.0, Main.worldSurface, (double)(Main.screenPosition.Y / 16f), false)) * (double)num);
			int y = Math.Max(0, val) - num;
			return new Rectangle(0, y, Main.screenWidth, Main.screenHeight + num);
		}

		// Token: 0x060045C7 RID: 17863 RVA: 0x00656948 File Offset: 0x00654B48
		public void DrawHorizon()
		{
			if (!Main.ShouldDrawSurfaceBackground())
			{
				return;
			}
			this.LoadTextures();
			int sunriseSunsetTextureIndex = this.GetSunriseSunsetTextureIndex();
			Asset<Texture2D> asset = NextHorizonRenderer._sunriseTextures[sunriseSunsetTextureIndex % NextHorizonRenderer._sunriseTextures.Length];
			Asset<Texture2D> asset2 = NextHorizonRenderer._sunsetTextures[sunriseSunsetTextureIndex % NextHorizonRenderer._sunsetTextures.Length];
			float num;
			float num2;
			float num3;
			NextHorizonRenderer.GetVisibilities(out num, out num2, out num3);
			SpriteBatch spriteBatch = Main.spriteBatch;
			Rectangle gradientRect = NextHorizonRenderer.GetGradientRect();
			foreach (BackgroundGradientDrawer backgroundGradientDrawer in SunGradients.BackgroundDrawers)
			{
				backgroundGradientDrawer.Draw();
			}
			if (num2 != 0f)
			{
				spriteBatch.Draw(asset.Value, gradientRect, Color.White * num2);
			}
			if (num != 0f)
			{
				spriteBatch.Draw(asset2.Value, gradientRect, Color.White * num);
			}
		}

		// Token: 0x060045C8 RID: 17864 RVA: 0x00655217 File Offset: 0x00653417
		public float GetMoonStrength()
		{
			return Utils.Remap((float)Math.Abs(4 - Main.moonPhase), 0f, 4f, 0f, 1f, true);
		}

		// Token: 0x060045C9 RID: 17865 RVA: 0x00656A2C File Offset: 0x00654C2C
		public void DrawSurfaceLayer(int layerIndex)
		{
			if (!Main.ShouldDrawSurfaceBackground())
			{
				return;
			}
			this.LoadTextures();
			SpriteBatch spriteBatch = Main.spriteBatch;
			Rectangle gradientRect = NextHorizonRenderer.GetGradientRect();
			float num;
			float num2;
			float num3;
			NextHorizonRenderer.GetVisibilities(out num, out num2, out num3);
			int sunriseSunsetTextureIndex = this.GetSunriseSunsetTextureIndex();
			List<Color[]> sunrises = SunGradients.Sunrises;
			Color[] array = sunrises[sunriseSunsetTextureIndex % sunrises.Count];
			List<Color[]> sunsets = SunGradients.Sunsets;
			Color[] array2 = sunsets[sunriseSunsetTextureIndex % sunsets.Count];
			Color transparent = Color.Transparent;
			this.BlendColor(ref transparent, array2[0], num);
			this.BlendColor(ref transparent, array[0], num2);
			switch (layerIndex)
			{
			}
			Asset<Texture2D> asset = NextHorizonRenderer._sunriseTextures[sunriseSunsetTextureIndex % NextHorizonRenderer._sunriseTextures.Length];
			Asset<Texture2D> asset2 = NextHorizonRenderer._sunsetTextures[sunriseSunsetTextureIndex % NextHorizonRenderer._sunsetTextures.Length];
			TileBatch tileBatch = Main.tileBatch;
			if (layerIndex == 3)
			{
				float scale = 0.6f;
				float scale2 = 1f;
				spriteBatch.Draw(NextHorizonRenderer._sunflareGradientTexture.Value, gradientRect, null, array[0] * scale2 * num2 * scale, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 0f);
				spriteBatch.Draw(NextHorizonRenderer._sunflareGradientTexture.Value, gradientRect, null, array2[0] * scale2 * num * scale, 0f, Vector2.Zero, SpriteEffects.None, 0f);
			}
		}

		// Token: 0x060045CA RID: 17866 RVA: 0x00656BCF File Offset: 0x00654DCF
		private int GetSunriseSunsetTextureIndex()
		{
			return Main.HorizonPhase;
		}

		// Token: 0x060045CB RID: 17867 RVA: 0x00656BD8 File Offset: 0x00654DD8
		public void ModifyHorizonLight(ref Color color)
		{
			if (!Main.ShouldDrawSurfaceBackground())
			{
				return;
			}
			float opacity;
			float opacity2;
			float num;
			NextHorizonRenderer.GetVisibilities(out opacity, out opacity2, out num);
			int sunriseSunsetTextureIndex = this.GetSunriseSunsetTextureIndex();
			List<Color[]> sunrises = SunGradients.Sunrises;
			Color[] gradient = sunrises[sunriseSunsetTextureIndex % sunrises.Count];
			List<Color[]> sunsets = SunGradients.Sunsets;
			Color[] gradient2 = sunsets[sunriseSunsetTextureIndex % sunsets.Count];
			this.BlendColor(ref color, gradient2, opacity);
			this.BlendColor(ref color, gradient, opacity2);
		}

		// Token: 0x060045CC RID: 17868 RVA: 0x00656C48 File Offset: 0x00654E48
		public void DrawSun(Vector2 sunPosition)
		{
			float num;
			float num2;
			float num3;
			NextHorizonRenderer.GetVisibilities(out num, out num2, out num3);
			num *= num3;
			num2 *= num3;
			this.LoadTextures();
			Color value = new Color(255, 255, 255, 0);
			SpriteBatch spriteBatch = Main.spriteBatch;
			spriteBatch.Draw(NextHorizonRenderer._sunflare1Texture.Value, sunPosition, null, value * num * 0.75f, 0f, NextHorizonRenderer._sunflare1Texture.Size() / 2f, 3f, SpriteEffects.None, 0f);
			spriteBatch.Draw(NextHorizonRenderer._sunflare1Texture.Value, sunPosition, null, value * num * 0.35f, 0f, NextHorizonRenderer._sunflare1Texture.Size() / 2f, 2f, SpriteEffects.None, 0f);
			spriteBatch.Draw(NextHorizonRenderer._sunflare2Texture.Value, sunPosition, null, value * num2 * 0.7f * 0.5f, 0f, NextHorizonRenderer._sunflare2Texture.Size() / 2f, 2f, SpriteEffects.None, 0f);
			spriteBatch.Draw(NextHorizonRenderer._sunflare2Texture.Value, sunPosition, null, value * num2 * 0.3f * 0.5f, 0f, NextHorizonRenderer._sunflare2Texture.Size() / 2f, 1.5f, SpriteEffects.None, 0f);
			spriteBatch.Draw(NextHorizonRenderer._sunflare2Texture.Value, sunPosition, null, value * num2 * 0.2f * 0.5f, 0f, NextHorizonRenderer._sunflare2Texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}

		// Token: 0x060045CD RID: 17869 RVA: 0x00656E37 File Offset: 0x00655037
		private void BlendColor(ref Color color, Color[] gradient, float opacity)
		{
			this.BlendColor(ref color, gradient[gradient.Length / 2], opacity);
		}

		// Token: 0x060045CE RID: 17870 RVA: 0x00656E4C File Offset: 0x0065504C
		private void BlendColor(ref Color color, Color colorToChoose, float opacity)
		{
			if (opacity <= 0f)
			{
				return;
			}
			Color value = new Color((int)Math.Max(color.R, colorToChoose.R), (int)Math.Max(color.G, colorToChoose.G), (int)Math.Max(color.B, colorToChoose.B), (int)Math.Max(color.A, colorToChoose.A));
			color = Color.Lerp(color, value, opacity);
		}

		// Token: 0x060045CF RID: 17871 RVA: 0x00656EC4 File Offset: 0x006550C4
		private static void GetVisibilities(out float sunsetVisibility, out float sunriseVisibility, out float celestialVisibility)
		{
			sunsetVisibility = 1f;
			sunriseVisibility = 1f;
			celestialVisibility = NextHorizonRenderer.GetCelestialEffectPower();
			float num = 1f;
			num *= Main.atmo;
			float num2 = 1f - Main.cloudAlpha;
			num *= num2 * num2;
			num *= 1f - Main.SmoothedMushroomLightInfluence;
			sunriseVisibility *= num;
			sunsetVisibility *= num;
			double time = Main.time;
			double num3 = 54000.0;
			if (Main.dayTime)
			{
				float fromMin = 3600f;
				int num4 = 2700;
				float fromMax = 10800f;
				float num5 = -10800f;
				float num6 = -3600f;
				sunriseVisibility *= Utils.Remap((float)time, 0f, (float)num4, 0f, 1f, true) * Utils.Remap((float)time, fromMin, fromMax, 1f, 0f, true);
				float num7 = Utils.Remap((float)time, (float)num3 + num5, (float)num3 + num6, 0f, 1f, true);
				float num8 = Utils.Remap((float)time, (float)num3 + num6, (float)num3, 1f, 0f, true);
				sunsetVisibility *= num7 * num8 * num8;
				if (Main.eclipse)
				{
					sunsetVisibility = 0f;
					sunriseVisibility = 0f;
				}
			}
			else
			{
				sunriseVisibility = 0f;
				sunsetVisibility = 0f;
			}
			if (Main.gameMenu && WorldGen.drunkWorldGen)
			{
				sunsetVisibility = (sunriseVisibility = 0f);
			}
		}

		// Token: 0x060045D0 RID: 17872 RVA: 0x0065701A File Offset: 0x0065521A
		public void CloudsStart()
		{
			this._drawData.Clear();
		}

		// Token: 0x060045D1 RID: 17873 RVA: 0x00657028 File Offset: 0x00655228
		public void DrawCloud(float globalCloudAlpha, Cloud theCloud, int cloudPass, float cY)
		{
			Asset<Texture2D> asset = TextureAssets.Cloud[theCloud.type];
			Vector2 position = new Vector2(theCloud.position.X, cY) + asset.Size() / 2f;
			Color value = theCloud.cloudColor(Main.ColorOfTheSkies);
			this.OriginalColorsForCloud(theCloud, cloudPass, ref value);
			if (Main.atmo < 1f)
			{
				value *= Main.atmo;
			}
			this._drawData.Add(new DrawData(asset.Value, position, null, value * globalCloudAlpha, theCloud.rotation, asset.Size() / 2f, theCloud.scale, theCloud.spriteDir, 0f));
		}

		// Token: 0x060045D2 RID: 17874 RVA: 0x006570E8 File Offset: 0x006552E8
		private void OriginalColorsForCloud(Cloud theCloud, int cloudPass, ref Color cloudColor)
		{
			if (cloudPass == 1)
			{
				float num = theCloud.scale * 0.8f;
				float num2 = (theCloud.scale + 1f) / 2f * 0.9f;
				cloudColor.R = (byte)((float)cloudColor.R * num);
				cloudColor.G = (byte)((float)cloudColor.G * num2);
			}
		}

		// Token: 0x060045D3 RID: 17875 RVA: 0x00657140 File Offset: 0x00655340
		private void BetterColorsForClouds(Cloud theCloud, int cloudPass, ref Vector2 cloudDrawPosition, ref Color cloudColor)
		{
			float num = 0f;
			if (cloudPass != 1)
			{
				if (cloudPass == 2)
				{
					num = 0.35f;
				}
			}
			else
			{
				num = 0.7f;
			}
			if (Main.keyState.IsKeyDown(Keys.LeftShift))
			{
				num = 0f;
			}
			if (num > 0f)
			{
				float visibility;
				float visibility2;
				float num2;
				NextHorizonRenderer.GetVisibilities(out visibility, out visibility2, out num2);
				int sunriseSunsetTextureIndex = this.GetSunriseSunsetTextureIndex();
				List<Color[]> sunrises = SunGradients.Sunrises;
				Color[] gradient = sunrises[sunriseSunsetTextureIndex % sunrises.Count];
				List<Color[]> sunsets = SunGradients.Sunsets;
				Color[] gradient2 = sunsets[sunriseSunsetTextureIndex % sunsets.Count];
				float normalizedScreenHeight = cloudDrawPosition.Y / (float)Main.screenHeight;
				float alpha = theCloud.Alpha;
				this.BlendColorAlongGradientBasedOnHeight(ref cloudColor, visibility, normalizedScreenHeight, gradient2, alpha);
				this.BlendColorAlongGradientBasedOnHeight(ref cloudColor, visibility2, normalizedScreenHeight, gradient, alpha);
			}
		}

		// Token: 0x060045D4 RID: 17876 RVA: 0x00657208 File Offset: 0x00655408
		private void BlendColorAlongGradientBasedOnHeight(ref Color color, float visibility, float normalizedScreenHeight, Color[] gradient, float opacity)
		{
			float num = MathHelper.Clamp(normalizedScreenHeight * (float)gradient.Length, 0f, (float)(gradient.Length - 1));
			float num2 = num % 1f;
			int num3 = (int)Math.Floor((double)num);
			if (num2 == 0f || num3 == gradient.Length - 1)
			{
				this.BlendColor(ref color, gradient[num3] * opacity, visibility);
				return;
			}
			Color colorToChoose = Color.Lerp(gradient[num3], gradient[num3 + 1], num2) * opacity;
			this.BlendColor(ref color, colorToChoose, visibility);
		}

		// Token: 0x060045D5 RID: 17877 RVA: 0x00657290 File Offset: 0x00655490
		private static float GetCelestialEffectPower()
		{
			float num = 1800f;
			float num2 = 1800f;
			float toMax = 0f;
			if (Main.dayTime)
			{
				return Utils.Remap((float)Main.time, 0f, num * 2f, 0f, 1f, true) * Utils.Remap((float)Main.time, 54000f - num, 54000f, 1f, toMax, true);
			}
			return Utils.Remap((float)Main.time, 0f, num2 * 2f, 0f, 1f, true) * Utils.Remap((float)Main.time, 32400f - num2, 32400f, 1f, 0f, true);
		}

		// Token: 0x060045D6 RID: 17878 RVA: 0x00657340 File Offset: 0x00655540
		public void CloudsEnd()
		{
			if (this._drawData.Count == 0)
			{
				return;
			}
			Main.spriteBatch.End();
			SpriteDrawBuffer spriteBuffer = Main.spriteBuffer;
			foreach (DrawData drawData in this._drawData)
			{
				drawData.Draw(spriteBuffer);
			}
			MiscShaderData miscShaderData = GameShaders.Misc["HorizonClouds"];
			miscShaderData.UseSpriteTransformMatrix(new Matrix?(Main.LatestSurfaceBackgroundBeginner.transformMatrix));
			Color color;
			Color color2;
			HorizonHelper.GetCelestialBodyColors(out color, out color2);
			Color color3 = Main.dayTime ? color : color2;
			AuroraSky.ModifyTileColor(ref color3, 1f);
			miscShaderData.UseColor(color3);
			Vector2 celestialBodyPosition = NextHorizonRenderer.GetCelestialBodyPosition();
			float val;
			float val2;
			float num;
			NextHorizonRenderer.GetVisibilities(out val, out val2, out num);
			float num2 = Math.Max(val, val2) * num;
			if (!Main.dayTime)
			{
				num2 = Math.Max(num2, num * 0.15f);
			}
			num2 *= Utils.Clamp<float>(1f - Main.cloudBGAlpha, 0f, 1f);
			miscShaderData.UseShaderSpecificData(new Vector4(celestialBodyPosition.X, celestialBodyPosition.Y, num2, 0f));
			for (int i = 0; i < this._drawData.Count; i++)
			{
				miscShaderData.Apply(new DrawData?(this._drawData[i]));
				spriteBuffer.DrawSingle(i);
			}
			spriteBuffer.Unbind();
			Main.LatestSurfaceBackgroundBeginner.Begin(Main.spriteBatch);
		}

		// Token: 0x060045D7 RID: 17879 RVA: 0x006574CC File Offset: 0x006556CC
		private static Vector2 GetCelestialBodyPosition()
		{
			return Main.LastCelestialBodyPosition * Main.ScreenSize.ToVector2();
		}

		// Token: 0x060045D8 RID: 17880 RVA: 0x006574E4 File Offset: 0x006556E4
		public void DrawLensFlare()
		{
			if (!Main.ShouldDrawSurfaceBackground() || !Main.HorizonHelper.SunVisibilityEnabled)
			{
				return;
			}
			SpriteBatch spriteBatch = Main.spriteBatch;
			Vector2 celestialBodyPosition = NextHorizonRenderer.GetCelestialBodyPosition();
			Vector2 screenCenter = Main.ScreenSize.ToVector2() / 2f;
			float temporalIntensity;
			float temporalIntensity2;
			float celestialVisibility;
			NextHorizonRenderer.GetVisibilities(out temporalIntensity, out temporalIntensity2, out celestialVisibility);
			float num = this.AdjustIntensity(temporalIntensity2, celestialVisibility);
			float num2 = this.AdjustIntensity(temporalIntensity, celestialVisibility);
			if ((double)num <= 0.01 && (double)num2 <= 0.01)
			{
				return;
			}
			Main.LatestSurfaceBackgroundBeginner.Begin(spriteBatch, SpriteSortMode.Immediate);
			EffectPass effectPass = Main.pixelShader.CurrentTechnique.Passes[0];
			MiscShaderData miscShaderData = GameShaders.Misc["LensFlare"];
			miscShaderData.UseImage1(Main.HorizonHelper.SunVisibilityPixelTexture);
			miscShaderData.Apply(null);
			this.DrawSunriseFlare(spriteBatch, celestialBodyPosition, screenCenter, num);
			this.DrawSunsetFlare(spriteBatch, celestialBodyPosition, screenCenter, num2);
			spriteBatch.End();
			effectPass.Apply();
		}

		// Token: 0x060045D9 RID: 17881 RVA: 0x006575D8 File Offset: 0x006557D8
		private float AdjustIntensity(float temporalIntensity, float celestialVisibility)
		{
			float num = temporalIntensity * celestialVisibility;
			num *= num * num;
			int sunScorchCounter = Main.SceneMetrics.PerspectivePlayer.sunScorchCounter;
			if (sunScorchCounter > 0)
			{
				float num2 = Utils.GetLerpValue(0f, 300f, (float)sunScorchCounter, true);
				num2 = 1f - num2;
				num = 1f - num2 * num2;
				num *= celestialVisibility;
				num *= 5f;
			}
			return num;
		}

		// Token: 0x060045DA RID: 17882 RVA: 0x00657638 File Offset: 0x00655838
		private void DrawSunsetFlare(SpriteBatch spriteBatch, Vector2 sunPosition, Vector2 screenCenter, float intensity)
		{
			if (intensity <= 0.01f)
			{
				return;
			}
			this.LoadTextures();
			LensFlareElement lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointBlurryTexture;
			lensFlareElement.RepeatTimes = 3;
			lensFlareElement.DistanceStart = 0.33f;
			lensFlareElement.DistanceAlongIndex = 0.05f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.ScaleOverIndex = -0.04f;
			lensFlareElement.Color = new Color(43, 32, 0, 0) * 0.47058824f;
			lensFlareElement.IntensityOverIndex = -0.125f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointSharpTexture;
			lensFlareElement.RepeatTimes = 3;
			lensFlareElement.DistanceStart = 0.03f;
			lensFlareElement.DistanceAlongIndex = 0.05f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.ScaleOverIndex = 0.04f;
			lensFlareElement.Color = new Color(43, 32, 0, 0) * 0.47058824f;
			lensFlareElement.IntensityOverIndex = -0.125f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointBlurryTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.41f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.Color = new Color(255, 0, 65, 0) * 0.11764706f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._bokehTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.475f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.Color = new Color(255, 255, 255, 0) * 0.15686275f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._bokehTexture;
			lensFlareElement.RepeatTimes = 6;
			lensFlareElement.DistanceStart = 0.225f;
			lensFlareElement.DistanceAlongIndex = 0.04f;
			lensFlareElement.ScaleStart = 0.24f;
			lensFlareElement.ScaleOverIndex = -0.04f;
			lensFlareElement.Color = new Color(255, 255, 255, 0) * 0.078431375f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointBlurryTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.6f;
			lensFlareElement.ScaleStart = 1f;
			lensFlareElement.Color = new Color(255, 157, 0, 0) * 0.15686275f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._spectraTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.65f;
			lensFlareElement.ScaleStart = 0.4f;
			lensFlareElement.Rotation = 3.1415927f;
			lensFlareElement.Color = new Color(255, 255, 255, 0) * 0.039215688f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
		}

		// Token: 0x060045DB RID: 17883 RVA: 0x0065796C File Offset: 0x00655B6C
		private void DrawSunriseFlare(SpriteBatch spriteBatch, Vector2 sunPosition, Vector2 screenCenter, float intensity)
		{
			if (intensity <= 0.01f)
			{
				return;
			}
			this.LoadTextures();
			LensFlareElement lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointSharpTexture;
			lensFlareElement.RepeatTimes = 3;
			lensFlareElement.DistanceStart = 0.33f;
			lensFlareElement.DistanceAlongIndex = 0.05f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.ScaleOverIndex = -0.04f;
			lensFlareElement.Color = new Color(0, 32, 43, 0) * 0.47058824f;
			lensFlareElement.IntensityOverIndex = -0.125f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointSharpTexture;
			lensFlareElement.RepeatTimes = 3;
			lensFlareElement.DistanceStart = 0.03f;
			lensFlareElement.DistanceAlongIndex = 0.05f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.ScaleOverIndex = 0.04f;
			lensFlareElement.Color = new Color(0, 32, 43, 0) * 0.47058824f;
			lensFlareElement.IntensityOverIndex = -0.125f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointBlurryTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.41f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.Color = new Color(65, 0, 255, 0) * 0.11764706f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._bokehTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.525f;
			lensFlareElement.Rotation = 0.01f;
			lensFlareElement.ScaleStart = 0.3f;
			lensFlareElement.Color = new Color(255, 255, 255, 0) * 0.15686275f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._bokehTexture;
			lensFlareElement.RepeatTimes = 6;
			lensFlareElement.DistanceStart = 0.225f;
			lensFlareElement.DistanceAlongIndex = 0.04f;
			lensFlareElement.ScaleStart = 0.24f;
			lensFlareElement.ScaleOverIndex = -0.04f;
			lensFlareElement.Color = new Color(255, 255, 255, 0) * 0.078431375f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._sunflarePointBlurryTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.6f;
			lensFlareElement.ScaleStart = 1f;
			lensFlareElement.Color = new Color(0, 157, 255, 0) * 0.15686275f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
			lensFlareElement = default(LensFlareElement);
			lensFlareElement.Texture = NextHorizonRenderer._spectraTexture;
			lensFlareElement.RepeatTimes = 1;
			lensFlareElement.DistanceStart = 0.65f;
			lensFlareElement.ScaleStart = 0.38f;
			lensFlareElement.Rotation = 3.1415927f;
			lensFlareElement.Color = new Color(255, 255, 255, 0) * 0.039215688f;
			lensFlareElement.Draw(spriteBatch, sunPosition, screenCenter, intensity);
		}

		// Token: 0x04006FF0 RID: 28656
		private static Asset<Texture2D>[] _sunriseTextures;

		// Token: 0x04006FF1 RID: 28657
		private static Asset<Texture2D>[] _sunsetTextures;

		// Token: 0x04006FF2 RID: 28658
		private static Asset<Texture2D> _sunflareGradientTexture;

		// Token: 0x04006FF3 RID: 28659
		private static Asset<Texture2D> _sunflareGradientDitherTexture;

		// Token: 0x04006FF4 RID: 28660
		private static Asset<Texture2D> _sunflarePointBlurryTexture;

		// Token: 0x04006FF5 RID: 28661
		private static Asset<Texture2D> _sunflarePointSharpTexture;

		// Token: 0x04006FF6 RID: 28662
		private static Asset<Texture2D> _bokehTexture;

		// Token: 0x04006FF7 RID: 28663
		private static Asset<Texture2D> _spectraTexture;

		// Token: 0x04006FF8 RID: 28664
		private static Asset<Texture2D> _sunflare1Texture;

		// Token: 0x04006FF9 RID: 28665
		private static Asset<Texture2D> _sunflare2Texture;

		// Token: 0x04006FFA RID: 28666
		private List<DrawData> _drawData = new List<DrawData>(200);
	}
}
