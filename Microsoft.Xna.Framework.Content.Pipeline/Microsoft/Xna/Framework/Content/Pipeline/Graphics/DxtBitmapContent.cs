using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000DD RID: 221
	public abstract class DxtBitmapContent : BitmapContent
	{
		// Token: 0x06000530 RID: 1328 RVA: 0x0001AFD8 File Offset: 0x0001A3D8
		protected DxtBitmapContent(int blockSize)
		{
			this.blockSize = blockSize;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001AFF4 File Offset: 0x0001A3F4
		protected DxtBitmapContent(int blockSize, int width, int height) : base(width, height)
		{
			this.blockSize = blockSize;
			this.pixelData = new byte[DxtBitmapContent.PixelDataSize(blockSize, width, height)];
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001B024 File Offset: 0x0001A424
		protected override bool TryCopyTo(BitmapContent destinationBitmap, Rectangle sourceRegion, Rectangle destinationRegion)
		{
			return BitmapContent.InteropCopy(this, sourceRegion, destinationBitmap, destinationRegion);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001B03C File Offset: 0x0001A43C
		protected override bool TryCopyFrom(BitmapContent sourceBitmap, Rectangle sourceRegion, Rectangle destinationRegion)
		{
			return BitmapContent.InteropCopy(sourceBitmap, sourceRegion, this, destinationRegion);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001B054 File Offset: 0x0001A454
		public override void SetPixelData(byte[] sourceData)
		{
			if (sourceData == null)
			{
				throw new ArgumentNullException("sourceData");
			}
			if (sourceData.Length != this.pixelData.Length)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.SetPixelDataBadSourceDataLength, new object[]
				{
					sourceData.Length,
					this.pixelData.Length
				}));
			}
			this.pixelData = (byte[])sourceData.Clone();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001B0C8 File Offset: 0x0001A4C8
		public override byte[] GetPixelData()
		{
			return (byte[])this.pixelData.Clone();
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001B0E8 File Offset: 0x0001A4E8
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0001B0FC File Offset: 0x0001A4FC
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		[ContentSerializer(ElementName = "Pixels", AllowNull = false)]
		private byte[] PixelDataSerializationHelper
		{
			get
			{
				return this.pixelData;
			}
			set
			{
				if (value.Length != DxtBitmapContent.PixelDataSize(this.blockSize, base.Width, base.Height))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.pixelData = value;
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001B138 File Offset: 0x0001A538
		private static int PixelDataSize(int blockSize, int width, int height)
		{
			width = width + 3 >> 2;
			height = height + 3 >> 2;
			return width * height * blockSize;
		}

		// Token: 0x040002B2 RID: 690
		private byte[] pixelData;

		// Token: 0x040002B3 RID: 691
		private int blockSize;
	}
}
