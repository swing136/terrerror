using System;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E3 RID: 227
	public class PixelBitmapContent<T> : BitmapContent where T : struct, IEquatable<T>
	{
		// Token: 0x0600054C RID: 1356 RVA: 0x0001B38C File Offset: 0x0001A78C
		protected PixelBitmapContent()
		{
			PixelBitmapContent<T>.TypeInitialize();
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001B3A4 File Offset: 0x0001A7A4
		public PixelBitmapContent(int width, int height) : base(width, height)
		{
			PixelBitmapContent<T>.TypeInitialize();
			this.pixelData = new T[height][];
			for (int i = 0; i < height; i++)
			{
				this.pixelData[i] = new T[width];
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001B3E4 File Offset: 0x0001A7E4
		private static void TypeInitialize()
		{
			try
			{
				if (PixelBitmapContent<T>.pixelPacker == null)
				{
					PixelBitmapContent<T>.pixelPacker = VectorConverter.GetConverter<Vector4, T>();
				}
				if (PixelBitmapContent<T>.pixelUnpacker == null)
				{
					PixelBitmapContent<T>.pixelUnpacker = VectorConverter.GetConverter<T, Vector4>();
				}
				if (PixelBitmapContent<T>.pixelSize == 0)
				{
					PixelBitmapContent<T>.pixelSize = BitCopier.SizeOf(typeof(T));
				}
			}
			catch (NotSupportedException innerException)
			{
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.BadPixelBitmapType, new object[]
				{
					typeof(T)
				}), innerException);
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001B47C File Offset: 0x0001A87C
		public T[] GetRow(int y)
		{
			if (y < 0 || y >= base.Height)
			{
				throw new ArgumentOutOfRangeException("y");
			}
			return this.pixelData[y];
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001B4AC File Offset: 0x0001A8AC
		public T GetPixel(int x, int y)
		{
			if (x < 0 || x >= base.Width)
			{
				throw new ArgumentOutOfRangeException("x");
			}
			if (y < 0 || y >= base.Height)
			{
				throw new ArgumentOutOfRangeException("y");
			}
			return this.pixelData[y][x];
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001B4F8 File Offset: 0x0001A8F8
		public void SetPixel(int x, int y, T value)
		{
			if (x < 0 || x >= base.Width)
			{
				throw new ArgumentOutOfRangeException("x");
			}
			if (y < 0 || y >= base.Height)
			{
				throw new ArgumentOutOfRangeException("y");
			}
			this.pixelData[y][x] = value;
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001B544 File Offset: 0x0001A944
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x0001B558 File Offset: 0x0001A958
		[ContentSerializer(ElementName = "Pixels", CollectionItemName = "Row", AllowNull = false)]
		private T[][] PixelDataSerializationHelper
		{
			get
			{
				return this.pixelData;
			}
			set
			{
				if (value.Length != base.Height)
				{
					throw new ArgumentOutOfRangeException("value.Length");
				}
				for (int i = 0; i < value.Length; i++)
				{
					T[] array = value[i];
					if (array == null)
					{
						throw new ArgumentNullException("value[]");
					}
					if (array.Length != base.Width)
					{
						throw new ArgumentOutOfRangeException("value[].Length");
					}
				}
				this.pixelData = value;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001B5BC File Offset: 0x0001A9BC
		protected override bool TryCopyTo(BitmapContent destinationBitmap, Rectangle sourceRegion, Rectangle destinationRegion)
		{
			BitmapContent.ValidateCopyArguments(this, sourceRegion, destinationBitmap, destinationRegion);
			if (sourceRegion.Width != destinationRegion.Width || sourceRegion.Height != destinationRegion.Height)
			{
				return BitmapContent.InteropCopy(this, sourceRegion, destinationBitmap, destinationRegion);
			}
			Point sourceLocation = new Point(sourceRegion.X, sourceRegion.Y);
			PixelBitmapContent<T> pixelBitmapContent = destinationBitmap as PixelBitmapContent<T>;
			if (pixelBitmapContent != null)
			{
				PixelBitmapContent<T>.CopySameType(this, sourceLocation, pixelBitmapContent, destinationRegion);
				return true;
			}
			PixelBitmapContent<Vector4> pixelBitmapContent2 = destinationBitmap as PixelBitmapContent<Vector4>;
			if (pixelBitmapContent2 != null)
			{
				this.CopyToVector4(pixelBitmapContent2, sourceLocation, destinationRegion);
				return true;
			}
			return false;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001B63C File Offset: 0x0001AA3C
		protected override bool TryCopyFrom(BitmapContent sourceBitmap, Rectangle sourceRegion, Rectangle destinationRegion)
		{
			BitmapContent.ValidateCopyArguments(sourceBitmap, sourceRegion, this, destinationRegion);
			if (sourceRegion.Width != destinationRegion.Width || sourceRegion.Height != destinationRegion.Height)
			{
				return BitmapContent.InteropCopy(sourceBitmap, sourceRegion, this, destinationRegion);
			}
			Point sourceLocation = new Point(sourceRegion.X, sourceRegion.Y);
			PixelBitmapContent<T> pixelBitmapContent = sourceBitmap as PixelBitmapContent<T>;
			if (pixelBitmapContent != null)
			{
				PixelBitmapContent<T>.CopySameType(pixelBitmapContent, sourceLocation, this, destinationRegion);
				return true;
			}
			PixelBitmapContent<Vector4> pixelBitmapContent2 = sourceBitmap as PixelBitmapContent<Vector4>;
			if (pixelBitmapContent2 != null)
			{
				this.CopyFromVector4(pixelBitmapContent2, sourceLocation, destinationRegion);
				return true;
			}
			return false;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001B6BC File Offset: 0x0001AABC
		private static void CopySameType(PixelBitmapContent<T> sourceBitmap, Point sourceLocation, PixelBitmapContent<T> destinationBitmap, Rectangle destinationRegion)
		{
			int num;
			int num2;
			int num3;
			if (object.ReferenceEquals(sourceBitmap, destinationBitmap) && sourceLocation.Y < destinationRegion.Top)
			{
				num = destinationRegion.Height - 1;
				num2 = -1;
				num3 = -1;
			}
			else
			{
				num = 0;
				num2 = destinationRegion.Height;
				num3 = 1;
			}
			for (int num4 = num; num4 != num2; num4 += num3)
			{
				T[] row = sourceBitmap.GetRow(sourceLocation.Y + num4);
				T[] row2 = destinationBitmap.GetRow(destinationRegion.Y + num4);
				Array.Copy(row, sourceLocation.X, row2, destinationRegion.Left, destinationRegion.Width);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001B74C File Offset: 0x0001AB4C
		private void CopyFromVector4(PixelBitmapContent<Vector4> sourceBitmap, Point sourceLocation, Rectangle destinationRegion)
		{
			for (int i = 0; i < destinationRegion.Height; i++)
			{
				Vector4[] row = sourceBitmap.GetRow(sourceLocation.Y + i);
				T[] row2 = this.GetRow(destinationRegion.Y + i);
				for (int j = 0; j < destinationRegion.Width; j++)
				{
					row2[destinationRegion.Left + j] = PixelBitmapContent<T>.pixelPacker(row[sourceLocation.X + j]);
				}
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001B7CC File Offset: 0x0001ABCC
		private void CopyToVector4(PixelBitmapContent<Vector4> destinationBitmap, Point sourceLocation, Rectangle destinationRegion)
		{
			for (int i = 0; i < destinationRegion.Height; i++)
			{
				T[] row = this.GetRow(sourceLocation.Y + i);
				Vector4[] row2 = destinationBitmap.GetRow(destinationRegion.Y + i);
				for (int j = 0; j < destinationRegion.Width; j++)
				{
					row2[destinationRegion.Left + j] = PixelBitmapContent<T>.pixelUnpacker(row[sourceLocation.X + j]);
				}
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001B84C File Offset: 0x0001AC4C
		public override void SetPixelData(byte[] sourceData)
		{
			if (sourceData == null)
			{
				throw new ArgumentNullException("sourceData");
			}
			int num = PixelBitmapContent<T>.pixelSize * base.Width;
			if (sourceData.Length != num * base.Height)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.SetPixelDataBadSourceDataLength, new object[]
				{
					sourceData.Length,
					num * base.Height
				}));
			}
			for (int i = 0; i < base.Height; i++)
			{
				BitCopier.Copy<byte, T>(sourceData, i * num, PixelBitmapContent<T>.pixelSize, this.GetRow(i), 0, PixelBitmapContent<T>.pixelSize, PixelBitmapContent<T>.pixelSize, base.Width);
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001B8F0 File Offset: 0x0001ACF0
		public override byte[] GetPixelData()
		{
			int num = PixelBitmapContent<T>.pixelSize * base.Width;
			byte[] array = new byte[num * base.Height];
			for (int i = 0; i < base.Height; i++)
			{
				BitCopier.Copy<T, byte>(this.GetRow(i), 0, PixelBitmapContent<T>.pixelSize, array, i * num, PixelBitmapContent<T>.pixelSize, PixelBitmapContent<T>.pixelSize, base.Width);
			}
			return array;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001B950 File Offset: 0x0001AD50
		public void ReplaceColor(T originalColor, T newColor)
		{
			foreach (T[] array2 in this.pixelData)
			{
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j].Equals(originalColor))
					{
						array2[j] = newColor;
					}
				}
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001B9A4 File Offset: 0x0001ADA4
		public override bool TryGetFormat(out SurfaceFormat format)
		{
			return VectorConverter.TryGetSurfaceFormat(typeof(T), out format);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001B9C4 File Offset: 0x0001ADC4
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "PixelBitmapContent<{0}>, {1}x{2}", new object[]
			{
				typeof(T).Name,
				base.Width,
				base.Height
			});
		}

		// Token: 0x040002BB RID: 699
		private T[][] pixelData;

		// Token: 0x040002BC RID: 700
		private static Converter<Vector4, T> pixelPacker;

		// Token: 0x040002BD RID: 701
		private static Converter<T, Vector4> pixelUnpacker;

		// Token: 0x040002BE RID: 702
		private static int pixelSize;
	}
}
