using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Shaders;
using Terraria.Utilities.Terraria.Utilities;

namespace Terraria.Graphics
{
	// Token: 0x0200045A RID: 1114
	public struct StormLightningDrawer
	{
		// Token: 0x06002B8E RID: 11150 RVA: 0x005961C0 File Offset: 0x005943C0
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

		// Token: 0x06002B8F RID: 11151 RVA: 0x00596337 File Offset: 0x00594537
		private static float WaveTransition(float progressOnStrip, float waveProgress, float transitionLength, float from, float to)
		{
			return Utils.Remap(progressOnStrip, MathHelper.Lerp(-transitionLength, 1f, waveProgress), MathHelper.Lerp(0f, 1f + transitionLength, waveProgress), to, from, true);
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x00596364 File Offset: 0x00594564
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

		// Token: 0x06002B91 RID: 11153 RVA: 0x0059641C File Offset: 0x0059461C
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

		// Token: 0x04005C33 RID: 23603
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04005C34 RID: 23604
		private float _width;

		// Token: 0x04005C35 RID: 23605
		private Color _color;

		// Token: 0x04005C36 RID: 23606
		private bool _isMainBolt;

		// Token: 0x04005C37 RID: 23607
		private float _progress;

		// Token: 0x04005C38 RID: 23608
		private FloatRange _progressRange;

		// Token: 0x04005C39 RID: 23609
		private bool _taperEnd;

		// Token: 0x04005C3A RID: 23610
		private StormLightningDrawer.AnimParams _anim;

		// Token: 0x04005C3B RID: 23611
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

		// Token: 0x04005C3C RID: 23612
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

		// Token: 0x0200045B RID: 1115
		public struct AnimParams
		{
			// Token: 0x04005C3D RID: 23613
			public float InitialOpacity;

			// Token: 0x04005C3E RID: 23614
			public float FadeStartProgress;

			// Token: 0x04005C3F RID: 23615
			public float FadeMidProgress;

			// Token: 0x04005C40 RID: 23616
			public float FadeEndProgress;

			// Token: 0x04005C41 RID: 23617
			public float FinalOpacity;

			// Token: 0x04005C42 RID: 23618
			public float WaveTransitionLength;

			// Token: 0x04005C43 RID: 23619
			public float WaveTransitionInDuration;

			// Token: 0x04005C44 RID: 23620
			public float WaveTransitionOutDuration;
		}
	}
}
