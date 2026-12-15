using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x020000FA RID: 250
	internal static class GlyphPacker
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x0001F088 File Offset: 0x0001E488
		public static PixelBitmapContent<Color> ArrangeGlyphs(IList<PixelBitmapContent<Color>> sourceGlyphs, ICollection<Rectangle> outputGlyphs, GraphicsProfile targetProfile, bool fillPaddingWithColorsFromGlyph)
		{
			if (sourceGlyphs == null)
			{
				throw new ArgumentNullException("sourceGlyphs");
			}
			if (outputGlyphs == null)
			{
				throw new ArgumentNullException("outputGlyphs");
			}
			if (sourceGlyphs.Count == 0)
			{
				throw new InvalidContentException(Resources.GlyphPackerNoGlyphs);
			}
			List<GlyphPacker.ArrangedGlyph> list = new List<GlyphPacker.ArrangedGlyph>();
			for (int i = 0; i < sourceGlyphs.Count; i++)
			{
				list.Add(new GlyphPacker.ArrangedGlyph
				{
					Width = sourceGlyphs[i].Width + 2,
					Height = sourceGlyphs[i].Height + 2,
					Index = i
				});
			}
			list.Sort(new Comparison<GlyphPacker.ArrangedGlyph>(GlyphPacker.CompareGlyphSizes));
			int num = GlyphPacker.GuessOutputWidth(sourceGlyphs, targetProfile);
			int num2 = 0;
			int num3 = 0;
			for (int j = 0; j < list.Count; j++)
			{
				GlyphPacker.PositionGlyph(list, j, num);
				num2 = Math.Max(num2, list[j].Y + list[j].Height);
				num3 += list[j].Width * list[j].Height;
			}
			list.Sort(new Comparison<GlyphPacker.ArrangedGlyph>(GlyphPacker.CompareGlyphIndices));
			num2 = GlyphPacker.MakeValidTextureSize(num2, targetProfile, false);
			PixelBitmapContent<Color> pixelBitmapContent = GlyphPacker.CopyGlyphsToOutput(list, sourceGlyphs, outputGlyphs, num, num2);
			if (fillPaddingWithColorsFromGlyph)
			{
				GlyphPacker.FillPaddingWithColorsFromGlyph(list, pixelBitmapContent);
			}
			return pixelBitmapContent;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001F1CC File Offset: 0x0001E5CC
		private static void FillPaddingWithColorsFromGlyph(List<GlyphPacker.ArrangedGlyph> glyphs, PixelBitmapContent<Color> bitmap)
		{
			if (glyphs == null)
			{
				throw new ArgumentNullException("glyphs");
			}
			if (bitmap == null)
			{
				throw new ArgumentNullException("bitmap");
			}
			foreach (GlyphPacker.ArrangedGlyph arrangedGlyph in glyphs)
			{
				if (arrangedGlyph == null)
				{
					throw new ArgumentException(Resources.CollectionArgumentContainsNull, "glyphs");
				}
				for (int i = 0; i < arrangedGlyph.Height; i++)
				{
					for (int j = 0; j < arrangedGlyph.Width; j++)
					{
						int num = 0;
						int num2 = 0;
						if (j < 1)
						{
							num = 1;
						}
						else if (j >= arrangedGlyph.Width - 1)
						{
							num = -1;
						}
						if (i < 1)
						{
							num2 = 1;
						}
						else if (i >= arrangedGlyph.Height - 1)
						{
							num2 = -1;
						}
						if (num != 0 || num2 != 0)
						{
							Color pixel = bitmap.GetPixel(j + arrangedGlyph.X + num, i + arrangedGlyph.Y + num2);
							pixel = new Color((int)pixel.R, (int)pixel.G, (int)pixel.B, 0);
							bitmap.SetPixel(j + arrangedGlyph.X, i + arrangedGlyph.Y, pixel);
						}
					}
				}
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001F310 File Offset: 0x0001E710
		private static PixelBitmapContent<Color> CopyGlyphsToOutput(List<GlyphPacker.ArrangedGlyph> glyphs, IList<PixelBitmapContent<Color>> sourceGlyphs, ICollection<Rectangle> outputGlyphs, int width, int height)
		{
			if (glyphs == null)
			{
				throw new ArgumentNullException("glyphs");
			}
			if (sourceGlyphs == null)
			{
				throw new ArgumentNullException("sourceGlyphs");
			}
			if (outputGlyphs == null)
			{
				throw new ArgumentNullException("outputGlyphs");
			}
			PixelBitmapContent<Color> pixelBitmapContent = new PixelBitmapContent<Color>(width, height);
			foreach (GlyphPacker.ArrangedGlyph arrangedGlyph in glyphs)
			{
				PixelBitmapContent<Color> pixelBitmapContent2 = sourceGlyphs[arrangedGlyph.Index];
				Rectangle sourceRegion = new Rectangle(0, 0, pixelBitmapContent2.Width, pixelBitmapContent2.Height);
				Rectangle rectangle = new Rectangle(arrangedGlyph.X + 1, arrangedGlyph.Y + 1, pixelBitmapContent2.Width, pixelBitmapContent2.Height);
				BitmapContent.Copy(pixelBitmapContent2, sourceRegion, pixelBitmapContent, rectangle);
				outputGlyphs.Add(rectangle);
			}
			return pixelBitmapContent;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001F3F0 File Offset: 0x0001E7F0
		private static void PositionGlyph(List<GlyphPacker.ArrangedGlyph> glyphs, int index, int outputWidth)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				int num3 = GlyphPacker.FindIntersectingGlyph(glyphs, index, num, num2);
				if (num3 < 0)
				{
					break;
				}
				num = glyphs[num3].X + glyphs[num3].Width;
				if (num + glyphs[index].Width > outputWidth)
				{
					num = 0;
					num2++;
				}
			}
			glyphs[index].X = num;
			glyphs[index].Y = num2;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001F45C File Offset: 0x0001E85C
		private static int FindIntersectingGlyph(List<GlyphPacker.ArrangedGlyph> glyphs, int index, int x, int y)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (x < 0)
			{
				throw new ArgumentOutOfRangeException("x");
			}
			if (y < 0)
			{
				throw new ArgumentOutOfRangeException("y");
			}
			if (glyphs == null)
			{
				throw new ArgumentNullException("glyphs");
			}
			int width = glyphs[index].Width;
			int height = glyphs[index].Height;
			for (int i = 0; i < index; i++)
			{
				if (glyphs[i] == null)
				{
					throw new ArgumentException(Resources.CollectionArgumentContainsNull, "glyphs");
				}
				if (glyphs[i].X < x + width && glyphs[i].X + glyphs[i].Width > x && glyphs[i].Y < y + height && glyphs[i].Y + glyphs[i].Height > y)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001F544 File Offset: 0x0001E944
		private static int CompareGlyphSizes(GlyphPacker.ArrangedGlyph a, GlyphPacker.ArrangedGlyph b)
		{
			int value = a.Height * 1024 + a.Width;
			int num = (b.Height * 1024 + b.Width).CompareTo(value);
			if (num == 0)
			{
				return a.Index.CompareTo(b.Index);
			}
			return num;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001F598 File Offset: 0x0001E998
		private static int CompareGlyphIndices(GlyphPacker.ArrangedGlyph a, GlyphPacker.ArrangedGlyph b)
		{
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			if (b == null)
			{
				throw new ArgumentNullException("b");
			}
			return a.Index.CompareTo(b.Index);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001F5D4 File Offset: 0x0001E9D4
		private static int GuessOutputWidth(IList<PixelBitmapContent<Color>> sourceGlyphs, GraphicsProfile targetProfile)
		{
			if (sourceGlyphs == null)
			{
				throw new ArgumentNullException("sourceGlyphs");
			}
			int num = 0;
			int num2 = 0;
			foreach (BitmapContent bitmapContent in sourceGlyphs)
			{
				if (bitmapContent == null)
				{
					throw new ArgumentException(Resources.CollectionArgumentContainsNull, "sourceGlyphs");
				}
				num = Math.Max(num, bitmapContent.Width);
				num2 += bitmapContent.Width * bitmapContent.Height;
			}
			int value = Math.Max((int)Math.Sqrt((double)num2), num);
			return GlyphPacker.MakeValidTextureSize(value, targetProfile, true);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001F67C File Offset: 0x0001EA7C
		private static int MakeValidTextureSize(int value, GraphicsProfile targetProfile, bool requirePowerOfTwo)
		{
			if (!ProfileCapabilities.GetInstance(targetProfile).NonPow2Unconditional)
			{
				requirePowerOfTwo = true;
			}
			if (requirePowerOfTwo)
			{
				int i;
				for (i = 4; i < value; i <<= 1)
				{
				}
				return i;
			}
			return value + 4 - 1 & -4;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001F6B4 File Offset: 0x0001EAB4
		public static void CropGlyphs(IList<PixelBitmapContent<Color>> glyphs, ICollection<Rectangle> outputCropping, IList<int> characterYValues, IList<int> characterHeights)
		{
			if (glyphs == null)
			{
				throw new ArgumentNullException("glyphs");
			}
			if (outputCropping == null)
			{
				throw new ArgumentNullException("outputCropping");
			}
			if (characterYValues != null && characterYValues.Count != glyphs.Count)
			{
				throw new ArgumentException("characterYValues");
			}
			if (characterHeights != null && characterHeights.Count != glyphs.Count)
			{
				throw new ArgumentException("characterHeights");
			}
			for (int i = 0; i < glyphs.Count; i++)
			{
				PixelBitmapContent<Color> pixelBitmapContent = glyphs[i];
				Rectangle sourceRegion = GlyphPacker.ChooseCropping(pixelBitmapContent);
				if (sourceRegion.Width < pixelBitmapContent.Width || sourceRegion.Height < pixelBitmapContent.Height)
				{
					PixelBitmapContent<Color> pixelBitmapContent2 = new PixelBitmapContent<Color>(sourceRegion.Width, sourceRegion.Height);
					BitmapContent.Copy(pixelBitmapContent, sourceRegion, pixelBitmapContent2, new Rectangle(0, 0, sourceRegion.Width, sourceRegion.Height));
					glyphs[i] = pixelBitmapContent2;
				}
				if (characterYValues != null)
				{
					sourceRegion.Y -= characterYValues[i];
				}
				int height = pixelBitmapContent.Height;
				if (characterHeights != null)
				{
					height = characterHeights[i];
				}
				outputCropping.Add(new Rectangle(sourceRegion.X, sourceRegion.Y, pixelBitmapContent.Width, height));
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001F7E0 File Offset: 0x0001EBE0
		private static Rectangle ChooseCropping(PixelBitmapContent<Color> glyph)
		{
			if (glyph == null)
			{
				throw new ArgumentNullException("glyph");
			}
			Rectangle result = new Rectangle(0, 0, glyph.Width, glyph.Height);
			while (result.Width > 1)
			{
				if (!GlyphPacker.BitmapIsEmpty(glyph, result.X, result.Y, 1, result.Height))
				{
					break;
				}
				result.X++;
				result.Width--;
			}
			while (result.Width > 1)
			{
				if (!GlyphPacker.BitmapIsEmpty(glyph, result.Right - 1, result.Y, 1, result.Height))
				{
					break;
				}
				result.Width--;
			}
			while (result.Height > 1)
			{
				if (!GlyphPacker.BitmapIsEmpty(glyph, result.X, result.Y, result.Width, 1))
				{
					break;
				}
				result.Y++;
				result.Height--;
			}
			while (result.Height > 1 && GlyphPacker.BitmapIsEmpty(glyph, result.X, result.Bottom - 1, result.Width, 1))
			{
				result.Height--;
			}
			return result;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001F918 File Offset: 0x0001ED18
		private static bool BitmapIsEmpty(PixelBitmapContent<Color> bitmap, int x, int y, int w, int h)
		{
			if (bitmap == null)
			{
				throw new ArgumentNullException("bitmap");
			}
			if (x < 0 || x > bitmap.Width)
			{
				throw new ArgumentOutOfRangeException("x");
			}
			if (y < 0 || y > bitmap.Height)
			{
				throw new ArgumentOutOfRangeException("y");
			}
			if (w < 0 || x + w > bitmap.Width)
			{
				throw new ArgumentOutOfRangeException("w");
			}
			if (h < 0 || y + h > bitmap.Height)
			{
				throw new ArgumentOutOfRangeException("h");
			}
			for (int i = 0; i < w; i++)
			{
				for (int j = 0; j < h; j++)
				{
					byte a = bitmap.GetPixel(x + i, y + j).A;
					if (a > 0)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x040002E8 RID: 744
		private const int padding = 1;

		// Token: 0x040002E9 RID: 745
		private const int heightFavoringWeight = 1024;

		// Token: 0x020000FB RID: 251
		private class ArrangedGlyph
		{
			// Token: 0x040002EA RID: 746
			public int Index;

			// Token: 0x040002EB RID: 747
			public int X;

			// Token: 0x040002EC RID: 748
			public int Y;

			// Token: 0x040002ED RID: 749
			public int Width;

			// Token: 0x040002EE RID: 750
			public int Height;
		}
	}
}
