using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x0200045A RID: 1114
	public class ArmorShaderData : ShaderData
	{
		// Token: 0x06002A86 RID: 10886 RVA: 0x0058C14C File Offset: 0x0058A34C
		public ArmorShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x0058C198 File Offset: 0x0058A398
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
			this.uTargetPosition = base.Shader.GetParameter("uTargetPosition");
			this.uSourceRect = base.Shader.GetParameter("uSourceRect");
			this.uLegacyArmorSourceRect = base.Shader.GetParameter("uLegacyArmorSourceRect");
			this.uLegacyArmorSheetSize = base.Shader.GetParameter("uLegacyArmorSheetSize");
			this.uDrawPosition = base.Shader.GetParameter("uDrawPosition");
			this.uRotation = base.Shader.GetParameter("uRotation");
			this.uDirection = base.Shader.GetParameter("uDirection");
			this.uImageSize0 = base.Shader.GetParameter("uImageSize0");
			this.uImageSize1 = base.Shader.GetParameter("uImageSize1");
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x0058C2FC File Offset: 0x0058A4FC
		public virtual void Apply(Entity entity, DrawData? drawData = null)
		{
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
				Vector4 value2;
				if (value.sourceRect != null)
				{
					value2 = new Vector4((float)value.sourceRect.Value.X, (float)value.sourceRect.Value.Y, (float)value.sourceRect.Value.Width, (float)value.sourceRect.Value.Height);
				}
				else
				{
					value2 = new Vector4(0f, 0f, (float)value.texture.Width, (float)value.texture.Height);
				}
				this.uSourceRect.SetValue(value2);
				this.uLegacyArmorSourceRect.SetValue(value2);
				this.uDrawPosition.SetValue(value.position);
				this.uImageSize0.SetValue(new Vector2((float)value.texture.Width, (float)value.texture.Height));
				this.uLegacyArmorSheetSize.SetValue(new Vector2((float)value.texture.Width, (float)value.texture.Height));
				this.uRotation.SetValue(value.rotation * (((value.effect & SpriteEffects.FlipHorizontally) != SpriteEffects.None) ? -1f : 1f));
				this.uDirection.SetValue((float)(((value.effect & SpriteEffects.FlipHorizontally) != SpriteEffects.None) ? -1 : 1));
			}
			else
			{
				Vector4 value3 = new Vector4(0f, 0f, 4f, 4f);
				this.uSourceRect.SetValue(value3);
				this.uLegacyArmorSourceRect.SetValue(value3);
				this.uRotation.SetValue(0f);
			}
			if (this._uImage != null)
			{
				Main.graphics.GraphicsDevice.Textures[1] = this._uImage.Value;
				this.uImageSize1.SetValue(new Vector2((float)this._uImage.Width(), (float)this._uImage.Height()));
			}
			if (entity != null)
			{
				this.uDirection.SetValue((float)entity.direction);
			}
			Player player = entity as Player;
			if (player != null)
			{
				Rectangle bodyFrame = player.bodyFrame;
				this.uLegacyArmorSourceRect.SetValue(new Vector4((float)bodyFrame.X, (float)bodyFrame.Y, (float)bodyFrame.Width, (float)bodyFrame.Height));
				this.uLegacyArmorSheetSize.SetValue(new Vector2(40f, 1120f));
			}
			this.Apply();
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x0058C5D7 File Offset: 0x0058A7D7
		public ArmorShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x0058C5E7 File Offset: 0x0058A7E7
		public ArmorShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x0058C5F6 File Offset: 0x0058A7F6
		public ArmorShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x0058C600 File Offset: 0x0058A800
		public ArmorShaderData UseImage(string path)
		{
			if (!Main.dedServ)
			{
				this._uImage = Main.Assets.Request<Texture2D>(path, 1);
			}
			return this;
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x0058C61C File Offset: 0x0058A81C
		public ArmorShaderData UseOpacity(float alpha)
		{
			this._uOpacity = alpha;
			return this;
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x0058C626 File Offset: 0x0058A826
		public ArmorShaderData UseTargetPosition(Vector2 position)
		{
			this._uTargetPosition = position;
			return this;
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x0058C630 File Offset: 0x0058A830
		public ArmorShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x0058C640 File Offset: 0x0058A840
		public ArmorShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x0058C64F File Offset: 0x0058A84F
		public ArmorShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x0058C659 File Offset: 0x0058A859
		public ArmorShaderData UseSaturation(float saturation)
		{
			this._uSaturation = saturation;
			return this;
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x0058C663 File Offset: 0x0058A863
		public virtual ArmorShaderData GetSecondaryShader(Entity entity)
		{
			return this;
		}

		// Token: 0x04005B91 RID: 23441
		private Vector3 _uColor = Vector3.One;

		// Token: 0x04005B92 RID: 23442
		private Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005B93 RID: 23443
		private float _uSaturation = 1f;

		// Token: 0x04005B94 RID: 23444
		private float _uOpacity = 1f;

		// Token: 0x04005B95 RID: 23445
		private Asset<Texture2D> _uImage;

		// Token: 0x04005B96 RID: 23446
		private Vector2 _uTargetPosition = Vector2.One;

		// Token: 0x04005B97 RID: 23447
		private Effect _effect;

		// Token: 0x04005B98 RID: 23448
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005B99 RID: 23449
		private ShaderData.EffectParameter<float> uSaturation;

		// Token: 0x04005B9A RID: 23450
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005B9B RID: 23451
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005B9C RID: 23452
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005B9D RID: 23453
		private ShaderData.EffectParameter<Vector2> uTargetPosition;

		// Token: 0x04005B9E RID: 23454
		private ShaderData.EffectParameter<Vector4> uSourceRect;

		// Token: 0x04005B9F RID: 23455
		private ShaderData.EffectParameter<Vector4> uLegacyArmorSourceRect;

		// Token: 0x04005BA0 RID: 23456
		private ShaderData.EffectParameter<Vector2> uLegacyArmorSheetSize;

		// Token: 0x04005BA1 RID: 23457
		private ShaderData.EffectParameter<Vector2> uDrawPosition;

		// Token: 0x04005BA2 RID: 23458
		private ShaderData.EffectParameter<float> uRotation;

		// Token: 0x04005BA3 RID: 23459
		private ShaderData.EffectParameter<float> uDirection;

		// Token: 0x04005BA4 RID: 23460
		private ShaderData.EffectParameter<Vector2> uImageSize0;

		// Token: 0x04005BA5 RID: 23461
		private ShaderData.EffectParameter<Vector2> uImageSize1;
	}
}
