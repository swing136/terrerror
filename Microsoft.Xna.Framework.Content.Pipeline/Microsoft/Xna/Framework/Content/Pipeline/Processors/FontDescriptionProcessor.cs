using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Interop;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x020000F7 RID: 247
	[LocalizedContentProcessor("FontDescriptionProcessorDisplayName")]
	public class FontDescriptionProcessor : ContentProcessor<FontDescription, SpriteFontContent>
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x0001E088 File Offset: 0x0001D488
		public override SpriteFontContent Process(FontDescription input, ContentProcessorContext context)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			List<char> list = new List<char>(input.Characters);
			if (input.DefaultCharacter != null && !input.Characters.Contains(input.DefaultCharacter.Value))
			{
				list.Add(input.DefaultCharacter.Value);
			}
			list.Sort();
			SpriteFontContent spriteFontContent = new SpriteFontContent();
			List<char> list2 = new List<char>();
			using (FontRasterizer fontRasterizer = new FontRasterizer(input))
			{
				using (KerningHelper kerningHelper = new KerningHelper(fontRasterizer.Font.ToHfont()))
				{
					List<PixelBitmapContent<Color>> list3 = new List<PixelBitmapContent<Color>>();
					List<int> list4 = new List<int>();
					List<int> list5 = new List<int>();
					foreach (char c in list)
					{
						if (!fontRasterizer.CheckForCharacterInFont(c))
						{
							list2.Add(c);
						}
						spriteFontContent.CharacterMap.Add(c);
						int item;
						int item2;
						list3.Add(fontRasterizer.Rasterize(c, out item, out item2));
						list4.Add(item);
						list5.Add(item2);
						spriteFontContent.Kerning.Add(kerningHelper.GetCharacterSpacing(c));
					}
					GlyphPacker.CropGlyphs(list3, spriteFontContent.Cropping, list4, list5);
					for (int i = 0; i < list.Count; i++)
					{
						Vector3 value = spriteFontContent.Kerning[i];
						if (!input.UseKerning || !kerningHelper.FontContainsCharacter(list[i]))
						{
							value.Y = (float)spriteFontContent.Cropping[i].Width;
						}
						if (!input.UseKerning)
						{
							value.X = 0f;
							value.Z = 0f;
						}
						spriteFontContent.Kerning[i] = value;
					}
					PixelBitmapContent<Color> source = GlyphPacker.ArrangeGlyphs(list3, spriteFontContent.Glyphs, context.TargetProfile, false);
					spriteFontContent.Texture.Mipmaps = FontDescriptionProcessor.CompressFontTexture(source);
					spriteFontContent.LineSpacing = (int)Math.Ceiling((double)fontRasterizer.GetFontLineHeight());
				}
			}
			spriteFontContent.Spacing = input.Spacing;
			spriteFontContent.DefaultCharacter = input.DefaultCharacter;
			if (list2.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(Resources.FontProcessorMissingGlyphsWarning);
				foreach (char c2 in list2)
				{
					stringBuilder.AppendLine(string.Format(Resources.FontProcessorGlyphAndUnicode, c2, (int)c2));
				}
				context.Logger.LogWarning("XNAContentPipelineFallbackFontWarning", new ContentIdentity(), "{0}", new object[]
				{
					stringBuilder.ToString()
				});
			}
			return spriteFontContent;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001E3BC File Offset: 0x0001D7BC
		private static Dxt3BitmapContent CompressFontTexture(PixelBitmapContent<Color> source)
		{
			byte[] array = new byte[source.Width * source.Height];
			int num = 0;
			for (int i = 0; i < source.Height; i += 4)
			{
				for (int j = 0; j < source.Width; j += 4)
				{
					FontDescriptionProcessor.CompressFontTextureBlock(source, j, i, array, num);
					num += 16;
				}
			}
			Dxt3BitmapContent dxt3BitmapContent = new Dxt3BitmapContent(source.Width, source.Height);
			dxt3BitmapContent.SetPixelData(array);
			return dxt3BitmapContent;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001E42C File Offset: 0x0001D82C
		private static void CompressFontTextureBlock(PixelBitmapContent<Color> source, int blockX, int blockY, byte[] outputData, int outputPosition)
		{
			long num = 0L;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					int a = (int)source.GetPixel(blockX + j, blockY + i).A;
					long num4;
					int num5;
					if (a < 42)
					{
						num4 = 0L;
						num5 = 1;
					}
					else if (a < 128)
					{
						num4 = 5L;
						num5 = 3;
					}
					else if (a < 213)
					{
						num4 = 10L;
						num5 = 2;
					}
					else
					{
						num4 = 15L;
						num5 = 0;
					}
					num |= num4 << num3 * 4;
					num2 |= num5 << num3 * 2;
					num3++;
				}
			}
			for (int k = 0; k < 8; k++)
			{
				outputData[outputPosition + k] = (byte)(num >> k * 8);
			}
			outputData[outputPosition + 8] = byte.MaxValue;
			outputData[outputPosition + 9] = byte.MaxValue;
			outputData[outputPosition + 10] = 0;
			outputData[outputPosition + 11] = 0;
			for (int l = 0; l < 4; l++)
			{
				outputData[outputPosition + 12 + l] = (byte)(num2 >> l * 8);
			}
		}
	}
}
