using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Interop;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000DC RID: 220
	public abstract class BitmapContent : ContentItem
	{
		// Token: 0x06000520 RID: 1312 RVA: 0x0001ABCC File Offset: 0x00019FCC
		protected BitmapContent()
		{
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001ABE0 File Offset: 0x00019FE0
		protected BitmapContent(int width, int height)
		{
			if (width <= 0)
			{
				throw new ArgumentOutOfRangeException("width", Resources.BadBitmapSize);
			}
			if (height <= 0)
			{
				throw new ArgumentOutOfRangeException("height", Resources.BadBitmapSize);
			}
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001AC2C File Offset: 0x0001A02C
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x0001AC40 File Offset: 0x0001A040
		[ContentSerializer]
		public int Width
		{
			get
			{
				return this.width;
			}
			private set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value", Resources.BadBitmapSize);
				}
				this.width = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001AC68 File Offset: 0x0001A068
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0001AC7C File Offset: 0x0001A07C
		[ContentSerializer]
		public int Height
		{
			get
			{
				return this.height;
			}
			private set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.height = value;
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001ACA0 File Offset: 0x0001A0A0
		public static void Copy(BitmapContent sourceBitmap, BitmapContent destinationBitmap)
		{
			if (sourceBitmap == null)
			{
				throw new ArgumentNullException("sourceBitmap");
			}
			if (destinationBitmap == null)
			{
				throw new ArgumentNullException("destinationBitmap");
			}
			BitmapContent.Copy(sourceBitmap, new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height), destinationBitmap, new Rectangle(0, 0, destinationBitmap.Width, destinationBitmap.Height));
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001ACF8 File Offset: 0x0001A0F8
		public static void Copy(BitmapContent sourceBitmap, Rectangle sourceRegion, BitmapContent destinationBitmap, Rectangle destinationRegion)
		{
			BitmapContent.ValidateCopyArguments(sourceBitmap, sourceRegion, destinationBitmap, destinationRegion);
			if (sourceBitmap.TryCopyTo(destinationBitmap, sourceRegion, destinationRegion))
			{
				return;
			}
			if (destinationBitmap.TryCopyFrom(sourceBitmap, sourceRegion, destinationRegion))
			{
				return;
			}
			BitmapContent bitmapContent = new PixelBitmapContent<Vector4>(destinationRegion.Width, destinationRegion.Height);
			Rectangle rectangle = new Rectangle(0, 0, bitmapContent.Width, bitmapContent.Height);
			if (sourceBitmap.TryCopyTo(bitmapContent, sourceRegion, rectangle) && destinationBitmap.TryCopyFrom(bitmapContent, rectangle, destinationRegion))
			{
				return;
			}
			BitmapContent bitmapContent2 = new PixelBitmapContent<Vector4>(sourceBitmap.Width, sourceBitmap.Height);
			BitmapContent bitmapContent3 = new PixelBitmapContent<Vector4>(destinationBitmap.Width, destinationBitmap.Height);
			Rectangle rectangle2 = new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height);
			Rectangle rectangle3 = new Rectangle(0, 0, destinationBitmap.Width, destinationBitmap.Height);
			if (sourceBitmap.TryCopyTo(bitmapContent2, rectangle2, rectangle2) && destinationBitmap.TryCopyTo(bitmapContent3, rectangle3, rectangle3) && bitmapContent3.TryCopyFrom(bitmapContent2, sourceRegion, destinationRegion) && destinationBitmap.TryCopyFrom(bitmapContent3, rectangle3, rectangle3))
			{
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001ADEC File Offset: 0x0001A1EC
		protected static void ValidateCopyArguments(BitmapContent sourceBitmap, Rectangle sourceRegion, BitmapContent destinationBitmap, Rectangle destinationRegion)
		{
			if (sourceBitmap == null)
			{
				throw new ArgumentNullException("sourceBitmap");
			}
			if (destinationBitmap == null)
			{
				throw new ArgumentNullException("destinationBitmap");
			}
			if (sourceRegion.Left < 0 || sourceRegion.Top < 0 || sourceRegion.Width < 0 || sourceRegion.Height < 0 || sourceRegion.Right > sourceBitmap.Width || sourceRegion.Bottom > sourceBitmap.Height)
			{
				throw new ArgumentOutOfRangeException("sourceRegion");
			}
			if (destinationRegion.Left < 0 || destinationRegion.Top < 0 || destinationRegion.Width < 0 || destinationRegion.Height < 0 || destinationRegion.Right > destinationBitmap.Width || destinationRegion.Bottom > destinationBitmap.Height)
			{
				throw new ArgumentOutOfRangeException("destinationRegion");
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001AEB8 File Offset: 0x0001A2B8
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		internal static bool InteropCopy(BitmapContent sourceBitmap, Rectangle sourceRegion, BitmapContent destinationBitmap, Rectangle destinationRegion)
		{
			BitmapContent.ValidateCopyArguments(sourceBitmap, sourceRegion, destinationBitmap, destinationRegion);
			bool result = false;
			SurfaceFormat surfaceFormat;
			SurfaceFormat surfaceFormat2;
			if (destinationBitmap.TryGetFormat(out surfaceFormat) && sourceBitmap.TryGetFormat(out surfaceFormat2))
			{
				if (surfaceFormat2 != surfaceFormat)
				{
					if (surfaceFormat2 == SurfaceFormat.NormalizedByte2 || surfaceFormat2 == SurfaceFormat.NormalizedByte4 || surfaceFormat == SurfaceFormat.NormalizedByte2 || surfaceFormat == SurfaceFormat.NormalizedByte4)
					{
						return false;
					}
					if (surfaceFormat2 == SurfaceFormat.Rg32 || surfaceFormat2 == SurfaceFormat.Single || surfaceFormat2 == SurfaceFormat.Vector2 || surfaceFormat2 == SurfaceFormat.HalfSingle || surfaceFormat2 == SurfaceFormat.HalfVector2)
					{
						return false;
					}
				}
				byte[] pixelData = sourceBitmap.GetPixelData();
				byte[] pixelData2 = destinationBitmap.GetPixelData();
				try
				{
					ImageProcessor.Convert(sourceBitmap.Width, sourceBitmap.Height, surfaceFormat2, new Rectangle?(sourceRegion), pixelData, destinationBitmap.Width, destinationBitmap.Height, surfaceFormat, new Rectangle?(destinationRegion), pixelData2);
					destinationBitmap.SetPixelData(pixelData2);
					result = true;
				}
				catch
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600052A RID: 1322
		protected abstract bool TryCopyTo(BitmapContent destinationBitmap, Rectangle sourceRegion, Rectangle destinationRegion);

		// Token: 0x0600052B RID: 1323
		protected abstract bool TryCopyFrom(BitmapContent sourceBitmap, Rectangle sourceRegion, Rectangle destinationRegion);

		// Token: 0x0600052C RID: 1324
		public abstract void SetPixelData(byte[] sourceData);

		// Token: 0x0600052D RID: 1325
		public abstract byte[] GetPixelData();

		// Token: 0x0600052E RID: 1326
		public abstract bool TryGetFormat(out SurfaceFormat format);

		// Token: 0x0600052F RID: 1327 RVA: 0x0001AF88 File Offset: 0x0001A388
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}, {1}x{2}", new object[]
			{
				base.GetType().Name,
				this.Width,
				this.Height
			});
		}

		// Token: 0x040002B0 RID: 688
		private int width;

		// Token: 0x040002B1 RID: 689
		private int height;
	}
}
