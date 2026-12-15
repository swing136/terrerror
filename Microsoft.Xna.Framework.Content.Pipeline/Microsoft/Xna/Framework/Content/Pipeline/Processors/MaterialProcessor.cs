using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x020000FD RID: 253
	[DesignTimeVisible(false)]
	[ContentProcessor]
	public class MaterialProcessor : ContentProcessor<MaterialContent, MaterialContent>
	{
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0001F9E4 File Offset: 0x0001EDE4
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x0001F9F8 File Offset: 0x0001EDF8
		[DefaultValue(true)]
		[LocalizedDisplayName("TextureProcessorParameterGenerateMipmaps")]
		[LocalizedDescription("MaterialProcessorParameterGenerateMipmapsDescription")]
		public virtual bool GenerateMipmaps
		{
			get
			{
				return this.generateMipmaps;
			}
			set
			{
				this.generateMipmaps = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001FA0C File Offset: 0x0001EE0C
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0001FA20 File Offset: 0x0001EE20
		[LocalizedDescription("TextureProcessorParameterTextureFormatDescription")]
		[DefaultValue(TextureProcessorOutputFormat.DxtCompressed)]
		[LocalizedDisplayName("TextureProcessorParameterTextureFormat")]
		public virtual TextureProcessorOutputFormat TextureFormat
		{
			get
			{
				return this.textureFormat;
			}
			set
			{
				this.textureFormat = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001FA34 File Offset: 0x0001EE34
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001FA48 File Offset: 0x0001EE48
		[LocalizedDescription("MaterialProcessorParameterColorKeyEnabledDescription")]
		[DefaultValue(true)]
		[LocalizedDisplayName("TextureProcessorParameterColorKeyEnabled")]
		public virtual bool ColorKeyEnabled
		{
			get
			{
				return this.colorKeyEnabled;
			}
			set
			{
				this.colorKeyEnabled = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001FA5C File Offset: 0x0001EE5C
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001FA70 File Offset: 0x0001EE70
		[DefaultValue(typeof(Color), "255, 0, 255, 255")]
		[LocalizedDisplayName("TextureProcessorParameterColorKeyColor")]
		[LocalizedDescription("MaterialProcessorParameterColorKeyColorDescription")]
		public virtual Color ColorKeyColor
		{
			get
			{
				return this.colorKeyColor;
			}
			set
			{
				this.colorKeyColor = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001FA84 File Offset: 0x0001EE84
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0001FA98 File Offset: 0x0001EE98
		[DefaultValue(false)]
		[LocalizedDescription("MaterialProcessorParameterResizeTexturesToPowerOfTwoDescription")]
		[LocalizedDisplayName("ModelProcessorParameterResizeTexturesToPowerOfTwo")]
		public virtual bool ResizeTexturesToPowerOfTwo
		{
			get
			{
				return this.resizeTexturesToPowerOfTwo;
			}
			set
			{
				this.resizeTexturesToPowerOfTwo = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001FAAC File Offset: 0x0001EEAC
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0001FAC0 File Offset: 0x0001EEC0
		[DefaultValue(true)]
		[LocalizedDisplayName("ModelProcessorParameterPremultiplyTextureAlpha")]
		[LocalizedDescription("MaterialProcessorParameterPremultiplyTextureAlphaDescription")]
		public virtual bool PremultiplyTextureAlpha
		{
			get
			{
				return this.premultiplyTextureAlpha;
			}
			set
			{
				this.premultiplyTextureAlpha = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0001FAD4 File Offset: 0x0001EED4
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0001FAE8 File Offset: 0x0001EEE8
		[LocalizedDisplayName("MaterialProcessorParameterDefaultEffect")]
		[DefaultValue(MaterialProcessorDefaultEffect.BasicEffect)]
		[LocalizedDescription("MaterialProcessorParameterDefaultEffectDescription")]
		public virtual MaterialProcessorDefaultEffect DefaultEffect
		{
			get
			{
				return this.defaultEffect;
			}
			set
			{
				this.defaultEffect = value;
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001FAFC File Offset: 0x0001EEFC
		public override MaterialContent Process(MaterialContent input, ContentProcessorContext context)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (input is BasicMaterialContent)
			{
				switch (this.DefaultEffect)
				{
				case MaterialProcessorDefaultEffect.SkinnedEffect:
					input = MaterialProcessor.ChangeMaterialType<SkinnedMaterialContent>(input);
					break;
				case MaterialProcessorDefaultEffect.EnvironmentMapEffect:
					input = MaterialProcessor.ChangeMaterialType<EnvironmentMapMaterialContent>(input);
					break;
				case MaterialProcessorDefaultEffect.DualTextureEffect:
					input = MaterialProcessor.ChangeMaterialType<DualTextureMaterialContent>(input);
					break;
				case MaterialProcessorDefaultEffect.AlphaTestEffect:
					input = MaterialProcessor.ChangeMaterialType<AlphaTestMaterialContent>(input);
					break;
				}
			}
			this.BuildAllTextures(input, context);
			EffectMaterialContent effectMaterialContent = input as EffectMaterialContent;
			if (effectMaterialContent != null)
			{
				if (effectMaterialContent.Effect == null)
				{
					string message = string.Format(CultureInfo.CurrentCulture, Resources.MaterialProcessorEffectMaterialDoesntHaveEffect, new object[]
					{
						input.Name
					});
					throw new InvalidContentException(message, effectMaterialContent.Identity);
				}
				if (string.IsNullOrEmpty(effectMaterialContent.Effect.Filename))
				{
					string message2 = string.Format(CultureInfo.CurrentCulture, Resources.MaterialProcessorEffectMaterialContentFilenameNullOrEmpty, new object[]
					{
						input.Name
					});
					throw new InvalidContentException(message2, effectMaterialContent.Identity);
				}
				effectMaterialContent.CompiledEffect = this.BuildEffect(effectMaterialContent.Effect, context);
				MaterialProcessor.ValidateOpaqueData(input, effectMaterialContent);
			}
			return input;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001FC20 File Offset: 0x0001F020
		private static T ChangeMaterialType<T>(MaterialContent input) where T : MaterialContent, new()
		{
			T t = Activator.CreateInstance<T>();
			t.Name = input.Name;
			t.Identity = input.Identity;
			T result = t;
			foreach (KeyValuePair<string, object> keyValuePair in input.OpaqueData)
			{
				result.OpaqueData.Add(keyValuePair.Key, keyValuePair.Value);
			}
			foreach (KeyValuePair<string, ExternalReference<TextureContent>> keyValuePair2 in input.Textures)
			{
				result.Textures.Add(keyValuePair2.Key, keyValuePair2.Value);
			}
			return result;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001FD24 File Offset: 0x0001F124
		private static void ValidateOpaqueData(MaterialContent input, EffectMaterialContent effectMaterialContent)
		{
			foreach (KeyValuePair<string, object> keyValuePair in input.OpaqueData)
			{
				if (!(keyValuePair.Key == "Effect") && !(keyValuePair.Key == "CompiledEffect") && !MaterialProcessor.IsValidTypeForEffectParameter(keyValuePair.Value))
				{
					string message = string.Format(CultureInfo.CurrentCulture, Resources.MaterialProcessorBadTypeForEffectParameter, new object[]
					{
						input.Name,
						keyValuePair.Key,
						keyValuePair.Value.GetType()
					});
					throw new InvalidContentException(message, effectMaterialContent.Identity);
				}
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001FDF8 File Offset: 0x0001F1F8
		private void BuildAllTextures(MaterialContent input, ContentProcessorContext context)
		{
			List<string> list;
			if (input is BasicMaterialContent)
			{
				list = new List<string>
				{
					"Texture"
				};
			}
			else if (input is SkinnedMaterialContent)
			{
				list = new List<string>
				{
					"Texture"
				};
			}
			else if (input is EnvironmentMapMaterialContent)
			{
				list = new List<string>
				{
					"Texture",
					"EnvironmentMap"
				};
			}
			else if (input is DualTextureMaterialContent)
			{
				list = new List<string>
				{
					"Texture",
					"Texture2"
				};
			}
			else if (input is AlphaTestMaterialContent)
			{
				list = new List<string>
				{
					"Texture"
				};
			}
			else
			{
				list = null;
			}
			List<KeyValuePair<string, ExternalReference<TextureContent>>> list2 = new List<KeyValuePair<string, ExternalReference<TextureContent>>>();
			foreach (KeyValuePair<string, ExternalReference<TextureContent>> keyValuePair in input.Textures)
			{
				if (list == null || list.Contains(keyValuePair.Key))
				{
					KeyValuePair<string, ExternalReference<TextureContent>> item = new KeyValuePair<string, ExternalReference<TextureContent>>(keyValuePair.Key, this.BuildTexture(keyValuePair.Key, keyValuePair.Value, context));
					list2.Add(item);
				}
			}
			foreach (KeyValuePair<string, ExternalReference<TextureContent>> keyValuePair2 in list2)
			{
				input.Textures[keyValuePair2.Key] = keyValuePair2.Value;
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001FFA4 File Offset: 0x0001F3A4
		private static bool IsValidTypeForEffectParameter(object effectParam)
		{
			Type type = effectParam.GetType();
			if (type.IsArray && type != typeof(string[]))
			{
				type = type.GetElementType();
			}
			return type == typeof(int) || type == typeof(bool) || type == typeof(string) || type == typeof(float) || type == typeof(Vector2) || type == typeof(Vector3) || type == typeof(Vector4) || type == typeof(Matrix);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00020070 File Offset: 0x0001F470
		protected virtual ExternalReference<CompiledEffectContent> BuildEffect(ExternalReference<EffectContent> effect, ContentProcessorContext context)
		{
			return context.BuildAsset<EffectContent, CompiledEffectContent>(effect, "EffectProcessor");
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0002008C File Offset: 0x0001F48C
		protected virtual ExternalReference<TextureContent> BuildTexture(string textureName, ExternalReference<TextureContent> texture, ContentProcessorContext context)
		{
			OpaqueDataDictionary opaqueDataDictionary = new OpaqueDataDictionary();
			opaqueDataDictionary.Add("ColorKeyColor", this.ColorKeyColor);
			opaqueDataDictionary.Add("ColorKeyEnabled", this.ColorKeyEnabled);
			opaqueDataDictionary.Add("TextureFormat", this.TextureFormat);
			opaqueDataDictionary.Add("GenerateMipmaps", this.GenerateMipmaps);
			opaqueDataDictionary.Add("ResizeToPowerOfTwo", this.ResizeTexturesToPowerOfTwo);
			opaqueDataDictionary.Add("PremultiplyAlpha", this.PremultiplyTextureAlpha);
			return context.BuildAsset<TextureContent, TextureContent>(texture, typeof(TextureProcessor).Name, opaqueDataDictionary, null, null);
		}

		// Token: 0x040002F5 RID: 757
		private bool generateMipmaps = true;

		// Token: 0x040002F6 RID: 758
		private TextureProcessorOutputFormat textureFormat = TextureProcessorOutputFormat.DxtCompressed;

		// Token: 0x040002F7 RID: 759
		private bool colorKeyEnabled = true;

		// Token: 0x040002F8 RID: 760
		private Color colorKeyColor = Color.Magenta;

		// Token: 0x040002F9 RID: 761
		private bool resizeTexturesToPowerOfTwo;

		// Token: 0x040002FA RID: 762
		private bool premultiplyTextureAlpha = true;

		// Token: 0x040002FB RID: 763
		private MaterialProcessorDefaultEffect defaultEffect;
	}
}
