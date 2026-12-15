using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Shaders;
using Terraria.Utilities.Terraria.Utilities;

namespace Terraria.Graphics
{
	// Token: 0x02000446 RID: 1094
	public struct StormLightningDrawer
	{
		// Token: 0x06002A0D RID: 10765 RVA: 0x005894D0 File Offset: 0x005876D0
		public void Draw(Vector2[] positions, float[] rotations, float width, Color color, float progress, bool isMainBolt, FloatRange progressRange, float intensity, StormLightningDrawer.AnimParams animParams, Vector2 offset = default(Vector2))
		{
			this._width = width;
			this._color = color;
			this._isMainBolt = isMainBolt;
			this._progress = progress;
			this._progressRange = progressRange;
			this._anim = animParams;
			this._taperEnd = (this._progressRange.Maximum < 1f);
			MiscShaderData miscShaderData = GameShaders.Misc["StormLightning"];
			miscShaderData.UseSaturation(intensity);
			miscShaderData.UseOpacity(Utils.Remap(this._progress, this._anim.FadeStartProgress, this._anim.FadeMidProgress, this._anim.InitialOpacity, 1f, true) * Utils.Remap(this._progress, this._anim.FadeMidProgress, this._anim.FadeEndProgress, 1f, this._anim.FinalOpacity, true));
			miscShaderData.Apply(null);
			StormLightningDrawer._vertexStrip.PrepareStrip(positions, rotations, new VertexStrip.StripColorFunction(this.StripColors), new VertexStrip.StripHalfWidthFunction(this.StripWidth), -Main.screenPosition + offset, null, false);
			StormLightningDrawer._vertexStrip.DrawTrail();
			Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x00589647 File Offset: 0x00587847
		private static float WaveTransition(float progressOnStrip, float waveProgress, float transitionLength, float from, float to)
		{
			return Utils.Remap(progressOnStrip, MathHelper.Lerp(-transitionLength, 1f, waveProgress), MathHelper.Lerp(0f, 1f + transitionLength, waveProgress), to, from, true);
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x00589674 File Offset: 0x00587874
		private Color StripColors(float progressOnStrip)
		{
			progressOnStrip = this._progressRange.Lerp(progressOnStrip);
			float waveProgress = Utils.Remap(this._progress, 0f, this._anim.WaveTransitionInDuration, 0f, 1f, true);
			float num = StormLightningDrawer.WaveTransition(progressOnStrip, waveProgress, this._anim.WaveTransitionLength, 0f, 1f);
			float waveProgress2 = Utils.Remap(this._progress, 1f - this._anim.WaveTransitionOutDuration, 1f, 0f, 1f, true);
			float num2 = StormLightningDrawer.WaveTransition(progressOnStrip, waveProgress2, this._anim.WaveTransitionLength, 1f, 0f);
			float scale = num * num2;
			return this._color * scale;
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x0058972C File Offset: 0x0058792C
		private float StripWidth(float progressOnStrip)
		{
			progressOnStrip = this._progressRange.Lerp(progressOnStrip);
			float num = this._width;
			num *= Utils.Remap(progressOnStrip, 0.5f, 1f, 1f, 0.5f, true);
			num *= Utils.Remap(this._progress, 0.5f, 1f, 1f, 0.5f, true);
			if (this._taperEnd)
			{
				num *= Utils.Remap(this._progressRange.Maximum - progressOnStrip, 0.1f, 0f, 1f, this._isMainBolt ? 0.5f : 0f, true);
			}
			return num;
		}

		// Token: 0x04005B2C RID: 23340
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04005B2D RID: 23341
		private float _width;

		// Token: 0x04005B2E RID: 23342
		private Color _color;

		// Token: 0x04005B2F RID: 23343
		private bool _isMainBolt;

		// Token: 0x04005B30 RID: 23344
		private float _progress;

		// Token: 0x04005B31 RID: 23345
		private FloatRange _progressRange;

		// Token: 0x04005B32 RID: 23346
		private bool _taperEnd;

		// Token: 0x04005B33 RID: 23347
		private StormLightningDrawer.AnimParams _anim;

		// Token: 0x04005B34 RID: 23348
		public static StormLightningDrawer.AnimParams DefaultAnim = new StormLightningDrawer.AnimParams
		{
			InitialOpacity = 0.5f,
			FadeStartProgress = 0.1f,
			FadeMidProgress = 0.25f,
			FadeEndProgress = 0.75f,
			FinalOpacity = 0f,
			WaveTransitionLength = 0.5f,
			WaveTransitionInDuration = 0.15f,
			WaveTransitionOutDuration = 0.75f
		};

		// Token: 0x04005B35 RID: 23349
		public static StormLightningDrawer.AnimParams ArcSurge = new StormLightningDrawer.AnimParams
		{
			InitialOpacity = 0.5f,
			FadeStartProgress = 0.1f,
			FadeMidProgress = 0.4f,
			FadeEndProgress = 1f,
			FinalOpacity = 0.3f,
			WaveTransitionLength = 0.3f,
			WaveTransitionInDuration = 0.3f,
			WaveTransitionOutDuration = 0.5f
		};

		// Token: 0x02000447 RID: 1095
		public struct AnimParams
		{
			// Token: 0x04005B36 RID: 23350
			public float InitialOpacity;

			// Token: 0x04005B37 RID: 23351
			public float FadeStartProgress;

			// Token: 0x04005B38 RID: 23352
			public float FadeMidProgress;

			// Token: 0x04005B39 RID: 23353
			public float FadeEndProgress;

			// Token: 0x04005B3A RID: 23354
			public float FinalOpacity;

			// Token: 0x04005B3B RID: 23355
			public float WaveTransitionLength;

			// Token: 0x04005B3C RID: 23356
			public float WaveTransitionInDuration;

			// Token: 0x04005B3D RID: 23357
			public float WaveTransitionOutDuration;
		}
	}
}
