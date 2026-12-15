using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x020000F8 RID: 248
	internal sealed class FontRasterizer : IDisposable
	{
		// Token: 0x060005C5 RID: 1477
		[DllImport("gdi32.dll", EntryPoint = "GetGlyphIndicesW")]
		private static extern uint GetGlyphIndices([In] IntPtr hdc, [MarshalAs(UnmanagedType.LPTStr)] [In] string lpsz, int c, [Out] ushort[] pgi, uint fl);

		// Token: 0x060005C6 RID: 1478
		[DllImport("gdi32.dll")]
		private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

		// Token: 0x060005C7 RID: 1479
		[DllImport("gdi32.dll")]
		private static extern IntPtr DeleteObject(IntPtr hgdiobj);

		// Token: 0x060005C8 RID: 1480 RVA: 0x0001E554 File Offset: 0x0001D954
		[SuppressMessage("Microsoft.Reliability", "CA2000")]
		public FontRasterizer(FontDescription description)
		{
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			try
			{
				this.font = FontRasterizer.CreateFont(description);
				this.format = new StringFormat(StringFormat.GenericTypographic);
				this.brush = new SolidBrush(Color.White);
				this.CreateTemporaryBitmap(1, 1);
			}
			catch
			{
				this.Dispose();
				throw;
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0001E5D4 File Offset: 0x0001D9D4
		private static Font CreateFont(FontDescription description)
		{
			Font font = null;
			Font result;
			try
			{
				try
				{
					float emSize = FontRasterizer.FontSizePointsToPixels(description.Size);
					font = new Font(description.FontName, emSize, FontRasterizer.XnaFontStyleToGdiFontStyle(description.Style), GraphicsUnit.Pixel);
				}
				catch (ArgumentException ex)
				{
					string message = string.Format(CultureInfo.CurrentCulture, Resources.ErrorCreatingFont, new object[]
					{
						ex.Message
					});
					throw new InvalidContentException(message, description.Identity, ex);
				}
				string name = font.FontFamily.GetName(CultureInfo.CurrentCulture.LCID);
				string name2 = font.FontFamily.GetName(CultureInfo.InvariantCulture.LCID);
				if (!description.FontName.Equals(name, StringComparison.OrdinalIgnoreCase) && !description.FontName.Equals(name2, StringComparison.OrdinalIgnoreCase))
				{
					foreach (CultureInfo cultureInfo in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
					{
						string name3 = font.FontFamily.GetName(cultureInfo.LCID);
						if (description.FontName.Equals(name3, StringComparison.OrdinalIgnoreCase))
						{
							return font;
						}
					}
					string message2 = string.Format(CultureInfo.CurrentCulture, Resources.FontNotFound, new object[]
					{
						description.FontName
					});
					throw new InvalidContentException(message2, description.Identity);
				}
				result = font;
			}
			catch
			{
				if (font != null)
				{
					font.Dispose();
					font = null;
				}
				throw;
			}
			return result;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001E758 File Offset: 0x0001DB58
		private static float FontSizePointsToPixels(float points)
		{
			return points * 96f / 72f;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001E774 File Offset: 0x0001DB74
		public void Dispose()
		{
			if (this.font != null)
			{
				this.font.Dispose();
			}
			if (this.format != null)
			{
				this.format.Dispose();
			}
			if (this.brush != null)
			{
				this.brush.Dispose();
			}
			if (this.graphics != null)
			{
				this.graphics.Dispose();
			}
			if (this.bitmap != null)
			{
				this.bitmap.Dispose();
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001E7E0 File Offset: 0x0001DBE0
		public PixelBitmapContent<Color> Rasterize(char ch, out int characterY, out int characterHeight)
		{
			string text = ch.ToString();
			SizeF sizeF = this.graphics.MeasureString(text, this.font);
			int num = (int)Math.Ceiling((double)sizeF.Width);
			characterHeight = (int)Math.Ceiling((double)sizeF.Height);
			int num2 = 4 * num;
			int num3 = 2 * characterHeight;
			characterY = characterHeight / 2;
			if (num2 > this.bitmap.Width || num3 > this.bitmap.Height)
			{
				this.graphics.Dispose();
				this.bitmap.Dispose();
				this.CreateTemporaryBitmap(num2, num3);
			}
			this.graphics.Clear(Color.Black);
			this.graphics.DrawString(text, this.font, this.brush, (float)((num2 - num) / 2), (float)characterY, this.format);
			this.graphics.Flush();
			return this.GdiToXna(num2, num3, num);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001E8BC File Offset: 0x0001DCBC
		internal bool CheckForCharacterInFont(char ch)
		{
			IntPtr hdc = this.graphics.GetHdc();
			IntPtr intPtr = IntPtr.Zero;
			string text = ch.ToString();
			ushort[] array;
			try
			{
				intPtr = this.font.ToHfont();
				IntPtr hgdiobj = FontRasterizer.SelectObject(hdc, intPtr);
				array = new ushort[text.Length];
				FontRasterizer.GetGlyphIndices(hdc, text, text.Length, array, 1U);
				FontRasterizer.SelectObject(hdc, hgdiobj);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					FontRasterizer.DeleteObject(intPtr);
				}
				this.graphics.ReleaseHdc(hdc);
			}
			return array[0] != ushort.MaxValue;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001E96C File Offset: 0x0001DD6C
		private void CreateTemporaryBitmap(int width, int height)
		{
			this.bitmap = new Bitmap(width, height, PixelFormat.Format32bppRgb);
			this.graphics = Graphics.FromImage(this.bitmap);
			this.graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			this.graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
			this.graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001E9C0 File Offset: 0x0001DDC0
		private PixelBitmapContent<Color> GdiToXna(int renderedWidth, int renderedHeight, int gdiWidth)
		{
			if (renderedWidth <= 0 || renderedWidth > this.bitmap.Width)
			{
				throw new ArgumentOutOfRangeException("width");
			}
			if (renderedHeight <= 0 || renderedHeight > this.bitmap.Height)
			{
				throw new ArgumentOutOfRangeException("height");
			}
			int i = 0;
			int num = renderedWidth - 1;
			BitmapData bitmapData = null;
			PixelBitmapContent<Color> pixelBitmapContent;
			try
			{
				bitmapData = this.bitmap.LockBits(new Rectangle(0, 0, this.bitmap.Width, this.bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
				while (i < num)
				{
					if (!this.ColumnIsEmpty(i, renderedHeight, bitmapData))
					{
						break;
					}
					i++;
				}
				while (num >= i && this.ColumnIsEmpty(num, renderedHeight, bitmapData))
				{
					num--;
				}
				if (num < i)
				{
					i = 0;
					num = gdiWidth - 1;
				}
				int width = num - i + 1;
				pixelBitmapContent = new PixelBitmapContent<Color>(width, renderedHeight);
				for (int j = 0; j < renderedHeight; j++)
				{
					for (int k = i; k <= num; k++)
					{
						byte pixelR = FontRasterizer.GetPixelR(k, j, bitmapData);
						Color value = new Color((int)pixelR, (int)pixelR, (int)pixelR, (int)pixelR);
						pixelBitmapContent.SetPixel(k - i, j, value);
					}
				}
			}
			finally
			{
				if (bitmapData != null)
				{
					this.bitmap.UnlockBits(bitmapData);
				}
			}
			return pixelBitmapContent;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001EAF8 File Offset: 0x0001DEF8
		private bool ColumnIsEmpty(int x, int height, BitmapData data)
		{
			if (height < 0 || height > this.bitmap.Height)
			{
				throw new ArgumentOutOfRangeException("height");
			}
			if (x < 0 || x > this.bitmap.Width)
			{
				throw new ArgumentOutOfRangeException("x");
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			for (int i = 0; i < height; i++)
			{
				if (FontRasterizer.GetPixelR(x, i, data) != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001EB68 File Offset: 0x0001DF68
		private unsafe static byte GetPixelR(int x, int y, BitmapData data)
		{
			IntPtr intPtr;
			if (IntPtr.Size == 4)
			{
				intPtr = new IntPtr(data.Scan0.ToInt32() + data.Stride * y + 4 * x);
			}
			else
			{
				intPtr = new IntPtr(data.Scan0.ToInt64() + (long)(data.Stride * y) + (long)(4 * x));
			}
			int num = *(int*)intPtr.ToPointer();
			return (byte)(num >> 16);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001EBD4 File Offset: 0x0001DFD4
		private static FontStyle XnaFontStyleToGdiFontStyle(FontDescriptionStyle fontStyle)
		{
			FontStyle fontStyle2 = FontStyle.Regular;
			if ((fontStyle & FontDescriptionStyle.Bold) == FontDescriptionStyle.Bold)
			{
				fontStyle2 |= FontStyle.Bold;
			}
			if ((fontStyle & FontDescriptionStyle.Italic) == FontDescriptionStyle.Italic)
			{
				fontStyle2 |= FontStyle.Italic;
			}
			if (!false)
			{
				fontStyle2 = fontStyle2;
			}
			return fontStyle2;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001EC00 File Offset: 0x0001E000
		internal float GetFontLineHeight()
		{
			return this.font.GetHeight();
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001EC18 File Offset: 0x0001E018
		internal Font Font
		{
			get
			{
				return this.font;
			}
		}

		// Token: 0x040002DF RID: 735
		private const uint GGI_MARK_NONEXISTING_GLYPHS = 1U;

		// Token: 0x040002E0 RID: 736
		private Font font;

		// Token: 0x040002E1 RID: 737
		private StringFormat format;

		// Token: 0x040002E2 RID: 738
		private Brush brush;

		// Token: 0x040002E3 RID: 739
		private Graphics graphics;

		// Token: 0x040002E4 RID: 740
		private Bitmap bitmap;
	}
}
