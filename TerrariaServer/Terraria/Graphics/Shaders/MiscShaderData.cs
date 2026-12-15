using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x0200045F RID: 1119
	public class MiscShaderData : ShaderData
	{
		// Token: 0x06002AB2 RID: 10930 RVA: 0x0058CD08 File Offset: 0x0058AF08
		public MiscShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x0058CD54 File Offset: 0x0058AF54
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

		// Token: 0x06002AB4 RID: 10932 RVA: 0x0058CE8C File Offset: 0x0058B08C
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

		// Token: 0x06002AB5 RID: 10933 RVA: 0x0058D185 File Offset: 0x0058B385
		public MiscShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x0058D195 File Offset: 0x0058B395
		public MiscShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x0058D1A4 File Offset: 0x0058B3A4
		public MiscShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x0058D1AE File Offset: 0x0058B3AE
		public MiscShaderData UseSamplerState(SamplerState state)
		{
			this._customSamplerState = state;
			return this;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x0058D1B8 File Offset: 0x0058B3B8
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

		// Token: 0x06002ABA RID: 10938 RVA: 0x0058D1DD File Offset: 0x0058B3DD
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

		// Token: 0x06002ABB RID: 10939 RVA: 0x0058D202 File Offset: 0x0058B402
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

		// Token: 0x06002ABC RID: 10940 RVA: 0x0058D227 File Offset: 0x0058B427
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

		// Token: 0x06002ABD RID: 10941 RVA: 0x0058D241 File Offset: 0x0058B441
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

		// Token: 0x06002ABE RID: 10942 RVA: 0x0058D25B File Offset: 0x0058B45B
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

		// Token: 0x06002ABF RID: 10943 RVA: 0x0058D275 File Offset: 0x0058B475
		private static bool IsPowerOfTwo(int n)
		{
			return (int)Math.Ceiling(Math.Log((double)n) / Math.Log(2.0)) == (int)Math.Floor(Math.Log((double)n) / Math.Log(2.0));
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x0058D2B1 File Offset: 0x0058B4B1
		public MiscShaderData UseOpacity(float alpha)
		{
			this._uOpacity = alpha;
			return this;
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x0058D2BB File Offset: 0x0058B4BB
		public MiscShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x0058D2CB File Offset: 0x0058B4CB
		public MiscShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x0058D2DA File Offset: 0x0058B4DA
		public MiscShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x0058D2E4 File Offset: 0x0058B4E4
		public MiscShaderData UseProjectionMatrix(bool doUse)
		{
			this._useProjectionMatrix = doUse;
			return this;
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x0058D2F0 File Offset: 0x0058B4F0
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

		// Token: 0x06002AC6 RID: 10950 RVA: 0x0058D3D8 File Offset: 0x0058B5D8
		public MiscShaderData UseSaturation(float saturation)
		{
			this._uSaturation = saturation;
			return this;
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x0058C663 File Offset: 0x0058A863
		public virtual MiscShaderData GetSecondaryShader(Entity entity)
		{
			return this;
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x0058D3E2 File Offset: 0x0058B5E2
		public MiscShaderData UseShaderSpecificData(Vector4 specificData)
		{
			this._shaderSpecificData = specificData;
			return this;
		}

		// Token: 0x04005BC2 RID: 23490
		private Vector3 _uColor = Vector3.One;

		// Token: 0x04005BC3 RID: 23491
		private Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005BC4 RID: 23492
		private float _uSaturation = 1f;

		// Token: 0x04005BC5 RID: 23493
		private float _uOpacity = 1f;

		// Token: 0x04005BC6 RID: 23494
		private Asset<Texture2D> _uImage0;

		// Token: 0x04005BC7 RID: 23495
		private Asset<Texture2D> _uImage1;

		// Token: 0x04005BC8 RID: 23496
		private Asset<Texture2D> _uImage2;

		// Token: 0x04005BC9 RID: 23497
		private Texture _uImage0Tex;

		// Token: 0x04005BCA RID: 23498
		private Texture _uImage1Tex;

		// Token: 0x04005BCB RID: 23499
		private Texture _uImage2Tex;

		// Token: 0x04005BCC RID: 23500
		private bool _useProjectionMatrix;

		// Token: 0x04005BCD RID: 23501
		private Vector4 _shaderSpecificData = Vector4.Zero;

		// Token: 0x04005BCE RID: 23502
		private SamplerState _customSamplerState;

		// Token: 0x04005BCF RID: 23503
		private Matrix? _transformMatrix;

		// Token: 0x04005BD0 RID: 23504
		private Effect _effect;

		// Token: 0x04005BD1 RID: 23505
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005BD2 RID: 23506
		private ShaderData.EffectParameter<float> uSaturation;

		// Token: 0x04005BD3 RID: 23507
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005BD4 RID: 23508
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005BD5 RID: 23509
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005BD6 RID: 23510
		private ShaderData.EffectParameter<Vector4> uShaderSpecificData;

		// Token: 0x04005BD7 RID: 23511
		private ShaderData.EffectParameter<Vector4> uSourceRect;

		// Token: 0x04005BD8 RID: 23512
		private ShaderData.EffectParameter<Vector2> uDrawPosition;

		// Token: 0x04005BD9 RID: 23513
		private ShaderData.EffectParameter<Vector2> uImageSize0;

		// Token: 0x04005BDA RID: 23514
		private ShaderData.EffectParameter<Vector2> uImageSize1;

		// Token: 0x04005BDB RID: 23515
		private ShaderData.EffectParameter<Vector2> uImageSize2;

		// Token: 0x04005BDC RID: 23516
		private ShaderData.EffectParameter<Matrix> MatrixTransform;
	}
}
