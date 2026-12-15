using System;
using Microsoft.Xna.Framework;
using ReLogic.Threading;
using Terraria.Utilities;

namespace Terraria.Graphics.Light
{
	// Token: 0x020004A6 RID: 1190
	public class LightMap
	{
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06002D5C RID: 11612 RVA: 0x005A8864 File Offset: 0x005A6A64
		// (set) Token: 0x06002D5D RID: 11613 RVA: 0x005A886C File Offset: 0x005A6A6C
		public int NonVisiblePadding { get; set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06002D5E RID: 11614 RVA: 0x005A8875 File Offset: 0x005A6A75
		// (set) Token: 0x06002D5F RID: 11615 RVA: 0x005A887D File Offset: 0x005A6A7D
		public int Width { get; private set; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x005A8886 File Offset: 0x005A6A86
		// (set) Token: 0x06002D61 RID: 11617 RVA: 0x005A888E File Offset: 0x005A6A8E
		public int Height { get; private set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x005A8897 File Offset: 0x005A6A97
		// (set) Token: 0x06002D63 RID: 11619 RVA: 0x005A889F File Offset: 0x005A6A9F
		public float LightDecayThroughAir { get; set; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x005A88A8 File Offset: 0x005A6AA8
		// (set) Token: 0x06002D65 RID: 11621 RVA: 0x005A88B0 File Offset: 0x005A6AB0
		public float LightDecayThroughSolid { get; set; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x005A88B9 File Offset: 0x005A6AB9
		// (set) Token: 0x06002D67 RID: 11623 RVA: 0x005A88C1 File Offset: 0x005A6AC1
		public float LightDecayThroughCrackedBrick { get; set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x005A88CA File Offset: 0x005A6ACA
		// (set) Token: 0x06002D69 RID: 11625 RVA: 0x005A88D2 File Offset: 0x005A6AD2
		public Vector3 LightDecayThroughWater { get; set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x005A88DB File Offset: 0x005A6ADB
		// (set) Token: 0x06002D6B RID: 11627 RVA: 0x005A88E3 File Offset: 0x005A6AE3
		public Vector3 LightDecayThroughHoney { get; set; }

		// Token: 0x170003DA RID: 986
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

		// Token: 0x06002D6E RID: 11630 RVA: 0x005A8918 File Offset: 0x005A6B18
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

		// Token: 0x06002D6F RID: 11631 RVA: 0x005A89D5 File Offset: 0x005A6BD5
		public void GetLight(int x, int y, out Vector3 color)
		{
			color = this._colors[this.IndexOf(x, y)];
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x005A89F0 File Offset: 0x005A6BF0
		public LightMaskMode GetMask(int x, int y)
		{
			return this._mask[this.IndexOf(x, y)];
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x005A8A04 File Offset: 0x005A6C04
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

		// Token: 0x06002D72 RID: 11634 RVA: 0x005A8A6F File Offset: 0x005A6C6F
		public void SetMaskAt(int x, int y, LightMaskMode mode)
		{
			this._mask[this.IndexOf(x, y)] = mode;
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x005A8A81 File Offset: 0x005A6C81
		public void Blur()
		{
			this.BlurPass();
			this.BlurPass();
			this._random.NextSeed();
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x005A8A9A File Offset: 0x005A6C9A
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

		// Token: 0x06002D75 RID: 11637 RVA: 0x005A8AD0 File Offset: 0x005A6CD0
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

		// Token: 0x06002D76 RID: 11638 RVA: 0x005A8DF0 File Offset: 0x005A6FF0
		private int IndexOf(int x, int y)
		{
			return x * this.Height + y;
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x005A8DFC File Offset: 0x005A6FFC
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

		// Token: 0x04005E1B RID: 24091
		private Vector3[] _colors;

		// Token: 0x04005E1C RID: 24092
		private LightMaskMode[] _mask;

		// Token: 0x04005E22 RID: 24098
		private FastRandom _random = FastRandom.CreateWithRandomSeed();

		// Token: 0x04005E23 RID: 24099
		private const int DEFAULT_WIDTH = 203;

		// Token: 0x04005E24 RID: 24100
		private const int DEFAULT_HEIGHT = 203;
	}
}
