using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria
{
	// Token: 0x020000C2 RID: 194
	public class Tile
	{
		// Token: 0x060011B0 RID: 4528 RVA: 0x0042355C File Offset: 0x0042175C
		public Tile()
		{
			this.type = 0;
			this.wall = 0;
			this.liquid = 0;
			this.sTileHeader = 0;
			this.bTileHeader = 0;
			this.bTileHeader2 = 0;
			this.bTileHeader3 = 0;
			this.frameX = 0;
			this.frameY = 0;
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00005C44 File Offset: 0x00003E44
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x004235B0 File Offset: 0x004217B0
		public void ClearEverything()
		{
			this.type = 0;
			this.wall = 0;
			this.liquid = 0;
			this.sTileHeader = 0;
			this.bTileHeader = 0;
			this.bTileHeader2 = 0;
			this.bTileHeader3 = 0;
			this.frameX = 0;
			this.frameY = 0;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x004235FC File Offset: 0x004217FC
		public void ClearTile()
		{
			this.ClearSlope();
			this.active(false);
			this.inActive(false);
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00423612 File Offset: 0x00421812
		public void ClearSlope()
		{
			this.slope(0);
			this.halfBrick(false);
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x00423622 File Offset: 0x00421822
		public void ClearTileAndPaint()
		{
			this.ClearTile();
			this.ClearBlockPaintAndCoating();
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x00423630 File Offset: 0x00421830
		public void CopyFrom(Tile from)
		{
			this.type = from.type;
			this.wall = from.wall;
			this.liquid = from.liquid;
			this.sTileHeader = from.sTileHeader;
			this.bTileHeader = from.bTileHeader;
			this.bTileHeader2 = from.bTileHeader2;
			this.bTileHeader3 = from.bTileHeader3;
			this.frameX = from.frameX;
			this.frameY = from.frameY;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x004236AC File Offset: 0x004218AC
		public int collisionType
		{
			get
			{
				if (!this.active())
				{
					return 0;
				}
				if (this.halfBrick())
				{
					return 2;
				}
				if (this.slope() > 0)
				{
					return (int)(2 + this.slope());
				}
				if (Main.tileSolid[(int)this.type] && !Main.tileSolidTop[(int)this.type])
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00423700 File Offset: 0x00421900
		public bool isTheSameAs(Tile compTile)
		{
			if (compTile == null)
			{
				return false;
			}
			if (this.sTileHeader != compTile.sTileHeader)
			{
				return false;
			}
			if (this.active())
			{
				if (this.type != compTile.type)
				{
					return false;
				}
				if (Main.tileFrameImportant[(int)this.type] && (this.frameX != compTile.frameX || this.frameY != compTile.frameY))
				{
					return false;
				}
			}
			if (this.wall != compTile.wall || this.liquid != compTile.liquid)
			{
				return false;
			}
			if (compTile.liquid == 0)
			{
				if (this.wallColor() != compTile.wallColor())
				{
					return false;
				}
				if (this.wire4() != compTile.wire4())
				{
					return false;
				}
			}
			else if (this.bTileHeader != compTile.bTileHeader)
			{
				return false;
			}
			return this.invisibleBlock() == compTile.invisibleBlock() && this.invisibleWall() == compTile.invisibleWall() && this.fullbrightBlock() == compTile.fullbrightBlock() && this.fullbrightWall() == compTile.fullbrightWall();
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x004237F8 File Offset: 0x004219F8
		public int blockType()
		{
			if (this.halfBrick())
			{
				return 1;
			}
			int num = (int)this.slope();
			if (num > 0)
			{
				num++;
			}
			return num;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0042381F File Offset: 0x00421A1F
		public void liquidType(int liquidType)
		{
			if (liquidType == 0)
			{
				this.bTileHeader &= 159;
				return;
			}
			if (liquidType == 1)
			{
				this.lava(true);
				return;
			}
			if (liquidType == 2)
			{
				this.honey(true);
				return;
			}
			if (liquidType == 3)
			{
				this.shimmer(true);
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0042385B File Offset: 0x00421A5B
		public byte liquidType()
		{
			return (byte)((this.bTileHeader & 96) >> 5);
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00423869 File Offset: 0x00421A69
		public bool nactive()
		{
			return (this.sTileHeader & 96) == 32;
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0042387B File Offset: 0x00421A7B
		public void ResetToType(ushort type)
		{
			this.liquid = 0;
			this.sTileHeader = 32;
			this.bTileHeader = 0;
			this.bTileHeader2 = 0;
			this.bTileHeader3 = 0;
			this.frameX = 0;
			this.frameY = 0;
			this.type = type;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x004238B6 File Offset: 0x00421AB6
		internal void ClearMetadata()
		{
			this.liquid = 0;
			this.sTileHeader = 0;
			this.bTileHeader = 0;
			this.bTileHeader2 = 0;
			this.bTileHeader3 = 0;
			this.frameX = 0;
			this.frameY = 0;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x004238EC File Offset: 0x00421AEC
		public Color actColor(Color oldColor)
		{
			if (!this.inActive())
			{
				return oldColor;
			}
			double num = 0.4;
			return new Color((int)((byte)(num * (double)oldColor.R)), (int)((byte)(num * (double)oldColor.G)), (int)((byte)(num * (double)oldColor.B)), (int)oldColor.A);
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x0042393A File Offset: 0x00421B3A
		public void actColor(ref Vector3 oldColor)
		{
			if (!this.inActive())
			{
				return;
			}
			oldColor *= 0.4f;
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0042395C File Offset: 0x00421B5C
		public bool topSlope()
		{
			byte b = this.slope();
			return b == 1 || b == 2;
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0042397C File Offset: 0x00421B7C
		public bool bottomSlope()
		{
			byte b = this.slope();
			return b == 3 || b == 4;
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x0042399C File Offset: 0x00421B9C
		public bool leftSlope()
		{
			byte b = this.slope();
			return b == 2 || b == 4;
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x004239BC File Offset: 0x00421BBC
		public bool rightSlope()
		{
			byte b = this.slope();
			return b == 1 || b == 3;
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x004239DA File Offset: 0x00421BDA
		public bool HasSameSlope(Tile tile)
		{
			return (this.sTileHeader & 29696) == (tile.sTileHeader & 29696);
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x004239F6 File Offset: 0x00421BF6
		public byte wallColor()
		{
			return this.bTileHeader & 31;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00423A02 File Offset: 0x00421C02
		public void wallColor(byte wallColor)
		{
			this.bTileHeader = ((this.bTileHeader & 224) | wallColor);
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00423A19 File Offset: 0x00421C19
		public bool lava()
		{
			return (this.bTileHeader & 96) == 32;
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00423A28 File Offset: 0x00421C28
		public void lava(bool lava)
		{
			if (lava)
			{
				this.bTileHeader = ((this.bTileHeader & 159) | 32);
				return;
			}
			this.bTileHeader &= 223;
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x00423A57 File Offset: 0x00421C57
		public bool honey()
		{
			return (this.bTileHeader & 96) == 64;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00423A66 File Offset: 0x00421C66
		public void honey(bool honey)
		{
			if (honey)
			{
				this.bTileHeader = ((this.bTileHeader & 159) | 64);
				return;
			}
			this.bTileHeader &= 191;
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00423A95 File Offset: 0x00421C95
		public bool shimmer()
		{
			return (this.bTileHeader & 96) == 96;
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00423AA4 File Offset: 0x00421CA4
		public void shimmer(bool shimmer)
		{
			if (shimmer)
			{
				this.bTileHeader = ((this.bTileHeader & 159) | 96);
				return;
			}
			this.bTileHeader &= 159;
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00423AD3 File Offset: 0x00421CD3
		public bool water()
		{
			return this.liquidType() == 0;
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x00423ADE File Offset: 0x00421CDE
		public bool anyWater()
		{
			return this.liquid > 0 && this.water();
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x00423AF1 File Offset: 0x00421CF1
		public bool anyLava()
		{
			return this.liquid > 0 && this.lava();
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x00423B04 File Offset: 0x00421D04
		public bool anyHoney()
		{
			return this.liquid > 0 && this.honey();
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00423B17 File Offset: 0x00421D17
		public bool anyShimmer()
		{
			return this.liquid > 0 && this.shimmer();
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00423B2A File Offset: 0x00421D2A
		public bool wire4()
		{
			return (this.bTileHeader & 128) == 128;
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00423B3F File Offset: 0x00421D3F
		public void wire4(bool wire4)
		{
			if (wire4)
			{
				this.bTileHeader |= 128;
				return;
			}
			this.bTileHeader &= 127;
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00423B68 File Offset: 0x00421D68
		public int wallFrameX()
		{
			return (int)((this.bTileHeader2 & 15) * 36);
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00423B76 File Offset: 0x00421D76
		public void wallFrameX(int wallFrameX)
		{
			this.bTileHeader2 = (byte)((int)(this.bTileHeader2 & 240) | (wallFrameX / 36 & 15));
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x00423B93 File Offset: 0x00421D93
		public byte frameNumber()
		{
			return (byte)((this.bTileHeader2 & 48) >> 4);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00423BA1 File Offset: 0x00421DA1
		public void frameNumber(byte frameNumber)
		{
			this.bTileHeader2 = (byte)((int)(this.bTileHeader2 & 207) | (int)(frameNumber & 3) << 4);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00423BBC File Offset: 0x00421DBC
		public byte wallFrameNumber()
		{
			return (byte)((this.bTileHeader2 & 192) >> 6);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00423BCD File Offset: 0x00421DCD
		public void wallFrameNumber(byte wallFrameNumber)
		{
			this.bTileHeader2 = (byte)((int)(this.bTileHeader2 & 63) | (int)(wallFrameNumber & 3) << 6);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00423BE5 File Offset: 0x00421DE5
		public int wallFrameY()
		{
			return (int)((this.bTileHeader3 & 7) * 36);
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00423BF2 File Offset: 0x00421DF2
		public void wallFrameY(int wallFrameY)
		{
			this.bTileHeader3 = (byte)((int)(this.bTileHeader3 & 248) | (wallFrameY / 36 & 7));
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00423C0E File Offset: 0x00421E0E
		public bool checkingLiquid()
		{
			return (this.bTileHeader3 & 8) == 8;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00423C1B File Offset: 0x00421E1B
		public void checkingLiquid(bool checkingLiquid)
		{
			if (checkingLiquid)
			{
				this.bTileHeader3 |= 8;
				return;
			}
			this.bTileHeader3 &= 247;
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00423C43 File Offset: 0x00421E43
		public bool skipLiquid()
		{
			return (this.bTileHeader3 & 16) == 16;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00423C52 File Offset: 0x00421E52
		public void skipLiquid(bool skipLiquid)
		{
			if (skipLiquid)
			{
				this.bTileHeader3 |= 16;
				return;
			}
			this.bTileHeader3 &= 239;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00423C7B File Offset: 0x00421E7B
		public bool invisibleBlock()
		{
			return (this.bTileHeader3 & 32) == 32;
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00423C8A File Offset: 0x00421E8A
		public void invisibleBlock(bool invisibleBlock)
		{
			if (invisibleBlock)
			{
				this.bTileHeader3 |= 32;
				return;
			}
			this.bTileHeader3 = (byte)((int)this.bTileHeader3 & -33);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00423CB0 File Offset: 0x00421EB0
		public bool invisibleWall()
		{
			return (this.bTileHeader3 & 64) == 64;
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00423CBF File Offset: 0x00421EBF
		public void invisibleWall(bool invisibleWall)
		{
			if (invisibleWall)
			{
				this.bTileHeader3 |= 64;
				return;
			}
			this.bTileHeader3 = (byte)((int)this.bTileHeader3 & -65);
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00423CE5 File Offset: 0x00421EE5
		public bool fullbrightBlock()
		{
			return (this.bTileHeader3 & 128) == 128;
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x00423CFA File Offset: 0x00421EFA
		public void fullbrightBlock(bool fullbrightBlock)
		{
			if (fullbrightBlock)
			{
				this.bTileHeader3 |= 128;
				return;
			}
			this.bTileHeader3 = (byte)((int)this.bTileHeader3 & -129);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00423D26 File Offset: 0x00421F26
		public byte color()
		{
			return (byte)(this.sTileHeader & 31);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00423D32 File Offset: 0x00421F32
		public void color(byte color)
		{
			this.sTileHeader = ((this.sTileHeader & 65504) | (ushort)color);
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00423D49 File Offset: 0x00421F49
		public bool active()
		{
			return (this.sTileHeader & 32) == 32;
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x00423D58 File Offset: 0x00421F58
		public void active(bool active)
		{
			if (active)
			{
				this.sTileHeader |= 32;
				return;
			}
			this.sTileHeader &= 65503;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x00423D81 File Offset: 0x00421F81
		public bool inActive()
		{
			return (this.sTileHeader & 64) == 64;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00423D90 File Offset: 0x00421F90
		public void inActive(bool inActive)
		{
			if (inActive)
			{
				this.sTileHeader |= 64;
				return;
			}
			this.sTileHeader &= 65471;
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00423DB9 File Offset: 0x00421FB9
		public bool wire()
		{
			return (this.sTileHeader & 128) == 128;
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00423DCE File Offset: 0x00421FCE
		public void wire(bool wire)
		{
			if (wire)
			{
				this.sTileHeader |= 128;
				return;
			}
			this.sTileHeader &= 65407;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00423DFA File Offset: 0x00421FFA
		public bool wire2()
		{
			return (this.sTileHeader & 256) == 256;
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00423E0F File Offset: 0x0042200F
		public void wire2(bool wire2)
		{
			if (wire2)
			{
				this.sTileHeader |= 256;
				return;
			}
			this.sTileHeader &= 65279;
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00423E3B File Offset: 0x0042203B
		public bool wire3()
		{
			return (this.sTileHeader & 512) == 512;
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00423E50 File Offset: 0x00422050
		public void wire3(bool wire3)
		{
			if (wire3)
			{
				this.sTileHeader |= 512;
				return;
			}
			this.sTileHeader &= 65023;
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00423E7C File Offset: 0x0042207C
		public bool halfBrick()
		{
			return (this.sTileHeader & 1024) == 1024;
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x00423E91 File Offset: 0x00422091
		public void halfBrick(bool halfBrick)
		{
			if (halfBrick)
			{
				this.sTileHeader |= 1024;
				return;
			}
			this.sTileHeader &= 64511;
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00423EBD File Offset: 0x004220BD
		public bool actuator()
		{
			return (this.sTileHeader & 2048) == 2048;
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00423ED2 File Offset: 0x004220D2
		public void actuator(bool actuator)
		{
			if (actuator)
			{
				this.sTileHeader |= 2048;
				return;
			}
			this.sTileHeader &= 63487;
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00423EFE File Offset: 0x004220FE
		public byte slope()
		{
			return (byte)((this.sTileHeader & 28672) >> 12);
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x00423F10 File Offset: 0x00422110
		public void slope(byte slope)
		{
			this.sTileHeader = (ushort)((int)(this.sTileHeader & 36863) | (int)(slope & 7) << 12);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00423F2C File Offset: 0x0042212C
		public bool fullbrightWall()
		{
			return (this.sTileHeader & 32768) == 32768;
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00423F41 File Offset: 0x00422141
		public void fullbrightWall(bool fullbrightWall)
		{
			if (fullbrightWall)
			{
				this.sTileHeader |= 32768;
				return;
			}
			this.sTileHeader = (ushort)((int)this.sTileHeader & -32769);
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x00423F6D File Offset: 0x0042216D
		public bool anyWire()
		{
			return (this.sTileHeader & 896) != 0 || (this.bTileHeader & 128) > 0;
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00423F90 File Offset: 0x00422190
		public void Clear(TileDataType types)
		{
			if ((types & TileDataType.Tile) != (TileDataType)0)
			{
				this.type = 0;
				this.active(false);
				this.frameX = 0;
				this.frameY = 0;
			}
			if ((types & TileDataType.Wall) != (TileDataType)0)
			{
				this.wall = 0;
				this.wallFrameX(0);
				this.wallFrameY(0);
			}
			if ((types & TileDataType.TilePaint) != (TileDataType)0)
			{
				this.ClearBlockPaintAndCoating();
			}
			if ((types & TileDataType.WallPaint) != (TileDataType)0)
			{
				this.ClearWallPaintAndCoating();
			}
			if ((types & TileDataType.Liquid) != (TileDataType)0)
			{
				this.liquid = 0;
				this.liquidType(0);
				this.checkingLiquid(false);
			}
			if ((types & TileDataType.Slope) != (TileDataType)0)
			{
				this.slope(0);
				this.halfBrick(false);
			}
			if ((types & TileDataType.Wiring) != (TileDataType)0)
			{
				this.wire(false);
				this.wire2(false);
				this.wire3(false);
				this.wire4(false);
			}
			if ((types & TileDataType.Actuator) != (TileDataType)0)
			{
				this.actuator(false);
				this.inActive(false);
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00424058 File Offset: 0x00422258
		public static void SmoothSlope(int x, int y, bool applyToNeighbors = true, bool sync = false)
		{
			if (applyToNeighbors)
			{
				Tile.SmoothSlope(x + 1, y, false, sync);
				Tile.SmoothSlope(x - 1, y, false, sync);
				Tile.SmoothSlope(x, y + 1, false, sync);
				Tile.SmoothSlope(x, y - 1, false, sync);
			}
			Tile tile = Main.tile[x, y];
			if (!WorldGen.CanPoundTile(x, y) || !WorldGen.SolidOrSlopedTile(x, y, false))
			{
				return;
			}
			bool flag = !WorldGen.TileEmpty(x, y - 1);
			bool flag2 = !WorldGen.SolidOrSlopedTile(x, y - 1, false) && flag;
			bool flag3 = WorldGen.SolidOrSlopedTile(x, y + 1, false);
			bool flag4 = WorldGen.SolidOrSlopedTile(x - 1, y, false);
			bool flag5 = WorldGen.SolidOrSlopedTile(x + 1, y, false);
			int num = (flag ? 1 : 0) << 3 | (flag3 ? 1 : 0) << 2 | (flag4 ? 1 : 0) << 1 | (flag5 ? 1 : 0);
			bool flag6 = tile.halfBrick();
			int num2 = (int)tile.slope();
			switch (num)
			{
			case 4:
				tile.slope(0);
				tile.halfBrick(true);
				goto IL_154;
			case 5:
				tile.halfBrick(false);
				tile.slope(2);
				goto IL_154;
			case 6:
				tile.halfBrick(false);
				tile.slope(1);
				goto IL_154;
			case 9:
				if (!flag2)
				{
					tile.halfBrick(false);
					tile.slope(4);
					goto IL_154;
				}
				goto IL_154;
			case 10:
				if (!flag2)
				{
					tile.halfBrick(false);
					tile.slope(3);
					goto IL_154;
				}
				goto IL_154;
			}
			tile.halfBrick(false);
			tile.slope(0);
			IL_154:
			if (sync)
			{
				int num3 = (int)tile.slope();
				bool flag7 = flag6 != tile.halfBrick();
				bool flag8 = num2 != num3;
				if (flag7 && flag8)
				{
					NetMessage.SendData(17, -1, -1, null, 23, (float)x, (float)y, (float)num3, 0, 0, 0);
					return;
				}
				if (flag7)
				{
					NetMessage.SendData(17, -1, -1, null, 7, (float)x, (float)y, 1f, 0, 0, 0);
					return;
				}
				if (flag8)
				{
					NetMessage.SendData(17, -1, -1, null, 14, (float)x, (float)y, (float)num3, 0, 0, 0);
				}
			}
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00424232 File Offset: 0x00422432
		public void CopyPaintAndCoating(Tile other)
		{
			this.color(other.color());
			this.invisibleBlock(other.invisibleBlock());
			this.fullbrightBlock(other.fullbrightBlock());
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x00424258 File Offset: 0x00422458
		public TileColorCache BlockColorAndCoating()
		{
			return new TileColorCache
			{
				Color = this.color(),
				FullBright = this.fullbrightBlock(),
				Invisible = this.invisibleBlock()
			};
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00424298 File Offset: 0x00422498
		public TileColorCache WallColorAndCoating()
		{
			return new TileColorCache
			{
				Color = this.wallColor(),
				FullBright = this.fullbrightWall(),
				Invisible = this.invisibleWall()
			};
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x004242D5 File Offset: 0x004224D5
		public void UseBlockColors(TileColorCache cache)
		{
			cache.ApplyToBlock(this);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x004242DF File Offset: 0x004224DF
		public void UseWallColors(TileColorCache cache)
		{
			cache.ApplyToWall(this);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x004242E9 File Offset: 0x004224E9
		public void ClearBlockPaintAndCoating()
		{
			this.color(0);
			this.fullbrightBlock(false);
			this.invisibleBlock(false);
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00424300 File Offset: 0x00422500
		public void ClearWallPaintAndCoating()
		{
			this.wallColor(0);
			this.fullbrightWall(false);
			this.invisibleWall(false);
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00424318 File Offset: 0x00422518
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"Tile Type:",
				this.type,
				" Active:",
				this.active().ToString(),
				" Wall:",
				this.wall,
				" Slope:",
				this.slope(),
				" fX:",
				this.frameX,
				" fY:",
				this.frameY
			});
		}

		// Token: 0x04001198 RID: 4504
		public ushort type;

		// Token: 0x04001199 RID: 4505
		public ushort wall;

		// Token: 0x0400119A RID: 4506
		public byte liquid;

		// Token: 0x0400119B RID: 4507
		public ushort sTileHeader;

		// Token: 0x0400119C RID: 4508
		public byte bTileHeader;

		// Token: 0x0400119D RID: 4509
		public byte bTileHeader2;

		// Token: 0x0400119E RID: 4510
		public byte bTileHeader3;

		// Token: 0x0400119F RID: 4511
		public short frameX;

		// Token: 0x040011A0 RID: 4512
		public short frameY;

		// Token: 0x040011A1 RID: 4513
		private const int Bit0 = 1;

		// Token: 0x040011A2 RID: 4514
		private const int Bit1 = 2;

		// Token: 0x040011A3 RID: 4515
		private const int Bit2 = 4;

		// Token: 0x040011A4 RID: 4516
		private const int Bit3 = 8;

		// Token: 0x040011A5 RID: 4517
		private const int Bit4 = 16;

		// Token: 0x040011A6 RID: 4518
		private const int Bit5 = 32;

		// Token: 0x040011A7 RID: 4519
		private const int Bit6 = 64;

		// Token: 0x040011A8 RID: 4520
		private const int Bit7 = 128;

		// Token: 0x040011A9 RID: 4521
		private const ushort Bit15 = 32768;

		// Token: 0x040011AA RID: 4522
		public const int Type_Solid = 0;

		// Token: 0x040011AB RID: 4523
		public const int Type_Halfbrick = 1;

		// Token: 0x040011AC RID: 4524
		public const int Type_SlopeDownRight = 2;

		// Token: 0x040011AD RID: 4525
		public const int Type_SlopeDownLeft = 3;

		// Token: 0x040011AE RID: 4526
		public const int Type_SlopeUpRight = 4;

		// Token: 0x040011AF RID: 4527
		public const int Type_SlopeUpLeft = 5;

		// Token: 0x040011B0 RID: 4528
		public const int Liquid_Water = 0;

		// Token: 0x040011B1 RID: 4529
		public const int Liquid_Lava = 1;

		// Token: 0x040011B2 RID: 4530
		public const int Liquid_Honey = 2;

		// Token: 0x040011B3 RID: 4531
		public const int Liquid_Shimmer = 3;

		// Token: 0x040011B4 RID: 4532
		private const int NeitherLavaOrHoney = 159;

		// Token: 0x040011B5 RID: 4533
		private const int EitherLavaOrHoney = 96;
	}
}
