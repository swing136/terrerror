using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria
{
	// Token: 0x020000AD RID: 173
	public class Tile
	{
		// Token: 0x06000DB4 RID: 3508 RVA: 0x003698EC File Offset: 0x00367AEC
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

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000053F0 File Offset: 0x000035F0
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00369940 File Offset: 0x00367B40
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

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0036998C File Offset: 0x00367B8C
		public void ClearTile()
		{
			this.ClearSlope();
			this.active(false);
			this.inActive(false);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x003699A2 File Offset: 0x00367BA2
		public void ClearSlope()
		{
			this.slope(0);
			this.halfBrick(false);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x003699B2 File Offset: 0x00367BB2
		public void ClearTileAndPaint()
		{
			this.ClearTile();
			this.ClearBlockPaintAndCoating();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x003699C0 File Offset: 0x00367BC0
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

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x00369A3C File Offset: 0x00367C3C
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

		// Token: 0x06000DBC RID: 3516 RVA: 0x00369A90 File Offset: 0x00367C90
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

		// Token: 0x06000DBD RID: 3517 RVA: 0x00369B88 File Offset: 0x00367D88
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

		// Token: 0x06000DBE RID: 3518 RVA: 0x00369BAF File Offset: 0x00367DAF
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

		// Token: 0x06000DBF RID: 3519 RVA: 0x00369BEB File Offset: 0x00367DEB
		public byte liquidType()
		{
			return (byte)((this.bTileHeader & 96) >> 5);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00369BF9 File Offset: 0x00367DF9
		public bool nactive()
		{
			return (this.sTileHeader & 96) == 32;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x00369C0B File Offset: 0x00367E0B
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

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00369C46 File Offset: 0x00367E46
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

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00369C7C File Offset: 0x00367E7C
		public Color actColor(Color oldColor)
		{
			if (!this.inActive())
			{
				return oldColor;
			}
			double num = 0.4;
			return new Color((int)((byte)(num * (double)oldColor.R)), (int)((byte)(num * (double)oldColor.G)), (int)((byte)(num * (double)oldColor.B)), (int)oldColor.A);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00369CCA File Offset: 0x00367ECA
		public void actColor(ref Vector3 oldColor)
		{
			if (!this.inActive())
			{
				return;
			}
			oldColor *= 0.4f;
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00369CEC File Offset: 0x00367EEC
		public bool topSlope()
		{
			byte b = this.slope();
			return b == 1 || b == 2;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00369D0C File Offset: 0x00367F0C
		public bool bottomSlope()
		{
			byte b = this.slope();
			return b == 3 || b == 4;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00369D2C File Offset: 0x00367F2C
		public bool leftSlope()
		{
			byte b = this.slope();
			return b == 2 || b == 4;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00369D4C File Offset: 0x00367F4C
		public bool rightSlope()
		{
			byte b = this.slope();
			return b == 1 || b == 3;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00369D6A File Offset: 0x00367F6A
		public bool HasSameSlope(Tile tile)
		{
			return (this.sTileHeader & 29696) == (tile.sTileHeader & 29696);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00369D86 File Offset: 0x00367F86
		public byte wallColor()
		{
			return this.bTileHeader & 31;
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x00369D92 File Offset: 0x00367F92
		public void wallColor(byte wallColor)
		{
			this.bTileHeader = ((this.bTileHeader & 224) | wallColor);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x00369DA9 File Offset: 0x00367FA9
		public bool lava()
		{
			return (this.bTileHeader & 96) == 32;
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x00369DB8 File Offset: 0x00367FB8
		public void lava(bool lava)
		{
			if (lava)
			{
				this.bTileHeader = ((this.bTileHeader & 159) | 32);
				return;
			}
			this.bTileHeader &= 223;
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x00369DE7 File Offset: 0x00367FE7
		public bool honey()
		{
			return (this.bTileHeader & 96) == 64;
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x00369DF6 File Offset: 0x00367FF6
		public void honey(bool honey)
		{
			if (honey)
			{
				this.bTileHeader = ((this.bTileHeader & 159) | 64);
				return;
			}
			this.bTileHeader &= 191;
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00369E25 File Offset: 0x00368025
		public bool shimmer()
		{
			return (this.bTileHeader & 96) == 96;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00369E34 File Offset: 0x00368034
		public void shimmer(bool shimmer)
		{
			if (shimmer)
			{
				this.bTileHeader = ((this.bTileHeader & 159) | 96);
				return;
			}
			this.bTileHeader &= 159;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00369E63 File Offset: 0x00368063
		public bool water()
		{
			return this.liquidType() == 0;
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00369E6E File Offset: 0x0036806E
		public bool anyWater()
		{
			return this.liquid > 0 && this.water();
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00369E81 File Offset: 0x00368081
		public bool anyLava()
		{
			return this.liquid > 0 && this.lava();
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00369E94 File Offset: 0x00368094
		public bool anyHoney()
		{
			return this.liquid > 0 && this.honey();
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00369EA7 File Offset: 0x003680A7
		public bool anyShimmer()
		{
			return this.liquid > 0 && this.shimmer();
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00369EBA File Offset: 0x003680BA
		public bool wire4()
		{
			return (this.bTileHeader & 128) == 128;
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x00369ECF File Offset: 0x003680CF
		public void wire4(bool wire4)
		{
			if (wire4)
			{
				this.bTileHeader |= 128;
				return;
			}
			this.bTileHeader &= 127;
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x00369EF8 File Offset: 0x003680F8
		public int wallFrameX()
		{
			return (int)((this.bTileHeader2 & 15) * 36);
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x00369F06 File Offset: 0x00368106
		public void wallFrameX(int wallFrameX)
		{
			this.bTileHeader2 = (byte)((int)(this.bTileHeader2 & 240) | (wallFrameX / 36 & 15));
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00369F23 File Offset: 0x00368123
		public byte frameNumber()
		{
			return (byte)((this.bTileHeader2 & 48) >> 4);
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00369F31 File Offset: 0x00368131
		public void frameNumber(byte frameNumber)
		{
			this.bTileHeader2 = (byte)((int)(this.bTileHeader2 & 207) | (int)(frameNumber & 3) << 4);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00369F4C File Offset: 0x0036814C
		public byte wallFrameNumber()
		{
			return (byte)((this.bTileHeader2 & 192) >> 6);
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x00369F5D File Offset: 0x0036815D
		public void wallFrameNumber(byte wallFrameNumber)
		{
			this.bTileHeader2 = (byte)((int)(this.bTileHeader2 & 63) | (int)(wallFrameNumber & 3) << 6);
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x00369F75 File Offset: 0x00368175
		public int wallFrameY()
		{
			return (int)((this.bTileHeader3 & 7) * 36);
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00369F82 File Offset: 0x00368182
		public void wallFrameY(int wallFrameY)
		{
			this.bTileHeader3 = (byte)((int)(this.bTileHeader3 & 248) | (wallFrameY / 36 & 7));
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00369F9E File Offset: 0x0036819E
		public bool checkingLiquid()
		{
			return (this.bTileHeader3 & 8) == 8;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x00369FAB File Offset: 0x003681AB
		public void checkingLiquid(bool checkingLiquid)
		{
			if (checkingLiquid)
			{
				this.bTileHeader3 |= 8;
				return;
			}
			this.bTileHeader3 &= 247;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x00369FD3 File Offset: 0x003681D3
		public bool skipLiquid()
		{
			return (this.bTileHeader3 & 16) == 16;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x00369FE2 File Offset: 0x003681E2
		public void skipLiquid(bool skipLiquid)
		{
			if (skipLiquid)
			{
				this.bTileHeader3 |= 16;
				return;
			}
			this.bTileHeader3 &= 239;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0036A00B File Offset: 0x0036820B
		public bool invisibleBlock()
		{
			return (this.bTileHeader3 & 32) == 32;
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0036A01A File Offset: 0x0036821A
		public void invisibleBlock(bool invisibleBlock)
		{
			if (invisibleBlock)
			{
				this.bTileHeader3 |= 32;
				return;
			}
			this.bTileHeader3 = (byte)((int)this.bTileHeader3 & -33);
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0036A040 File Offset: 0x00368240
		public bool invisibleWall()
		{
			return (this.bTileHeader3 & 64) == 64;
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0036A04F File Offset: 0x0036824F
		public void invisibleWall(bool invisibleWall)
		{
			if (invisibleWall)
			{
				this.bTileHeader3 |= 64;
				return;
			}
			this.bTileHeader3 = (byte)((int)this.bTileHeader3 & -65);
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0036A075 File Offset: 0x00368275
		public bool fullbrightBlock()
		{
			return (this.bTileHeader3 & 128) == 128;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0036A08A File Offset: 0x0036828A
		public void fullbrightBlock(bool fullbrightBlock)
		{
			if (fullbrightBlock)
			{
				this.bTileHeader3 |= 128;
				return;
			}
			this.bTileHeader3 = (byte)((int)this.bTileHeader3 & -129);
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0036A0B6 File Offset: 0x003682B6
		public byte color()
		{
			return (byte)(this.sTileHeader & 31);
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0036A0C2 File Offset: 0x003682C2
		public void color(byte color)
		{
			this.sTileHeader = ((this.sTileHeader & 65504) | (ushort)color);
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0036A0D9 File Offset: 0x003682D9
		public bool active()
		{
			return (this.sTileHeader & 32) == 32;
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0036A0E8 File Offset: 0x003682E8
		public void active(bool active)
		{
			if (active)
			{
				this.sTileHeader |= 32;
				return;
			}
			this.sTileHeader &= 65503;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0036A111 File Offset: 0x00368311
		public bool inActive()
		{
			return (this.sTileHeader & 64) == 64;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0036A120 File Offset: 0x00368320
		public void inActive(bool inActive)
		{
			if (inActive)
			{
				this.sTileHeader |= 64;
				return;
			}
			this.sTileHeader &= 65471;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0036A149 File Offset: 0x00368349
		public bool wire()
		{
			return (this.sTileHeader & 128) == 128;
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0036A15E File Offset: 0x0036835E
		public void wire(bool wire)
		{
			if (wire)
			{
				this.sTileHeader |= 128;
				return;
			}
			this.sTileHeader &= 65407;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0036A18A File Offset: 0x0036838A
		public bool wire2()
		{
			return (this.sTileHeader & 256) == 256;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0036A19F File Offset: 0x0036839F
		public void wire2(bool wire2)
		{
			if (wire2)
			{
				this.sTileHeader |= 256;
				return;
			}
			this.sTileHeader &= 65279;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0036A1CB File Offset: 0x003683CB
		public bool wire3()
		{
			return (this.sTileHeader & 512) == 512;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0036A1E0 File Offset: 0x003683E0
		public void wire3(bool wire3)
		{
			if (wire3)
			{
				this.sTileHeader |= 512;
				return;
			}
			this.sTileHeader &= 65023;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0036A20C File Offset: 0x0036840C
		public bool halfBrick()
		{
			return (this.sTileHeader & 1024) == 1024;
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0036A221 File Offset: 0x00368421
		public void halfBrick(bool halfBrick)
		{
			if (halfBrick)
			{
				this.sTileHeader |= 1024;
				return;
			}
			this.sTileHeader &= 64511;
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0036A24D File Offset: 0x0036844D
		public bool actuator()
		{
			return (this.sTileHeader & 2048) == 2048;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x0036A262 File Offset: 0x00368462
		public void actuator(bool actuator)
		{
			if (actuator)
			{
				this.sTileHeader |= 2048;
				return;
			}
			this.sTileHeader &= 63487;
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0036A28E File Offset: 0x0036848E
		public byte slope()
		{
			return (byte)((this.sTileHeader & 28672) >> 12);
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0036A2A0 File Offset: 0x003684A0
		public void slope(byte slope)
		{
			this.sTileHeader = (ushort)((int)(this.sTileHeader & 36863) | (int)(slope & 7) << 12);
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0036A2BC File Offset: 0x003684BC
		public bool fullbrightWall()
		{
			return (this.sTileHeader & 32768) == 32768;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0036A2D1 File Offset: 0x003684D1
		public void fullbrightWall(bool fullbrightWall)
		{
			if (fullbrightWall)
			{
				this.sTileHeader |= 32768;
				return;
			}
			this.sTileHeader = (ushort)((int)this.sTileHeader & -32769);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0036A2FD File Offset: 0x003684FD
		public bool anyWire()
		{
			return (this.sTileHeader & 896) != 0 || (this.bTileHeader & 128) > 0;
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0036A320 File Offset: 0x00368520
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

		// Token: 0x06000E01 RID: 3585 RVA: 0x0036A3E8 File Offset: 0x003685E8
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

		// Token: 0x06000E02 RID: 3586 RVA: 0x0036A5C2 File Offset: 0x003687C2
		public void CopyPaintAndCoating(Tile other)
		{
			this.color(other.color());
			this.invisibleBlock(other.invisibleBlock());
			this.fullbrightBlock(other.fullbrightBlock());
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0036A5E8 File Offset: 0x003687E8
		public TileColorCache BlockColorAndCoating()
		{
			return new TileColorCache
			{
				Color = this.color(),
				FullBright = this.fullbrightBlock(),
				Invisible = this.invisibleBlock()
			};
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0036A628 File Offset: 0x00368828
		public TileColorCache WallColorAndCoating()
		{
			return new TileColorCache
			{
				Color = this.wallColor(),
				FullBright = this.fullbrightWall(),
				Invisible = this.invisibleWall()
			};
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0036A665 File Offset: 0x00368865
		public void UseBlockColors(TileColorCache cache)
		{
			cache.ApplyToBlock(this);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0036A66F File Offset: 0x0036886F
		public void UseWallColors(TileColorCache cache)
		{
			cache.ApplyToWall(this);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0036A679 File Offset: 0x00368879
		public void ClearBlockPaintAndCoating()
		{
			this.color(0);
			this.fullbrightBlock(false);
			this.invisibleBlock(false);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0036A690 File Offset: 0x00368890
		public void ClearWallPaintAndCoating()
		{
			this.wallColor(0);
			this.fullbrightWall(false);
			this.invisibleWall(false);
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0036A6A8 File Offset: 0x003688A8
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

		// Token: 0x04000C41 RID: 3137
		public ushort type;

		// Token: 0x04000C42 RID: 3138
		public ushort wall;

		// Token: 0x04000C43 RID: 3139
		public byte liquid;

		// Token: 0x04000C44 RID: 3140
		public ushort sTileHeader;

		// Token: 0x04000C45 RID: 3141
		public byte bTileHeader;

		// Token: 0x04000C46 RID: 3142
		public byte bTileHeader2;

		// Token: 0x04000C47 RID: 3143
		public byte bTileHeader3;

		// Token: 0x04000C48 RID: 3144
		public short frameX;

		// Token: 0x04000C49 RID: 3145
		public short frameY;

		// Token: 0x04000C4A RID: 3146
		private const int Bit0 = 1;

		// Token: 0x04000C4B RID: 3147
		private const int Bit1 = 2;

		// Token: 0x04000C4C RID: 3148
		private const int Bit2 = 4;

		// Token: 0x04000C4D RID: 3149
		private const int Bit3 = 8;

		// Token: 0x04000C4E RID: 3150
		private const int Bit4 = 16;

		// Token: 0x04000C4F RID: 3151
		private const int Bit5 = 32;

		// Token: 0x04000C50 RID: 3152
		private const int Bit6 = 64;

		// Token: 0x04000C51 RID: 3153
		private const int Bit7 = 128;

		// Token: 0x04000C52 RID: 3154
		private const ushort Bit15 = 32768;

		// Token: 0x04000C53 RID: 3155
		public const int Type_Solid = 0;

		// Token: 0x04000C54 RID: 3156
		public const int Type_Halfbrick = 1;

		// Token: 0x04000C55 RID: 3157
		public const int Type_SlopeDownRight = 2;

		// Token: 0x04000C56 RID: 3158
		public const int Type_SlopeDownLeft = 3;

		// Token: 0x04000C57 RID: 3159
		public const int Type_SlopeUpRight = 4;

		// Token: 0x04000C58 RID: 3160
		public const int Type_SlopeUpLeft = 5;

		// Token: 0x04000C59 RID: 3161
		public const int Liquid_Water = 0;

		// Token: 0x04000C5A RID: 3162
		public const int Liquid_Lava = 1;

		// Token: 0x04000C5B RID: 3163
		public const int Liquid_Honey = 2;

		// Token: 0x04000C5C RID: 3164
		public const int Liquid_Shimmer = 3;

		// Token: 0x04000C5D RID: 3165
		private const int NeitherLavaOrHoney = 159;

		// Token: 0x04000C5E RID: 3166
		private const int EitherLavaOrHoney = 96;
	}
}
