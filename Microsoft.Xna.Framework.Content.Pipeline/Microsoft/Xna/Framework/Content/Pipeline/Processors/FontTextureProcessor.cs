using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x020000F9 RID: 249
	[LocalizedContentProcessor("FontTextureProcessorDisplayName")]
	public class FontTextureProcessor : ContentProcessor<Texture2DContent, SpriteFontContent>
	{
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001EC2C File Offset: 0x0001E02C
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001EC40 File Offset: 0x0001E040
		[DefaultValue(TextureProcessorOutputFormat.Color)]
		[LocalizedDescription("TextureProcessorParameterTextureFormatDescription")]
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

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001EC54 File Offset: 0x0001E054
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001EC68 File Offset: 0x0001E068
		[LocalizedDisplayName("TextureProcessorParameterPremultiplyAlpha")]
		[LocalizedDescription("TextureProcessorParameterPremultiplyAlphaDescription")]
		[DefaultValue(true)]
		public virtual bool PremultiplyAlpha
		{
			get
			{
				return this.premultiplyAlpha;
			}
			set
			{
				this.premultiplyAlpha = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0001EC7C File Offset: 0x0001E07C
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x0001EC90 File Offset: 0x0001E090
		[LocalizedDescription("FontTextureProcessorParameterFirstCharacterDescription")]
		[LocalizedDisplayName("FontTextureProcessorParameterFirstCharacter")]
		[DefaultValue(' ')]
		public virtual char FirstCharacter
		{
			get
			{
				return this.firstCharacter;
			}
			set
			{
				this.firstCharacter = value;
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001ECA4 File Offset: 0x0001E0A4
		public override SpriteFontContent Process(Texture2DContent input, ContentProcessorContext context)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			SpriteFontContent spriteFontContent = new SpriteFontContent();
			Type type = input.Mipmaps[0].GetType();
			input.ConvertBitmapType(typeof(PixelBitmapContent<Color>));
			PixelBitmapContent<Color> source = (PixelBitmapContent<Color>)input.Mipmaps[0];
			List<PixelBitmapContent<Color>> list = new List<PixelBitmapContent<Color>>();
			foreach (Rectangle rectangle in FontTextureProcessor.FindGlyphs(source))
			{
				list.Add(FontTextureProcessor.ExtractGlyph(source, rectangle));
			}
			Dictionary<PixelBitmapContent<Color>, char> glyphToCharacter = new Dictionary<PixelBitmapContent<Color>, char>();
			for (int i = 0; i < list.Count; i++)
			{
				char characterForIndex = this.GetCharacterForIndex(i);
				int num = spriteFontContent.CharacterMap.IndexOf(characterForIndex);
				if (num >= 0)
				{
					string message = string.Format(CultureInfo.CurrentCulture, Resources.FontTextureProcessor_MultipleIndicesSameChar, new object[]
					{
						characterForIndex,
						(int)characterForIndex,
						i,
						num
					});
					throw new InvalidOperationException(message);
				}
				spriteFontContent.CharacterMap.Add(characterForIndex);
				glyphToCharacter.Add(list[i], characterForIndex);
			}
			spriteFontContent.CharacterMap.Sort();
			list.Sort(delegate(PixelBitmapContent<Color> a, PixelBitmapContent<Color> b)
			{
				char c = glyphToCharacter[a];
				char value = glyphToCharacter[b];
				return c.CompareTo(value);
			});
			GlyphPacker.CropGlyphs(list, spriteFontContent.Cropping, null, null);
			spriteFontContent.Texture.Mipmaps = GlyphPacker.ArrangeGlyphs(list, spriteFontContent.Glyphs, context.TargetProfile, true);
			for (int j = 0; j < list.Count; j++)
			{
				spriteFontContent.LineSpacing = Math.Max(spriteFontContent.LineSpacing, list[j].Height);
				Vector3 zero = Vector3.Zero;
				zero.Y = (float)spriteFontContent.Cropping[j].Width;
				spriteFontContent.Kerning.Add(zero);
			}
			if (this.PremultiplyAlpha)
			{
				TextureProcessorUtils.PremultiplyAlpha(spriteFontContent.Texture);
			}
			TextureProcessorUtils.ChangeTextureToRequestedFormat(spriteFontContent.Texture, type, this.TextureFormat);
			return spriteFontContent;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001EEE4 File Offset: 0x0001E2E4
		[SuppressMessage("Microsoft.Usage", "CA2233")]
		protected virtual char GetCharacterForIndex(int index)
		{
			if ((int)this.FirstCharacter + index > 65535)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return (char)((int)this.FirstCharacter + index);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001EF14 File Offset: 0x0001E314
		private static IEnumerable<Rectangle> FindGlyphs(PixelBitmapContent<Color> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			for (int y = 1; y < source.Height; y++)
			{
				for (int x = 1; x < source.Width; x++)
				{
					if (source.GetPixel(x, y) != Color.Magenta && source.GetPixel(x - 1, y) == Color.Magenta && source.GetPixel(x, y - 1) == Color.Magenta)
					{
						int w = 1;
						int h = 1;
						while (x + w < source.Width)
						{
							if (!(source.GetPixel(x + w, y) != Color.Magenta))
							{
								break;
							}
							w++;
						}
						while (y + h < source.Height && source.GetPixel(x, y + h) != Color.Magenta)
						{
							h++;
						}
						yield return new Rectangle(x, y, w, h);
					}
				}
			}
			yield break;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001EF34 File Offset: 0x0001E334
		private static PixelBitmapContent<Color> ExtractGlyph(PixelBitmapContent<Color> source, Rectangle rectangle)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			PixelBitmapContent<Color> pixelBitmapContent = new PixelBitmapContent<Color>(rectangle.Width, rectangle.Height);
			BitmapContent.Copy(source, rectangle, pixelBitmapContent, new Rectangle(0, 0, rectangle.Width, rectangle.Height));
			if (!FontTextureProcessor.BitmapContainsAlpha(pixelBitmapContent))
			{
				FontTextureProcessor.ConvertGreyToAlpha(pixelBitmapContent);
			}
			return pixelBitmapContent;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001EF90 File Offset: 0x0001E390
		private static bool BitmapContainsAlpha(PixelBitmapContent<Color> bitmap)
		{
			if (bitmap == null)
			{
				throw new ArgumentNullException("bitmap");
			}
			for (int i = 0; i < bitmap.Height; i++)
			{
				for (int j = 0; j < bitmap.Width; j++)
				{
					byte a = bitmap.GetPixel(j, i).A;
					if (a != 255)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001EFEC File Offset: 0x0001E3EC
		private static void ConvertGreyToAlpha(PixelBitmapContent<Color> bitmap)
		{
			for (int i = 0; i < bitmap.Height; i++)
			{
				for (int j = 0; j < bitmap.Width; j++)
				{
					Color pixel = bitmap.GetPixel(j, i);
					int num = (int)((pixel.R + pixel.G + pixel.B) / 3);
					bitmap.SetPixel(j, i, new Color(255, 255, 255, (int)((byte)num)));
				}
			}
		}

		// Token: 0x040002E5 RID: 741
		private TextureProcessorOutputFormat textureFormat = TextureProcessorOutputFormat.Color;

		// Token: 0x040002E6 RID: 742
		private bool premultiplyAlpha = true;

		// Token: 0x040002E7 RID: 743
		private char firstCharacter = ' ';
	}
}
