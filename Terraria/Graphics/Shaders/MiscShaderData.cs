using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000480 RID: 1152
	public class MiscShaderData : ShaderData
	{
		// Token: 0x06002C6F RID: 11375 RVA: 0x0059D428 File Offset: 0x0059B628
		public MiscShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x0059D474 File Offset: 0x0059B674
		private void CheckCachedParameters()
		{
			if (this._effect != null && this._effect == base.Shader)
			{
				return;
			}
			this._effect = base.Shader;
			this.uColor = base.Shader.GetParameter("uColor");
			this.uSaturation = base.Shader.GetParameter("uSaturation");
			this.uSecondaryColor = base.Shader.GetParameter("uSecondaryColor");
			this.uTime = base.Shader.GetParameter("uTime");
			this.uOpacity = base.Shader.GetParameter("uOpacity");
			this.uShaderSpecificData = base.Shader.GetParameter("uShaderSpecificData");
			this.uSourceRect = base.Shader.GetParameter("uSourceRect");
			this.uDrawPosition = base.Shader.GetParameter("uDrawPosition");
			this.uImageSize0 = base.Shader.GetParameter("uImageSize0");
			this.uImageSize1 = base.Shader.GetParameter("uImageSize1");
			this.uImageSize2 = base.Shader.GetParameter("uImageSize2");
			this.MatrixTransform = base.Shader.GetParameter("MatrixTransform");
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x0059D5AC File Offset: 0x0059B7AC
		public virtual void Apply(DrawData? drawData = null)
		{
			this.CheckCachedParameters();
			this.uColor.SetValue(this._uColor);
			this.uSaturation.SetValue(this._uSaturation);
			this.uSecondaryColor.SetValue(this._uSecondaryColor);
			this.uTime.SetValue(Main.GlobalTimeWrappedHourly);
			this.uOpacity.SetValue(this._uOpacity);
			this.uShaderSpecificData.SetValue(this._shaderSpecificData);
			if (drawData != null)
			{
				DrawData value = drawData.Value;
				Vector4 zero = Vector4.Zero;
				if (drawData.Value.sourceRect != null)
				{
					zero = new Vector4((float)value.sourceRect.Value.X, (float)value.sourceRect.Value.Y, (float)value.sourceRect.Value.Width, (float)value.sourceRect.Value.Height);
				}
				this.uSourceRect.SetValue(zero);
				this.uDrawPosition.SetValue(value.position);
				this.uImageSize0.SetValue(new Vector2((float)value.texture.Width, (float)value.texture.Height));
			}
			else
			{
				this.uSourceRect.SetValue(new Vector4(0f, 0f, 4f, 4f));
			}
			SamplerState value2 = SamplerState.LinearWrap;
			if (this._customSamplerState != null)
			{
				value2 = this._customSamplerState;
			}
			Texture texture = (this._uImage0 != null) ? this._uImage0.Value : this._uImage0Tex;
			if (texture != null)
			{
				Main.graphics.GraphicsDevice.Textures[0] = texture;
				Main.graphics.GraphicsDevice.SamplerStates[0] = value2;
				if (texture is Texture2D)
				{
					this.uImageSize0.SetValue(((Texture2D)texture).Size());
				}
			}
			texture = ((this._uImage1 != null) ? this._uImage1.Value : this._uImage1Tex);
			if (texture != null)
			{
				Main.graphics.GraphicsDevice.Textures[1] = texture;
				Main.graphics.GraphicsDevice.SamplerStates[1] = value2;
				if (texture is Texture2D)
				{
					this.uImageSize1.SetValue(((Texture2D)texture).Size());
				}
			}
			texture = ((this._uImage2 != null) ? this._uImage2.Value : this._uImage2Tex);
			if (texture != null)
			{
				Main.graphics.GraphicsDevice.Textures[2] = texture;
				Main.graphics.GraphicsDevice.SamplerStates[2] = value2;
				if (texture is Texture2D)
				{
					this.uImageSize2.SetValue(((Texture2D)texture).Size());
				}
			}
			if (this._useProjectionMatrix)
			{
				this.MatrixTransform.SetValue(Main.GameViewMatrix.NormalizedTransformationMatrix);
			}
			if (this._transformMatrix != null)
			{
				this.MatrixTransform.SetValue(this._transformMatrix.Value);
			}
			base.Apply();
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x0059D8A5 File Offset: 0x0059BAA5
		public MiscShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x0059D8B5 File Offset: 0x0059BAB5
		public MiscShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x0059D8C4 File Offset: 0x0059BAC4
		public MiscShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x0059D8CE File Offset: 0x0059BACE
		public MiscShaderData UseSamplerState(SamplerState state)
		{
			this._customSamplerState = state;
			return this;
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x0059D8D8 File Offset: 0x0059BAD8
		public MiscShaderData UseImage0(string path)
		{
			if (Main.dedServ)
			{
				return this;
			}
			this._uImage0Tex = null;
			this._uImage0 = Main.Assets.Request<Texture2D>(path, 1);
			return this;
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x0059D8FD File Offset: 0x0059BAFD
		public MiscShaderData UseImage1(string path)
		{
			if (Main.dedServ)
			{
				return this;
			}
			this._uImage1Tex = null;
			this._uImage1 = Main.Assets.Request<Texture2D>(path, 1);
			return this;
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x0059D922 File Offset: 0x0059BB22
		public MiscShaderData UseImage2(string path)
		{
			if (Main.dedServ)
			{
				return this;
			}
			this._uImage2Tex = null;
			this._uImage2 = Main.Assets.Request<Texture2D>(path, 1);
			return this;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x0059D947 File Offset: 0x0059BB47
		public MiscShaderData UseImage0(Texture texture)
		{
			if (Main.dedServ)
			{
				return this;
			}
			this._uImage0Tex = texture;
			this._uImage0 = null;
			return this;
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x0059D961 File Offset: 0x0059BB61
		public MiscShaderData UseImage1(Texture texture)
		{
			if (Main.dedServ)
			{
				return this;
			}
			this._uImage1Tex = texture;
			this._uImage1 = null;
			return this;
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x0059D97B File Offset: 0x0059BB7B
		public MiscShaderData UseImage2(Texture texture)
		{
			if (Main.dedServ)
			{
				return this;
			}
			this._uImage2Tex = texture;
			this._uImage2 = null;
			return this;
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x0059D995 File Offset: 0x0059BB95
		private static bool IsPowerOfTwo(int n)
		{
			return (int)Math.Ceiling(Math.Log((double)n) / Math.Log(2.0)) == (int)Math.Floor(Math.Log((double)n) / Math.Log(2.0));
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x0059D9D1 File Offset: 0x0059BBD1
		public MiscShaderData UseOpacity(float alpha)
		{
			this._uOpacity = alpha;
			return this;
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x0059D9DB File Offset: 0x0059BBDB
		public MiscShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x0059D9EB File Offset: 0x0059BBEB
		public MiscShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x0059D9FA File Offset: 0x0059BBFA
		public MiscShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x0059DA04 File Offset: 0x0059BC04
		public MiscShaderData UseProjectionMatrix(bool doUse)
		{
			this._useProjectionMatrix = doUse;
			return this;
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x0059DA10 File Offset: 0x0059BC10
		public MiscShaderData UseSpriteTransformMatrix(Matrix? transform)
		{
			if (transform == null)
			{
				this._transformMatrix = null;
				return this;
			}
			Viewport viewport = Main.graphics.GraphicsDevice.Viewport;
			float num = (viewport.Width > 0) ? (1f / (float)viewport.Width) : 0f;
			float num2 = (viewport.Height > 0) ? (-1f / (float)viewport.Height) : 0f;
			Matrix matrix = new Matrix
			{
				M11 = num * 2f,
				M22 = num2 * 2f,
				M33 = 1f,
				M44 = 1f,
				M41 = -1f - num,
				M42 = 1f - num2
			};
			this._transformMatrix = new Matrix?(transform.Value * matrix);
			return this;
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x0059DAF8 File Offset: 0x0059BCF8
		public MiscShaderData UseSaturation(float saturation)
		{
			this._uSaturation = saturation;
			return this;
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x0059DB02 File Offset: 0x0059BD02
		public virtual MiscShaderData GetSecondaryShader(Entity entity)
		{
			return this;
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x0059DB05 File Offset: 0x0059BD05
		public MiscShaderData UseShaderSpecificData(Vector4 specificData)
		{
			this._shaderSpecificData = specificData;
			return this;
		}

		// Token: 0x04005D0C RID: 23820
		private Vector3 _uColor = Vector3.One;

		// Token: 0x04005D0D RID: 23821
		private Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005D0E RID: 23822
		private float _uSaturation = 1f;

		// Token: 0x04005D0F RID: 23823
		private float _uOpacity = 1f;

		// Token: 0x04005D10 RID: 23824
		private Asset<Texture2D> _uImage0;

		// Token: 0x04005D11 RID: 23825
		private Asset<Texture2D> _uImage1;

		// Token: 0x04005D12 RID: 23826
		private Asset<Texture2D> _uImage2;

		// Token: 0x04005D13 RID: 23827
		private Texture _uImage0Tex;

		// Token: 0x04005D14 RID: 23828
		private Texture _uImage1Tex;

		// Token: 0x04005D15 RID: 23829
		private Texture _uImage2Tex;

		// Token: 0x04005D16 RID: 23830
		private bool _useProjectionMatrix;

		// Token: 0x04005D17 RID: 23831
		private Vector4 _shaderSpecificData = Vector4.Zero;

		// Token: 0x04005D18 RID: 23832
		private SamplerState _customSamplerState;

		// Token: 0x04005D19 RID: 23833
		private Matrix? _transformMatrix;

		// Token: 0x04005D1A RID: 23834
		private Effect _effect;

		// Token: 0x04005D1B RID: 23835
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005D1C RID: 23836
		private ShaderData.EffectParameter<float> uSaturation;

		// Token: 0x04005D1D RID: 23837
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005D1E RID: 23838
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005D1F RID: 23839
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005D20 RID: 23840
		private ShaderData.EffectParameter<Vector4> uShaderSpecificData;

		// Token: 0x04005D21 RID: 23841
		private ShaderData.EffectParameter<Vector4> uSourceRect;

		// Token: 0x04005D22 RID: 23842
		private ShaderData.EffectParameter<Vector2> uDrawPosition;

		// Token: 0x04005D23 RID: 23843
		private ShaderData.EffectParameter<Vector2> uImageSize0;

		// Token: 0x04005D24 RID: 23844
		private ShaderData.EffectParameter<Vector2> uImageSize1;

		// Token: 0x04005D25 RID: 23845
		private ShaderData.EffectParameter<Vector2> uImageSize2;

		// Token: 0x04005D26 RID: 23846
		private ShaderData.EffectParameter<Matrix> MatrixTransform;
	}
}
