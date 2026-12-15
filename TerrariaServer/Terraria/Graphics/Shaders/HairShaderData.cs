using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x0200045D RID: 1117
	public class HairShaderData : ShaderData
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x0058C7EF File Offset: 0x0058A9EF
		public bool ShaderDisabled
		{
			get
			{
				return this._shaderDisabled;
			}
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x0058C7F8 File Offset: 0x0058A9F8
		public HairShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x0058C844 File Offset: 0x0058AA44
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

		// Token: 0x06002AA0 RID: 10912 RVA: 0x0058C968 File Offset: 0x0058AB68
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

		// Token: 0x06002AA1 RID: 10913 RVA: 0x0058CB22 File Offset: 0x0058AD22
		public virtual Color GetColor(Player player, Color lightColor)
		{
			return new Color(lightColor.ToVector4() * player.hairColor.ToVector4());
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x0058CB40 File Offset: 0x0058AD40
		public HairShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x0058CB50 File Offset: 0x0058AD50
		public HairShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x0058CB5F File Offset: 0x0058AD5F
		public HairShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x0058CB69 File Offset: 0x0058AD69
		public HairShaderData UseImage(string path)
		{
			if (!Main.dedServ)
			{
				this._uImage = Main.Assets.Request<Texture2D>(path, 1);
			}
			return this;
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x0058CB85 File Offset: 0x0058AD85
		public HairShaderData UseOpacity(float alpha)
		{
			this._uOpacity = alpha;
			return this;
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x0058CB8F File Offset: 0x0058AD8F
		public HairShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x0058CB9F File Offset: 0x0058AD9F
		public HairShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x0058CBAE File Offset: 0x0058ADAE
		public HairShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x0058CBB8 File Offset: 0x0058ADB8
		public HairShaderData UseSaturation(float saturation)
		{
			this._uSaturation = saturation;
			return this;
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x0058CBC2 File Offset: 0x0058ADC2
		public HairShaderData UseTargetPosition(Vector2 position)
		{
			this._uTargetPosition = position;
			return this;
		}

		// Token: 0x04005BAC RID: 23468
		protected Vector3 _uColor = Vector3.One;

		// Token: 0x04005BAD RID: 23469
		protected Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005BAE RID: 23470
		protected float _uSaturation = 1f;

		// Token: 0x04005BAF RID: 23471
		protected float _uOpacity = 1f;

		// Token: 0x04005BB0 RID: 23472
		protected Asset<Texture2D> _uImage;

		// Token: 0x04005BB1 RID: 23473
		protected bool _shaderDisabled;

		// Token: 0x04005BB2 RID: 23474
		private Vector2 _uTargetPosition = Vector2.One;

		// Token: 0x04005BB3 RID: 23475
		private Effect _effect;

		// Token: 0x04005BB4 RID: 23476
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005BB5 RID: 23477
		private ShaderData.EffectParameter<float> uSaturation;

		// Token: 0x04005BB6 RID: 23478
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005BB7 RID: 23479
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005BB8 RID: 23480
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005BB9 RID: 23481
		private ShaderData.EffectParameter<float> uDirection;

		// Token: 0x04005BBA RID: 23482
		private ShaderData.EffectParameter<Vector4> uSourceRect;

		// Token: 0x04005BBB RID: 23483
		private ShaderData.EffectParameter<Vector2> uDrawPosition;

		// Token: 0x04005BBC RID: 23484
		private ShaderData.EffectParameter<Vector2> uTargetPosition;

		// Token: 0x04005BBD RID: 23485
		private ShaderData.EffectParameter<Vector2> uImageSize0;

		// Token: 0x04005BBE RID: 23486
		private ShaderData.EffectParameter<Vector2> uImageSize1;
	}
}
