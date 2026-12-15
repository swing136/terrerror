using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000481 RID: 1153
	public class HairShaderData : ShaderData
	{
		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06002C86 RID: 11398 RVA: 0x0059DB0F File Offset: 0x0059BD0F
		public bool ShaderDisabled
		{
			get
			{
				return this._shaderDisabled;
			}
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x0059DB18 File Offset: 0x0059BD18
		public HairShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x0059DB64 File Offset: 0x0059BD64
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
			this.uDirection = base.Shader.GetParameter("uDirection");
			this.uSourceRect = base.Shader.GetParameter("uSourceRect");
			this.uDrawPosition = base.Shader.GetParameter("uDrawPosition");
			this.uTargetPosition = base.Shader.GetParameter("uTargetPosition");
			this.uImageSize0 = base.Shader.GetParameter("uImageSize0");
			this.uImageSize1 = base.Shader.GetParameter("uImageSize1");
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x0059DC88 File Offset: 0x0059BE88
		public virtual void Apply(Player player, DrawData? drawData = null)
		{
			if (this._shaderDisabled)
			{
				return;
			}
			this.CheckCachedParameters();
			this.uColor.SetValue(this._uColor);
			this.uSaturation.SetValue(this._uSaturation);
			this.uSecondaryColor.SetValue(this._uSecondaryColor);
			this.uTime.SetValue(Main.GlobalTimeWrappedHourly);
			this.uOpacity.SetValue(this._uOpacity);
			this.uTargetPosition.SetValue(this._uTargetPosition);
			if (drawData != null)
			{
				DrawData value = drawData.Value;
				Vector4 value2 = new Vector4((float)value.sourceRect.Value.X, (float)value.sourceRect.Value.Y, (float)value.sourceRect.Value.Width, (float)value.sourceRect.Value.Height);
				this.uSourceRect.SetValue(value2);
				this.uDrawPosition.SetValue(value.position);
				this.uImageSize0.SetValue(new Vector2((float)value.texture.Width, (float)value.texture.Height));
			}
			else
			{
				this.uSourceRect.SetValue(new Vector4(0f, 0f, 4f, 4f));
			}
			if (this._uImage != null)
			{
				Main.graphics.GraphicsDevice.Textures[1] = this._uImage.Value;
				this.uImageSize1.SetValue(new Vector2((float)this._uImage.Width(), (float)this._uImage.Height()));
			}
			if (player != null)
			{
				this.uDirection.SetValue((float)player.direction);
			}
			this.Apply();
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x0059DE42 File Offset: 0x0059C042
		public virtual Color GetColor(Player player, Color lightColor)
		{
			return new Color(lightColor.ToVector4() * player.hairColor.ToVector4());
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x0059DE60 File Offset: 0x0059C060
		public HairShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x0059DE70 File Offset: 0x0059C070
		public HairShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x0059DE7F File Offset: 0x0059C07F
		public HairShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x0059DE89 File Offset: 0x0059C089
		public HairShaderData UseImage(string path)
		{
			if (!Main.dedServ)
			{
				this._uImage = Main.Assets.Request<Texture2D>(path, 1);
			}
			return this;
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x0059DEA5 File Offset: 0x0059C0A5
		public HairShaderData UseOpacity(float alpha)
		{
			this._uOpacity = alpha;
			return this;
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x0059DEAF File Offset: 0x0059C0AF
		public HairShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x0059DEBF File Offset: 0x0059C0BF
		public HairShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x0059DECE File Offset: 0x0059C0CE
		public HairShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x0059DED8 File Offset: 0x0059C0D8
		public HairShaderData UseSaturation(float saturation)
		{
			this._uSaturation = saturation;
			return this;
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x0059DEE2 File Offset: 0x0059C0E2
		public HairShaderData UseTargetPosition(Vector2 position)
		{
			this._uTargetPosition = position;
			return this;
		}

		// Token: 0x04005D27 RID: 23847
		protected Vector3 _uColor = Vector3.One;

		// Token: 0x04005D28 RID: 23848
		protected Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005D29 RID: 23849
		protected float _uSaturation = 1f;

		// Token: 0x04005D2A RID: 23850
		protected float _uOpacity = 1f;

		// Token: 0x04005D2B RID: 23851
		protected Asset<Texture2D> _uImage;

		// Token: 0x04005D2C RID: 23852
		protected bool _shaderDisabled;

		// Token: 0x04005D2D RID: 23853
		private Vector2 _uTargetPosition = Vector2.One;

		// Token: 0x04005D2E RID: 23854
		private Effect _effect;

		// Token: 0x04005D2F RID: 23855
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005D30 RID: 23856
		private ShaderData.EffectParameter<float> uSaturation;

		// Token: 0x04005D31 RID: 23857
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005D32 RID: 23858
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005D33 RID: 23859
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005D34 RID: 23860
		private ShaderData.EffectParameter<float> uDirection;

		// Token: 0x04005D35 RID: 23861
		private ShaderData.EffectParameter<Vector4> uSourceRect;

		// Token: 0x04005D36 RID: 23862
		private ShaderData.EffectParameter<Vector2> uDrawPosition;

		// Token: 0x04005D37 RID: 23863
		private ShaderData.EffectParameter<Vector2> uTargetPosition;

		// Token: 0x04005D38 RID: 23864
		private ShaderData.EffectParameter<Vector2> uImageSize0;

		// Token: 0x04005D39 RID: 23865
		private ShaderData.EffectParameter<Vector2> uImageSize1;
	}
}
