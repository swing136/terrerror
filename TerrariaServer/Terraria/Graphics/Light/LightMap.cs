using System;
using Microsoft.Xna.Framework;
using ReLogic.Threading;
using Terraria.Utilities;

namespace Terraria.Graphics.Light
{
	// Token: 0x0200047F RID: 1151
	public class LightMap
	{
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06002B85 RID: 11141 RVA: 0x00595818 File Offset: 0x00593A18
		// (set) Token: 0x06002B86 RID: 11142 RVA: 0x00595820 File Offset: 0x00593A20
		public int NonVisiblePadding { get; set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06002B87 RID: 11143 RVA: 0x00595829 File Offset: 0x00593A29
		// (set) Token: 0x06002B88 RID: 11144 RVA: 0x00595831 File Offset: 0x00593A31
		public int Width { get; private set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06002B89 RID: 11145 RVA: 0x0059583A File Offset: 0x00593A3A
		// (set) Token: 0x06002B8A RID: 11146 RVA: 0x00595842 File Offset: 0x00593A42
		public int Height { get; private set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x0059584B File Offset: 0x00593A4B
		// (set) Token: 0x06002B8C RID: 11148 RVA: 0x00595853 File Offset: 0x00593A53
		public float LightDecayThroughAir { get; set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x0059585C File Offset: 0x00593A5C
		// (set) Token: 0x06002B8E RID: 11150 RVA: 0x00595864 File Offset: 0x00593A64
		public float LightDecayThroughSolid { get; set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x0059586D File Offset: 0x00593A6D
		// (set) Token: 0x06002B90 RID: 11152 RVA: 0x00595875 File Offset: 0x00593A75
		public float LightDecayThroughCrackedBrick { get; set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x0059587E File Offset: 0x00593A7E
		// (set) Token: 0x06002B92 RID: 11154 RVA: 0x00595886 File Offset: 0x00593A86
		public Vector3 LightDecayThroughWater { get; set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x0059588F File Offset: 0x00593A8F
		// (set) Token: 0x06002B94 RID: 11156 RVA: 0x00595897 File Offset: 0x00593A97
		public Vector3 LightDecayThroughHoney { get; set; }

		// Token: 0x17000376 RID: 886
		public Vector3 this[int x, int y]
		{
			get
			{
				return this._colors[this.IndexOf(x, y)];
			}
			set
			{
				this._colors[this.IndexOf(x, y)] = value;
			}
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x005958CC File Offset: 0x00593ACC
		public LightMap()
		{
			this.LightDecayThroughAir = 0.91f;
			this.LightDecayThroughSolid = 0.56f;
			this.LightDecayThroughCrackedBrick = 0.8f;
			this.LightDecayThroughWater = new Vector3(0.88f, 0.96f, 1.015f) * 0.91f;
			this.LightDecayThroughHoney = new Vector3(0.75f, 0.7f, 0.6f) * 0.91f;
			this.Width = 203;
			this.Height = 203;
			this._colors = new Vector3[41209];
			this._mask = new LightMaskMode[41209];
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x00595989 File Offset: 0x00593B89
		public void GetLight(int x, int y, out Vector3 color)
		{
			color = this._colors[this.IndexOf(x, y)];
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x005959A4 File Offset: 0x00593BA4
		public LightMaskMode GetMask(int x, int y)
		{
			return this._mask[this.IndexOf(x, y)];
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x005959B8 File Offset: 0x00593BB8
		public void Clear()
		{
			for (int i = 0; i < this._colors.Length; i++)
			{
				this._colors[i].X = 0f;
				this._colors[i].Y = 0f;
				this._colors[i].Z = 0f;
				this._mask[i] = LightMaskMode.None;
			}
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x00595A23 File Offset: 0x00593C23
		public void SetMaskAt(int x, int y, LightMaskMode mode)
		{
			this._mask[this.IndexOf(x, y)] = mode;
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x00595A35 File Offset: 0x00593C35
		public void Blur()
		{
			this.BlurPass();
			this.BlurPass();
			this._random.NextSeed();
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x00595A4E File Offset: 0x00593C4E
		private void BlurPass()
		{
			FastParallel.For(0, this.Width, delegate(int start, int end, object context)
			{
				for (int i = start; i < end; i++)
				{
					this.BlurLine(this.IndexOf(i, 0), this.IndexOf(i, this.Height - 1 - this.NonVisiblePadding), 1);
					this.BlurLine(this.IndexOf(i, this.Height - 1), this.IndexOf(i, this.NonVisiblePadding), -1);
				}
			}, null);
			FastParallel.For(0, this.Height, delegate(int start, int end, object context)
			{
				for (int i = start; i < end; i++)
				{
					this.BlurLine(this.IndexOf(0, i), this.IndexOf(this.Width - 1 - this.NonVisiblePadding, i), this.Height);
					this.BlurLine(this.IndexOf(this.Width - 1, i), this.IndexOf(this.NonVisiblePadding, i), -this.Height);
				}
			}, null);
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x00595A84 File Offset: 0x00593C84
		private void BlurLine(int startIndex, int endIndex, int stride)
		{
			Vector3 zero = Vector3.Zero;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			for (int num = startIndex; num != endIndex + stride; num += stride)
			{
				if (zero.X < this._colors[num].X)
				{
					zero.X = this._colors[num].X;
					flag = false;
				}
				else if (!flag)
				{
					if (zero.X < 0.0185f)
					{
						flag = true;
					}
					else
					{
						this._colors[num].X = zero.X;
					}
				}
				if (zero.Y < this._colors[num].Y)
				{
					zero.Y = this._colors[num].Y;
					flag2 = false;
				}
				else if (!flag2)
				{
					if (zero.Y < 0.0185f)
					{
						flag2 = true;
					}
					else
					{
						this._colors[num].Y = zero.Y;
					}
				}
				if (zero.Z < this._colors[num].Z)
				{
					zero.Z = this._colors[num].Z;
					flag3 = false;
				}
				else if (!flag3)
				{
					if (zero.Z < 0.0185f)
					{
						flag3 = true;
					}
					else
					{
						this._colors[num].Z = zero.Z;
					}
				}
				if (!flag || !flag3 || !flag2)
				{
					switch (this._mask[num])
					{
					case LightMaskMode.None:
						if (!flag)
						{
							zero.X *= this.LightDecayThroughAir;
						}
						if (!flag2)
						{
							zero.Y *= this.LightDecayThroughAir;
						}
						if (!flag3)
						{
							zero.Z *= this.LightDecayThroughAir;
						}
						break;
					case LightMaskMode.Solid:
						if (!flag)
						{
							zero.X *= this.LightDecayThroughSolid;
						}
						if (!flag2)
						{
							zero.Y *= this.LightDecayThroughSolid;
						}
						if (!flag3)
						{
							zero.Z *= this.LightDecayThroughSolid;
						}
						break;
					case LightMaskMode.Water:
					{
						float num2 = (float)this._random.WithModifier((ulong)((long)num)).Next(98, 100) / 100f;
						if (!flag)
						{
							zero.X *= this.LightDecayThroughWater.X * num2;
						}
						if (!flag2)
						{
							zero.Y *= this.LightDecayThroughWater.Y * num2;
						}
						if (!flag3)
						{
							zero.Z *= this.LightDecayThroughWater.Z * num2;
						}
						break;
					}
					case LightMaskMode.Honey:
						if (!flag)
						{
							zero.X *= this.LightDecayThroughHoney.X;
						}
						if (!flag2)
						{
							zero.Y *= this.LightDecayThroughHoney.Y;
						}
						if (!flag3)
						{
							zero.Z *= this.LightDecayThroughHoney.Z;
						}
						break;
					case LightMaskMode.CrackedBricks:
						if (!flag)
						{
							zero.X *= this.LightDecayThroughCrackedBrick;
						}
						if (!flag2)
						{
							zero.Y *= this.LightDecayThroughCrackedBrick;
						}
						if (!flag3)
						{
							zero.Z *= this.LightDecayThroughCrackedBrick;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x00595DA4 File Offset: 0x00593FA4
		private int IndexOf(int x, int y)
		{
			return x * this.Height + y;
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x00595DB0 File Offset: 0x00593FB0
		public void SetSize(int width, int height)
		{
			if (width * height > this._colors.Length)
			{
				this._colors = new Vector3[width * height];
				this._mask = new LightMaskMode[width * height];
			}
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x04005CD3 RID: 23763
		private Vector3[] _colors;

		// Token: 0x04005CD4 RID: 23764
		private LightMaskMode[] _mask;

		// Token: 0x04005CDA RID: 23770
		private FastRandom _random = FastRandom.CreateWithRandomSeed();

		// Token: 0x04005CDB RID: 23771
		private const int DEFAULT_WIDTH = 203;

		// Token: 0x04005CDC RID: 23772
		private const int DEFAULT_HEIGHT = 203;
	}
}
