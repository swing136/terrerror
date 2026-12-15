using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Terraria.GameInput
{
	// Token: 0x02000156 RID: 342
	public class TriggersSet
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x0051DA98 File Offset: 0x0051BC98
		// (set) Token: 0x06001B35 RID: 6965 RVA: 0x0051DAAA File Offset: 0x0051BCAA
		public bool MouseLeft
		{
			get
			{
				return this.KeyStatus["MouseLeft"];
			}
			set
			{
				this.KeyStatus["MouseLeft"] = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x0051DABD File Offset: 0x0051BCBD
		// (set) Token: 0x06001B37 RID: 6967 RVA: 0x0051DACF File Offset: 0x0051BCCF
		public bool MouseRight
		{
			get
			{
				return this.KeyStatus["MouseRight"];
			}
			set
			{
				this.KeyStatus["MouseRight"] = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x0051DAE2 File Offset: 0x0051BCE2
		// (set) Token: 0x06001B39 RID: 6969 RVA: 0x0051DAF4 File Offset: 0x0051BCF4
		public bool Up
		{
			get
			{
				return this.KeyStatus["Up"];
			}
			set
			{
				this.KeyStatus["Up"] = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06001B3A RID: 6970 RVA: 0x0051DB07 File Offset: 0x0051BD07
		// (set) Token: 0x06001B3B RID: 6971 RVA: 0x0051DB19 File Offset: 0x0051BD19
		public bool Down
		{
			get
			{
				return this.KeyStatus["Down"];
			}
			set
			{
				this.KeyStatus["Down"] = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06001B3C RID: 6972 RVA: 0x0051DB2C File Offset: 0x0051BD2C
		// (set) Token: 0x06001B3D RID: 6973 RVA: 0x0051DB3E File Offset: 0x0051BD3E
		public bool Left
		{
			get
			{
				return this.KeyStatus["Left"];
			}
			set
			{
				this.KeyStatus["Left"] = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06001B3E RID: 6974 RVA: 0x0051DB51 File Offset: 0x0051BD51
		// (set) Token: 0x06001B3F RID: 6975 RVA: 0x0051DB63 File Offset: 0x0051BD63
		public bool Right
		{
			get
			{
				return this.KeyStatus["Right"];
			}
			set
			{
				this.KeyStatus["Right"] = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06001B40 RID: 6976 RVA: 0x0051DB76 File Offset: 0x0051BD76
		// (set) Token: 0x06001B41 RID: 6977 RVA: 0x0051DB88 File Offset: 0x0051BD88
		public bool Jump
		{
			get
			{
				return this.KeyStatus["Jump"];
			}
			set
			{
				this.KeyStatus["Jump"] = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06001B42 RID: 6978 RVA: 0x0051DB9B File Offset: 0x0051BD9B
		// (set) Token: 0x06001B43 RID: 6979 RVA: 0x0051DBAD File Offset: 0x0051BDAD
		public bool Throw
		{
			get
			{
				return this.KeyStatus["Throw"];
			}
			set
			{
				this.KeyStatus["Throw"] = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06001B44 RID: 6980 RVA: 0x0051DBC0 File Offset: 0x0051BDC0
		// (set) Token: 0x06001B45 RID: 6981 RVA: 0x0051DBD2 File Offset: 0x0051BDD2
		public bool Inventory
		{
			get
			{
				return this.KeyStatus["Inventory"];
			}
			set
			{
				this.KeyStatus["Inventory"] = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06001B46 RID: 6982 RVA: 0x0051DBE5 File Offset: 0x0051BDE5
		// (set) Token: 0x06001B47 RID: 6983 RVA: 0x0051DBF7 File Offset: 0x0051BDF7
		public bool Grapple
		{
			get
			{
				return this.KeyStatus["Grapple"];
			}
			set
			{
				this.KeyStatus["Grapple"] = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x0051DC0A File Offset: 0x0051BE0A
		// (set) Token: 0x06001B49 RID: 6985 RVA: 0x0051DC1C File Offset: 0x0051BE1C
		public bool SmartSelect
		{
			get
			{
				return this.KeyStatus["SmartSelect"];
			}
			set
			{
				this.KeyStatus["SmartSelect"] = value;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x0051DC2F File Offset: 0x0051BE2F
		// (set) Token: 0x06001B4B RID: 6987 RVA: 0x0051DC41 File Offset: 0x0051BE41
		public bool SmartCursor
		{
			get
			{
				return this.KeyStatus["SmartCursor"];
			}
			set
			{
				this.KeyStatus["SmartCursor"] = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x0051DC54 File Offset: 0x0051BE54
		// (set) Token: 0x06001B4D RID: 6989 RVA: 0x0051DC66 File Offset: 0x0051BE66
		public bool QuickMount
		{
			get
			{
				return this.KeyStatus["QuickMount"];
			}
			set
			{
				this.KeyStatus["QuickMount"] = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x0051DC79 File Offset: 0x0051BE79
		// (set) Token: 0x06001B4F RID: 6991 RVA: 0x0051DC8B File Offset: 0x0051BE8B
		public bool QuickHeal
		{
			get
			{
				return this.KeyStatus["QuickHeal"];
			}
			set
			{
				this.KeyStatus["QuickHeal"] = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06001B50 RID: 6992 RVA: 0x0051DC9E File Offset: 0x0051BE9E
		// (set) Token: 0x06001B51 RID: 6993 RVA: 0x0051DCB0 File Offset: 0x0051BEB0
		public bool QuickMana
		{
			get
			{
				return this.KeyStatus["QuickMana"];
			}
			set
			{
				this.KeyStatus["QuickMana"] = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x0051DCC3 File Offset: 0x0051BEC3
		// (set) Token: 0x06001B53 RID: 6995 RVA: 0x0051DCD5 File Offset: 0x0051BED5
		public bool QuickBuff
		{
			get
			{
				return this.KeyStatus["QuickBuff"];
			}
			set
			{
				this.KeyStatus["QuickBuff"] = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x0051DCE8 File Offset: 0x0051BEE8
		// (set) Token: 0x06001B55 RID: 6997 RVA: 0x0051DCFA File Offset: 0x0051BEFA
		public bool Loadout1
		{
			get
			{
				return this.KeyStatus["Loadout1"];
			}
			set
			{
				this.KeyStatus["Loadout1"] = value;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x0051DD0D File Offset: 0x0051BF0D
		// (set) Token: 0x06001B57 RID: 6999 RVA: 0x0051DD1F File Offset: 0x0051BF1F
		public bool Loadout2
		{
			get
			{
				return this.KeyStatus["Loadout2"];
			}
			set
			{
				this.KeyStatus["Loadout2"] = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x0051DD32 File Offset: 0x0051BF32
		// (set) Token: 0x06001B59 RID: 7001 RVA: 0x0051DD44 File Offset: 0x0051BF44
		public bool Loadout3
		{
			get
			{
				return this.KeyStatus["Loadout3"];
			}
			set
			{
				this.KeyStatus["Loadout3"] = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x0051DD57 File Offset: 0x0051BF57
		// (set) Token: 0x06001B5B RID: 7003 RVA: 0x0051DD69 File Offset: 0x0051BF69
		public bool Dash
		{
			get
			{
				return this.KeyStatus["Dash"];
			}
			set
			{
				this.KeyStatus["Dash"] = value;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x0051DD7C File Offset: 0x0051BF7C
		// (set) Token: 0x06001B5D RID: 7005 RVA: 0x0051DD8E File Offset: 0x0051BF8E
		public bool ArmorSetAbility
		{
			get
			{
				return this.KeyStatus["ArmorSetAbility"];
			}
			set
			{
				this.KeyStatus["ArmorSetAbility"] = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06001B5E RID: 7006 RVA: 0x0051DDA1 File Offset: 0x0051BFA1
		// (set) Token: 0x06001B5F RID: 7007 RVA: 0x0051DDB3 File Offset: 0x0051BFB3
		public bool NextLoadout
		{
			get
			{
				return this.KeyStatus["NextLoadout"];
			}
			set
			{
				this.KeyStatus["NextLoadout"] = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06001B60 RID: 7008 RVA: 0x0051DDC6 File Offset: 0x0051BFC6
		// (set) Token: 0x06001B61 RID: 7009 RVA: 0x0051DDD8 File Offset: 0x0051BFD8
		public bool PreviousLoadout
		{
			get
			{
				return this.KeyStatus["PreviousLoadout"];
			}
			set
			{
				this.KeyStatus["PreviousLoadout"] = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06001B62 RID: 7010 RVA: 0x0051DDEB File Offset: 0x0051BFEB
		// (set) Token: 0x06001B63 RID: 7011 RVA: 0x0051DDFD File Offset: 0x0051BFFD
		public bool MapZoomIn
		{
			get
			{
				return this.KeyStatus["MapZoomIn"];
			}
			set
			{
				this.KeyStatus["MapZoomIn"] = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06001B64 RID: 7012 RVA: 0x0051DE10 File Offset: 0x0051C010
		// (set) Token: 0x06001B65 RID: 7013 RVA: 0x0051DE22 File Offset: 0x0051C022
		public bool MapZoomOut
		{
			get
			{
				return this.KeyStatus["MapZoomOut"];
			}
			set
			{
				this.KeyStatus["MapZoomOut"] = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x0051DE35 File Offset: 0x0051C035
		// (set) Token: 0x06001B67 RID: 7015 RVA: 0x0051DE47 File Offset: 0x0051C047
		public bool MapAlphaUp
		{
			get
			{
				return this.KeyStatus["MapAlphaUp"];
			}
			set
			{
				this.KeyStatus["MapAlphaUp"] = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x0051DE5A File Offset: 0x0051C05A
		// (set) Token: 0x06001B69 RID: 7017 RVA: 0x0051DE6C File Offset: 0x0051C06C
		public bool MapAlphaDown
		{
			get
			{
				return this.KeyStatus["MapAlphaDown"];
			}
			set
			{
				this.KeyStatus["MapAlphaDown"] = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x0051DE7F File Offset: 0x0051C07F
		// (set) Token: 0x06001B6B RID: 7019 RVA: 0x0051DE91 File Offset: 0x0051C091
		public bool MapFull
		{
			get
			{
				return this.KeyStatus["MapFull"];
			}
			set
			{
				this.KeyStatus["MapFull"] = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x0051DEA4 File Offset: 0x0051C0A4
		// (set) Token: 0x06001B6D RID: 7021 RVA: 0x0051DEB6 File Offset: 0x0051C0B6
		public bool MapStyle
		{
			get
			{
				return this.KeyStatus["MapStyle"];
			}
			set
			{
				this.KeyStatus["MapStyle"] = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x0051DEC9 File Offset: 0x0051C0C9
		// (set) Token: 0x06001B6F RID: 7023 RVA: 0x0051DEDB File Offset: 0x0051C0DB
		public bool Hotbar1
		{
			get
			{
				return this.KeyStatus["Hotbar1"];
			}
			set
			{
				this.KeyStatus["Hotbar1"] = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06001B70 RID: 7024 RVA: 0x0051DEEE File Offset: 0x0051C0EE
		// (set) Token: 0x06001B71 RID: 7025 RVA: 0x0051DF00 File Offset: 0x0051C100
		public bool Hotbar2
		{
			get
			{
				return this.KeyStatus["Hotbar2"];
			}
			set
			{
				this.KeyStatus["Hotbar2"] = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x0051DF13 File Offset: 0x0051C113
		// (set) Token: 0x06001B73 RID: 7027 RVA: 0x0051DF25 File Offset: 0x0051C125
		public bool Hotbar3
		{
			get
			{
				return this.KeyStatus["Hotbar3"];
			}
			set
			{
				this.KeyStatus["Hotbar3"] = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x0051DF38 File Offset: 0x0051C138
		// (set) Token: 0x06001B75 RID: 7029 RVA: 0x0051DF4A File Offset: 0x0051C14A
		public bool Hotbar4
		{
			get
			{
				return this.KeyStatus["Hotbar4"];
			}
			set
			{
				this.KeyStatus["Hotbar4"] = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x0051DF5D File Offset: 0x0051C15D
		// (set) Token: 0x06001B77 RID: 7031 RVA: 0x0051DF6F File Offset: 0x0051C16F
		public bool Hotbar5
		{
			get
			{
				return this.KeyStatus["Hotbar5"];
			}
			set
			{
				this.KeyStatus["Hotbar5"] = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06001B78 RID: 7032 RVA: 0x0051DF82 File Offset: 0x0051C182
		// (set) Token: 0x06001B79 RID: 7033 RVA: 0x0051DF94 File Offset: 0x0051C194
		public bool Hotbar6
		{
			get
			{
				return this.KeyStatus["Hotbar6"];
			}
			set
			{
				this.KeyStatus["Hotbar6"] = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x0051DFA7 File Offset: 0x0051C1A7
		// (set) Token: 0x06001B7B RID: 7035 RVA: 0x0051DFB9 File Offset: 0x0051C1B9
		public bool Hotbar7
		{
			get
			{
				return this.KeyStatus["Hotbar7"];
			}
			set
			{
				this.KeyStatus["Hotbar7"] = value;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x0051DFCC File Offset: 0x0051C1CC
		// (set) Token: 0x06001B7D RID: 7037 RVA: 0x0051DFDE File Offset: 0x0051C1DE
		public bool Hotbar8
		{
			get
			{
				return this.KeyStatus["Hotbar8"];
			}
			set
			{
				this.KeyStatus["Hotbar8"] = value;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06001B7E RID: 7038 RVA: 0x0051DFF1 File Offset: 0x0051C1F1
		// (set) Token: 0x06001B7F RID: 7039 RVA: 0x0051E003 File Offset: 0x0051C203
		public bool Hotbar9
		{
			get
			{
				return this.KeyStatus["Hotbar9"];
			}
			set
			{
				this.KeyStatus["Hotbar9"] = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x0051E016 File Offset: 0x0051C216
		// (set) Token: 0x06001B81 RID: 7041 RVA: 0x0051E028 File Offset: 0x0051C228
		public bool Hotbar10
		{
			get
			{
				return this.KeyStatus["Hotbar10"];
			}
			set
			{
				this.KeyStatus["Hotbar10"] = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x0051E03B File Offset: 0x0051C23B
		// (set) Token: 0x06001B83 RID: 7043 RVA: 0x0051E04D File Offset: 0x0051C24D
		public bool HotbarMinus
		{
			get
			{
				return this.KeyStatus["HotbarMinus"];
			}
			set
			{
				this.KeyStatus["HotbarMinus"] = value;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x0051E060 File Offset: 0x0051C260
		// (set) Token: 0x06001B85 RID: 7045 RVA: 0x0051E072 File Offset: 0x0051C272
		public bool HotbarPlus
		{
			get
			{
				return this.KeyStatus["HotbarPlus"];
			}
			set
			{
				this.KeyStatus["HotbarPlus"] = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001B86 RID: 7046 RVA: 0x0051E085 File Offset: 0x0051C285
		// (set) Token: 0x06001B87 RID: 7047 RVA: 0x0051E097 File Offset: 0x0051C297
		public bool DpadRadial1
		{
			get
			{
				return this.KeyStatus["DpadRadial1"];
			}
			set
			{
				this.KeyStatus["DpadRadial1"] = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001B88 RID: 7048 RVA: 0x0051E0AA File Offset: 0x0051C2AA
		// (set) Token: 0x06001B89 RID: 7049 RVA: 0x0051E0BC File Offset: 0x0051C2BC
		public bool DpadRadial2
		{
			get
			{
				return this.KeyStatus["DpadRadial2"];
			}
			set
			{
				this.KeyStatus["DpadRadial2"] = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x0051E0CF File Offset: 0x0051C2CF
		// (set) Token: 0x06001B8B RID: 7051 RVA: 0x0051E0E1 File Offset: 0x0051C2E1
		public bool DpadRadial3
		{
			get
			{
				return this.KeyStatus["DpadRadial3"];
			}
			set
			{
				this.KeyStatus["DpadRadial3"] = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x0051E0F4 File Offset: 0x0051C2F4
		// (set) Token: 0x06001B8D RID: 7053 RVA: 0x0051E106 File Offset: 0x0051C306
		public bool DpadRadial4
		{
			get
			{
				return this.KeyStatus["DpadRadial4"];
			}
			set
			{
				this.KeyStatus["DpadRadial4"] = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x0051E119 File Offset: 0x0051C319
		// (set) Token: 0x06001B8F RID: 7055 RVA: 0x0051E12B File Offset: 0x0051C32B
		public bool RadialHotbar
		{
			get
			{
				return this.KeyStatus["RadialHotbar"];
			}
			set
			{
				this.KeyStatus["RadialHotbar"] = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x0051E13E File Offset: 0x0051C33E
		// (set) Token: 0x06001B91 RID: 7057 RVA: 0x0051E150 File Offset: 0x0051C350
		public bool RadialQuickbar
		{
			get
			{
				return this.KeyStatus["RadialQuickbar"];
			}
			set
			{
				this.KeyStatus["RadialQuickbar"] = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x0051E163 File Offset: 0x0051C363
		// (set) Token: 0x06001B93 RID: 7059 RVA: 0x0051E175 File Offset: 0x0051C375
		public bool DpadMouseSnap1
		{
			get
			{
				return this.KeyStatus["DpadSnap1"];
			}
			set
			{
				this.KeyStatus["DpadSnap1"] = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x0051E188 File Offset: 0x0051C388
		// (set) Token: 0x06001B95 RID: 7061 RVA: 0x0051E19A File Offset: 0x0051C39A
		public bool DpadMouseSnap2
		{
			get
			{
				return this.KeyStatus["DpadSnap2"];
			}
			set
			{
				this.KeyStatus["DpadSnap2"] = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x0051E1AD File Offset: 0x0051C3AD
		// (set) Token: 0x06001B97 RID: 7063 RVA: 0x0051E1BF File Offset: 0x0051C3BF
		public bool DpadMouseSnap3
		{
			get
			{
				return this.KeyStatus["DpadSnap3"];
			}
			set
			{
				this.KeyStatus["DpadSnap3"] = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x0051E1D2 File Offset: 0x0051C3D2
		// (set) Token: 0x06001B99 RID: 7065 RVA: 0x0051E1E4 File Offset: 0x0051C3E4
		public bool DpadMouseSnap4
		{
			get
			{
				return this.KeyStatus["DpadSnap4"];
			}
			set
			{
				this.KeyStatus["DpadSnap4"] = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x0051E1F7 File Offset: 0x0051C3F7
		// (set) Token: 0x06001B9B RID: 7067 RVA: 0x0051E209 File Offset: 0x0051C409
		public bool MenuUp
		{
			get
			{
				return this.KeyStatus["MenuUp"];
			}
			set
			{
				this.KeyStatus["MenuUp"] = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x0051E21C File Offset: 0x0051C41C
		// (set) Token: 0x06001B9D RID: 7069 RVA: 0x0051E22E File Offset: 0x0051C42E
		public bool MenuDown
		{
			get
			{
				return this.KeyStatus["MenuDown"];
			}
			set
			{
				this.KeyStatus["MenuDown"] = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x0051E241 File Offset: 0x0051C441
		// (set) Token: 0x06001B9F RID: 7071 RVA: 0x0051E253 File Offset: 0x0051C453
		public bool MenuLeft
		{
			get
			{
				return this.KeyStatus["MenuLeft"];
			}
			set
			{
				this.KeyStatus["MenuLeft"] = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x0051E266 File Offset: 0x0051C466
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x0051E278 File Offset: 0x0051C478
		public bool MenuRight
		{
			get
			{
				return this.KeyStatus["MenuRight"];
			}
			set
			{
				this.KeyStatus["MenuRight"] = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x0051E28B File Offset: 0x0051C48B
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x0051E29D File Offset: 0x0051C49D
		public bool LockOn
		{
			get
			{
				return this.KeyStatus["LockOn"];
			}
			set
			{
				this.KeyStatus["LockOn"] = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x0051E2B0 File Offset: 0x0051C4B0
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x0051E2C2 File Offset: 0x0051C4C2
		public bool ViewZoomIn
		{
			get
			{
				return this.KeyStatus["ViewZoomIn"];
			}
			set
			{
				this.KeyStatus["ViewZoomIn"] = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x0051E2D5 File Offset: 0x0051C4D5
		// (set) Token: 0x06001BA7 RID: 7079 RVA: 0x0051E2E7 File Offset: 0x0051C4E7
		public bool ViewZoomOut
		{
			get
			{
				return this.KeyStatus["ViewZoomOut"];
			}
			set
			{
				this.KeyStatus["ViewZoomOut"] = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x0051E2FA File Offset: 0x0051C4FA
		// (set) Token: 0x06001BA9 RID: 7081 RVA: 0x0051E30C File Offset: 0x0051C50C
		public bool OpenCreativePowersMenu
		{
			get
			{
				return this.KeyStatus["ToggleCreativeMenu"];
			}
			set
			{
				this.KeyStatus["ToggleCreativeMenu"] = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001BAA RID: 7082 RVA: 0x0051E31F File Offset: 0x0051C51F
		// (set) Token: 0x06001BAB RID: 7083 RVA: 0x0051E331 File Offset: 0x0051C531
		public bool ToggleCameraMode
		{
			get
			{
				return this.KeyStatus["ToggleCameraMode"];
			}
			set
			{
				this.KeyStatus["ToggleCameraMode"] = value;
			}
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x0051E344 File Offset: 0x0051C544
		public void Reset()
		{
			string[] array = this.KeyStatus.Keys.ToArray<string>();
			for (int i = 0; i < array.Length; i++)
			{
				this.KeyStatus[array[i]] = false;
			}
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x0051E380 File Offset: 0x0051C580
		public void CloneFrom(TriggersSet other)
		{
			this.KeyStatus.Clear();
			this.LatestInputMode.Clear();
			foreach (KeyValuePair<string, bool> keyValuePair in other.KeyStatus)
			{
				this.KeyStatus.Add(keyValuePair.Key, keyValuePair.Value);
			}
			this.UsedMovementKey = other.UsedMovementKey;
			this.HotbarScrollCD = other.HotbarScrollCD;
			this.HotbarHoldTime = other.HotbarHoldTime;
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x0051E420 File Offset: 0x0051C620
		public void SetupKeys()
		{
			this.KeyStatus.Clear();
			foreach (string key in PlayerInput.KnownTriggers)
			{
				this.KeyStatus.Add(key, false);
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x0051E484 File Offset: 0x0051C684
		public Vector2 DirectionsRaw
		{
			get
			{
				return new Vector2((float)(this.Right.ToInt() - this.Left.ToInt()), (float)(this.Down.ToInt() - this.Up.ToInt()));
			}
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x0051E4BC File Offset: 0x0051C6BC
		public Vector2 GetNavigatorDirections()
		{
			bool flag = Main.gameMenu || Main.ingameOptionsWindow || Main.editChest || Main.editSign || ((Main.playerInventory || Main.LocalPlayer.talkNPC != -1) && PlayerInput.CurrentProfile.UsingDpadMovekeys());
			bool value = this.Up || (flag && this.MenuUp);
			bool value2 = this.Right || (flag && this.MenuRight);
			bool value3 = this.Down || (flag && this.MenuDown);
			bool value4 = this.Left || (flag && this.MenuLeft);
			return new Vector2((float)(value2.ToInt() - value4.ToInt()), (float)(value3.ToInt() - value.ToInt()));
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x0051E58C File Offset: 0x0051C78C
		public void CopyInto(Player p)
		{
			if (PlayerInput.CurrentInputMode != InputMode.XBoxGamepadUI && !PlayerInput.CursorIsBusy)
			{
				p.controlUp = this.Up;
				p.controlDown = this.Down;
				p.controlLeft = this.Left;
				p.controlRight = this.Right;
				p.controlJump = this.Jump;
				p.controlHook = this.Grapple;
				if (!p.mouseInterface)
				{
					p.controlTorch = this.SmartSelect;
				}
				p.controlSmart = this.SmartCursor;
				p.controlMount = this.QuickMount;
				p.controlQuickHeal = this.QuickHeal;
				p.controlQuickMana = this.QuickMana;
				p.controlCreativeMenu = this.OpenCreativePowersMenu;
				if (this.QuickBuff)
				{
					p.QuickBuff();
				}
				if (Utils.JustBecameTrue(this.Loadout1, ref p.releaseLoadout1))
				{
					p.TrySwitchingLoadout(0);
				}
				if (Utils.JustBecameTrue(this.Loadout2, ref p.releaseLoadout2))
				{
					p.TrySwitchingLoadout(1);
				}
				if (Utils.JustBecameTrue(this.Loadout3, ref p.releaseLoadout3))
				{
					p.TrySwitchingLoadout(2);
				}
				if (Utils.JustBecameTrue(this.NextLoadout, ref p.releaseNextLoadout))
				{
					p.TrySwitchingToNextLoadout();
				}
				if (Utils.JustBecameTrue(this.PreviousLoadout, ref p.releasePreviousLoadout))
				{
					p.TrySwitchingToPreviousLoadout();
				}
				p.controlDash = this.Dash;
				p.releaseDash |= !p.controlDash;
				p.controlArmorSetAbility = this.ArmorSetAbility;
			}
			p.controlInv = this.Inventory;
			p.controlThrow = this.Throw;
			p.mapZoomIn = this.MapZoomIn;
			p.mapZoomOut = this.MapZoomOut;
			p.mapAlphaUp = this.MapAlphaUp;
			p.mapAlphaDown = this.MapAlphaDown;
			p.mapFullScreen = this.MapFull;
			p.mapStyle = this.MapStyle;
			if (this.MouseLeft)
			{
				if (!Main.blockMouse && !p.mouseInterface)
				{
					p.controlUseItem = true;
				}
			}
			else
			{
				Main.blockMouse = false;
			}
			if (!Main.playerInventory && p.stressBall && p.CanUseStressBall() && !this.MouseLeft && !Main.blockMouse && !p.mouseInterface)
			{
				p.controlUseItem = true;
				p.delayUseItem = false;
			}
			if (p.delayUseItem)
			{
				if (!p.controlUseItem)
				{
					p.delayUseItem = false;
				}
				p.controlUseItem = false;
			}
			if (!this.MouseRight && !Main.playerInventory)
			{
				PlayerInput.LockGamepadTileUseButton = false;
			}
			if (this.MouseRight && !p.mouseInterface && !Main.blockMouse && !this.ShouldLockTileUsage() && !PlayerInput.InBuildingMode)
			{
				p.controlUseTile = true;
			}
			if (PlayerInput.InBuildingMode && this.MouseRight)
			{
				p.controlInv = true;
			}
			InputMode mode;
			if (this.SmartSelect && this.LatestInputMode.TryGetValue("SmartSelect", out mode) && this.IsInputFromGamepad(mode))
			{
				PlayerInput.SettingsForUI.SetCursorMode(CursorMode.Gamepad);
			}
			bool flag = PlayerInput.Triggers.Current.HotbarPlus || PlayerInput.Triggers.Current.HotbarMinus;
			if (flag)
			{
				this.HotbarHoldTime++;
			}
			else
			{
				this.HotbarHoldTime = 0;
			}
			if (this.HotbarScrollCD > 0 && (this.HotbarScrollCD != 1 || !flag || PlayerInput.CurrentProfile.HotbarRadialHoldTimeRequired <= 0))
			{
				this.HotbarScrollCD--;
			}
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x0051E8D4 File Offset: 0x0051CAD4
		public void CopyIntoDuringChat(Player p)
		{
			if (this.MouseLeft)
			{
				if (!Main.blockMouse && !p.mouseInterface)
				{
					p.controlUseItem = true;
				}
			}
			else
			{
				Main.blockMouse = false;
			}
			if (!this.MouseRight && !Main.playerInventory)
			{
				PlayerInput.LockGamepadTileUseButton = false;
			}
			if (this.MouseRight && !p.mouseInterface && !Main.blockMouse && !this.ShouldLockTileUsage() && !PlayerInput.InBuildingMode)
			{
				p.controlUseTile = true;
			}
			bool flag = PlayerInput.Triggers.Current.HotbarPlus || PlayerInput.Triggers.Current.HotbarMinus;
			if (flag)
			{
				this.HotbarHoldTime++;
			}
			else
			{
				this.HotbarHoldTime = 0;
			}
			if (this.HotbarScrollCD > 0 && (this.HotbarScrollCD != 1 || !flag || PlayerInput.CurrentProfile.HotbarRadialHoldTimeRequired <= 0))
			{
				this.HotbarScrollCD--;
			}
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x0051E9B8 File Offset: 0x0051CBB8
		private bool ShouldLockTileUsage()
		{
			return PlayerInput.LockGamepadTileUseButton && PlayerInput.UsingGamepad;
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x0051E9C8 File Offset: 0x0051CBC8
		private bool IsInputFromGamepad(InputMode mode)
		{
			return mode > InputMode.Mouse;
		}

		// Token: 0x040016E3 RID: 5859
		public Dictionary<string, bool> KeyStatus = new Dictionary<string, bool>();

		// Token: 0x040016E4 RID: 5860
		public Dictionary<string, InputMode> LatestInputMode = new Dictionary<string, InputMode>();

		// Token: 0x040016E5 RID: 5861
		public bool UsedMovementKey = true;

		// Token: 0x040016E6 RID: 5862
		public int HotbarScrollCD;

		// Token: 0x040016E7 RID: 5863
		public int HotbarHoldTime;
	}
}
