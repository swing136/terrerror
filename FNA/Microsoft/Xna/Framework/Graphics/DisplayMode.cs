using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200007D RID: 125
	[Serializable]
	public class DisplayMode
	{
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x00024D4C File Offset: 0x00022F4C
		public float AspectRatio
		{
			get
			{
				return (float)this.Width / (float)this.Height;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x00024D5D File Offset: 0x00022F5D
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x00024D65 File Offset: 0x00022F65
		public SurfaceFormat Format { get; private set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x00024D6E File Offset: 0x00022F6E
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x00024D76 File Offset: 0x00022F76
		public int Height { get; private set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x00024D7F File Offset: 0x00022F7F
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x00024D87 File Offset: 0x00022F87
		public int Width { get; private set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x00024D90 File Offset: 0x00022F90
		public Rectangle TitleSafeArea
		{
			get
			{
				return new Rectangle(0, 0, this.Width, this.Height);
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x00024DA5 File Offset: 0x00022FA5
		internal DisplayMode(int width, int height, SurfaceFormat format)
		{
			this.Width = width;
			this.Height = height;
			this.Format = format;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00024DC2 File Offset: 0x00022FC2
		public static bool operator !=(DisplayMode left, DisplayMode right)
		{
			return !(left == right);
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x00024DCE File Offset: 0x00022FCE
		public static bool operator ==(DisplayMode left, DisplayMode right)
		{
			return left == right || (left != null && right != null && (left.Format == right.Format && left.Height == right.Height) && left.Width == right.Width);
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x00024E0A File Offset: 0x0002300A
		public override bool Equals(object obj)
		{
			return obj as DisplayMode == this;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00024E18 File Offset: 0x00023018
		public override int GetHashCode()
		{
			return this.Width.GetHashCode() ^ this.Height.GetHashCode() ^ this.Format.GetHashCode();
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00024E58 File Offset: 0x00023058
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{{Width:",
				this.Width.ToString(),
				" Height:",
				this.Height.ToString(),
				" Format:",
				this.Format.ToString(),
				"}}"
			});
		}
	}
}
