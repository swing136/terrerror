using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000483 RID: 1155
	public class ArmorShaderData : ShaderData
	{
		// Token: 0x06002CB3 RID: 11443 RVA: 0x0059E65C File Offset: 0x0059C85C
		public ArmorShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x0059E6A8 File Offset: 0x0059C8A8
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

		// Token: 0x06002CB5 RID: 11445 RVA: 0x0059E80C File Offset: 0x0059CA0C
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

		// Token: 0x06002CB6 RID: 11446 RVA: 0x0059EAE7 File Offset: 0x0059CCE7
		public ArmorShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x0059EAF7 File Offset: 0x0059CCF7
		public ArmorShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x0059EB06 File Offset: 0x0059CD06
		public ArmorShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x0059EB10 File Offset: 0x0059CD10
		public ArmorShaderData UseImage(string path)
		{
			if (!Main.dedServ)
			{
				this._uImage = Main.Assets.Request<Texture2D>(path, 1);
			}
			return this;
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x0059EB2C File Offset: 0x0059CD2C
		public ArmorShaderData UseOpacity(float alpha)
		{
			this._uOpacity = alpha;
			return this;
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x0059EB36 File Offset: 0x0059CD36
		public ArmorShaderData UseTargetPosition(Vector2 position)
		{
			this._uTargetPosition = position;
			return this;
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x0059EB40 File Offset: 0x0059CD40
		public ArmorShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x0059EB50 File Offset: 0x0059CD50
		public ArmorShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x0059EB5F File Offset: 0x0059CD5F
		public ArmorShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x0059EB69 File Offset: 0x0059CD69
		public ArmorShaderData UseSaturation(float saturation)
		{
			this._uSaturation = saturation;
			return this;
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x0059DB02 File Offset: 0x0059BD02
		public virtual ArmorShaderData GetSecondaryShader(Entity entity)
		{
			return this;
		}

		// Token: 0x04005D5C RID: 23900
		private Vector3 _uColor = Vector3.One;

		// Token: 0x04005D5D RID: 23901
		private Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005D5E RID: 23902
		private float _uSaturation = 1f;

		// Token: 0x04005D5F RID: 23903
		private float _uOpacity = 1f;

		// Token: 0x04005D60 RID: 23904
		private Asset<Texture2D> _uImage;

		// Token: 0x04005D61 RID: 23905
		private Vector2 _uTargetPosition = Vector2.One;

		// Token: 0x04005D62 RID: 23906
		private Effect _effect;

		// Token: 0x04005D63 RID: 23907
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005D64 RID: 23908
		private ShaderData.EffectParameter<float> uSaturation;

		// Token: 0x04005D65 RID: 23909
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005D66 RID: 23910
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005D67 RID: 23911
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005D68 RID: 23912
		private ShaderData.EffectParameter<Vector2> uTargetPosition;

		// Token: 0x04005D69 RID: 23913
		private ShaderData.EffectParameter<Vector4> uSourceRect;

		// Token: 0x04005D6A RID: 23914
		private ShaderData.EffectParameter<Vector4> uLegacyArmorSourceRect;

		// Token: 0x04005D6B RID: 23915
		private ShaderData.EffectParameter<Vector2> uLegacyArmorSheetSize;

		// Token: 0x04005D6C RID: 23916
		private ShaderData.EffectParameter<Vector2> uDrawPosition;

		// Token: 0x04005D6D RID: 23917
		private ShaderData.EffectParameter<float> uRotation;

		// Token: 0x04005D6E RID: 23918
		private ShaderData.EffectParameter<float> uDirection;

		// Token: 0x04005D6F RID: 23919
		private ShaderData.EffectParameter<Vector2> uImageSize0;

		// Token: 0x04005D70 RID: 23920
		private ShaderData.EffectParameter<Vector2> uImageSize1;
	}
}
