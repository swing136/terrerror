using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Terraria.GameInput
{
	// Token: 0x020004C9 RID: 1225
	public class TriggersSet
	{
		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06002DB7 RID: 11703 RVA: 0x005ACA08 File Offset: 0x005AAC08
		// (set) Token: 0x06002DB8 RID: 11704 RVA: 0x005ACA1A File Offset: 0x005AAC1A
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06002DB9 RID: 11705 RVA: 0x005ACA2D File Offset: 0x005AAC2D
		// (set) Token: 0x06002DBA RID: 11706 RVA: 0x005ACA3F File Offset: 0x005AAC3F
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

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06002DBB RID: 11707 RVA: 0x005ACA52 File Offset: 0x005AAC52
		// (set) Token: 0x06002DBC RID: 11708 RVA: 0x005ACA64 File Offset: 0x005AAC64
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

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06002DBD RID: 11709 RVA: 0x005ACA77 File Offset: 0x005AAC77
		// (set) Token: 0x06002DBE RID: 11710 RVA: 0x005ACA89 File Offset: 0x005AAC89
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

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06002DBF RID: 11711 RVA: 0x005ACA9C File Offset: 0x005AAC9C
		// (set) Token: 0x06002DC0 RID: 11712 RVA: 0x005ACAAE File Offset: 0x005AACAE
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

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06002DC1 RID: 11713 RVA: 0x005ACAC1 File Offset: 0x005AACC1
		// (set) Token: 0x06002DC2 RID: 11714 RVA: 0x005ACAD3 File Offset: 0x005AACD3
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

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06002DC3 RID: 11715 RVA: 0x005ACAE6 File Offset: 0x005AACE6
		// (set) Token: 0x06002DC4 RID: 11716 RVA: 0x005ACAF8 File Offset: 0x005AACF8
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

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06002DC5 RID: 11717 RVA: 0x005ACB0B File Offset: 0x005AAD0B
		// (set) Token: 0x06002DC6 RID: 11718 RVA: 0x005ACB1D File Offset: 0x005AAD1D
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

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x005ACB30 File Offset: 0x005AAD30
		// (set) Token: 0x06002DC8 RID: 11720 RVA: 0x005ACB42 File Offset: 0x005AAD42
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

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x005ACB55 File Offset: 0x005AAD55
		// (set) Token: 0x06002DCA RID: 11722 RVA: 0x005ACB67 File Offset: 0x005AAD67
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

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x005ACB7A File Offset: 0x005AAD7A
		// (set) Token: 0x06002DCC RID: 11724 RVA: 0x005ACB8C File Offset: 0x005AAD8C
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

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x005ACB9F File Offset: 0x005AAD9F
		// (set) Token: 0x06002DCE RID: 11726 RVA: 0x005ACBB1 File Offset: 0x005AADB1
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

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x005ACBC4 File Offset: 0x005AADC4
		// (set) Token: 0x06002DD0 RID: 11728 RVA: 0x005ACBD6 File Offset: 0x005AADD6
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

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x005ACBE9 File Offset: 0x005AADE9
		// (set) Token: 0x06002DD2 RID: 11730 RVA: 0x005ACBFB File Offset: 0x005AADFB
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

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x005ACC0E File Offset: 0x005AAE0E
		// (set) Token: 0x06002DD4 RID: 11732 RVA: 0x005ACC20 File Offset: 0x005AAE20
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

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06002DD5 RID: 11733 RVA: 0x005ACC33 File Offset: 0x005AAE33
		// (set) Token: 0x06002DD6 RID: 11734 RVA: 0x005ACC45 File Offset: 0x005AAE45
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

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06002DD7 RID: 11735 RVA: 0x005ACC58 File Offset: 0x005AAE58
		// (set) Token: 0x06002DD8 RID: 11736 RVA: 0x005ACC6A File Offset: 0x005AAE6A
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

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06002DD9 RID: 11737 RVA: 0x005ACC7D File Offset: 0x005AAE7D
		// (set) Token: 0x06002DDA RID: 11738 RVA: 0x005ACC8F File Offset: 0x005AAE8F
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

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06002DDB RID: 11739 RVA: 0x005ACCA2 File Offset: 0x005AAEA2
		// (set) Token: 0x06002DDC RID: 11740 RVA: 0x005ACCB4 File Offset: 0x005AAEB4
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

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06002DDD RID: 11741 RVA: 0x005ACCC7 File Offset: 0x005AAEC7
		// (set) Token: 0x06002DDE RID: 11742 RVA: 0x005ACCD9 File Offset: 0x005AAED9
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

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06002DDF RID: 11743 RVA: 0x005ACCEC File Offset: 0x005AAEEC
		// (set) Token: 0x06002DE0 RID: 11744 RVA: 0x005ACCFE File Offset: 0x005AAEFE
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

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06002DE1 RID: 11745 RVA: 0x005ACD11 File Offset: 0x005AAF11
		// (set) Token: 0x06002DE2 RID: 11746 RVA: 0x005ACD23 File Offset: 0x005AAF23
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

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06002DE3 RID: 11747 RVA: 0x005ACD36 File Offset: 0x005AAF36
		// (set) Token: 0x06002DE4 RID: 11748 RVA: 0x005ACD48 File Offset: 0x005AAF48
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

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x005ACD5B File Offset: 0x005AAF5B
		// (set) Token: 0x06002DE6 RID: 11750 RVA: 0x005ACD6D File Offset: 0x005AAF6D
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

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06002DE7 RID: 11751 RVA: 0x005ACD80 File Offset: 0x005AAF80
		// (set) Token: 0x06002DE8 RID: 11752 RVA: 0x005ACD92 File Offset: 0x005AAF92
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

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x005ACDA5 File Offset: 0x005AAFA5
		// (set) Token: 0x06002DEA RID: 11754 RVA: 0x005ACDB7 File Offset: 0x005AAFB7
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

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x005ACDCA File Offset: 0x005AAFCA
		// (set) Token: 0x06002DEC RID: 11756 RVA: 0x005ACDDC File Offset: 0x005AAFDC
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

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x005ACDEF File Offset: 0x005AAFEF
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x005ACE01 File Offset: 0x005AB001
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x005ACE14 File Offset: 0x005AB014
		// (set) Token: 0x06002DF0 RID: 11760 RVA: 0x005ACE26 File Offset: 0x005AB026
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

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x005ACE39 File Offset: 0x005AB039
		// (set) Token: 0x06002DF2 RID: 11762 RVA: 0x005ACE4B File Offset: 0x005AB04B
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

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x005ACE5E File Offset: 0x005AB05E
		// (set) Token: 0x06002DF4 RID: 11764 RVA: 0x005ACE70 File Offset: 0x005AB070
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

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06002DF5 RID: 11765 RVA: 0x005ACE83 File Offset: 0x005AB083
		// (set) Token: 0x06002DF6 RID: 11766 RVA: 0x005ACE95 File Offset: 0x005AB095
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

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x005ACEA8 File Offset: 0x005AB0A8
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x005ACEBA File Offset: 0x005AB0BA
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

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x005ACECD File Offset: 0x005AB0CD
		// (set) Token: 0x06002DFA RID: 11770 RVA: 0x005ACEDF File Offset: 0x005AB0DF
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

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06002DFB RID: 11771 RVA: 0x005ACEF2 File Offset: 0x005AB0F2
		// (set) Token: 0x06002DFC RID: 11772 RVA: 0x005ACF04 File Offset: 0x005AB104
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

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x005ACF17 File Offset: 0x005AB117
		// (set) Token: 0x06002DFE RID: 11774 RVA: 0x005ACF29 File Offset: 0x005AB129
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

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06002DFF RID: 11775 RVA: 0x005ACF3C File Offset: 0x005AB13C
		// (set) Token: 0x06002E00 RID: 11776 RVA: 0x005ACF4E File Offset: 0x005AB14E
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

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06002E01 RID: 11777 RVA: 0x005ACF61 File Offset: 0x005AB161
		// (set) Token: 0x06002E02 RID: 11778 RVA: 0x005ACF73 File Offset: 0x005AB173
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

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06002E03 RID: 11779 RVA: 0x005ACF86 File Offset: 0x005AB186
		// (set) Token: 0x06002E04 RID: 11780 RVA: 0x005ACF98 File Offset: 0x005AB198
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

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06002E05 RID: 11781 RVA: 0x005ACFAB File Offset: 0x005AB1AB
		// (set) Token: 0x06002E06 RID: 11782 RVA: 0x005ACFBD File Offset: 0x005AB1BD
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

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06002E07 RID: 11783 RVA: 0x005ACFD0 File Offset: 0x005AB1D0
		// (set) Token: 0x06002E08 RID: 11784 RVA: 0x005ACFE2 File Offset: 0x005AB1E2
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

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06002E09 RID: 11785 RVA: 0x005ACFF5 File Offset: 0x005AB1F5
		// (set) Token: 0x06002E0A RID: 11786 RVA: 0x005AD007 File Offset: 0x005AB207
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

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06002E0B RID: 11787 RVA: 0x005AD01A File Offset: 0x005AB21A
		// (set) Token: 0x06002E0C RID: 11788 RVA: 0x005AD02C File Offset: 0x005AB22C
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

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06002E0D RID: 11789 RVA: 0x005AD03F File Offset: 0x005AB23F
		// (set) Token: 0x06002E0E RID: 11790 RVA: 0x005AD051 File Offset: 0x005AB251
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

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x005AD064 File Offset: 0x005AB264
		// (set) Token: 0x06002E10 RID: 11792 RVA: 0x005AD076 File Offset: 0x005AB276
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

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06002E11 RID: 11793 RVA: 0x005AD089 File Offset: 0x005AB289
		// (set) Token: 0x06002E12 RID: 11794 RVA: 0x005AD09B File Offset: 0x005AB29B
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

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x005AD0AE File Offset: 0x005AB2AE
		// (set) Token: 0x06002E14 RID: 11796 RVA: 0x005AD0C0 File Offset: 0x005AB2C0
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

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x005AD0D3 File Offset: 0x005AB2D3
		// (set) Token: 0x06002E16 RID: 11798 RVA: 0x005AD0E5 File Offset: 0x005AB2E5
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

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x005AD0F8 File Offset: 0x005AB2F8
		// (set) Token: 0x06002E18 RID: 11800 RVA: 0x005AD10A File Offset: 0x005AB30A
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

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x005AD11D File Offset: 0x005AB31D
		// (set) Token: 0x06002E1A RID: 11802 RVA: 0x005AD12F File Offset: 0x005AB32F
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

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x005AD142 File Offset: 0x005AB342
		// (set) Token: 0x06002E1C RID: 11804 RVA: 0x005AD154 File Offset: 0x005AB354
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

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x005AD167 File Offset: 0x005AB367
		// (set) Token: 0x06002E1E RID: 11806 RVA: 0x005AD179 File Offset: 0x005AB379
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

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x005AD18C File Offset: 0x005AB38C
		// (set) Token: 0x06002E20 RID: 11808 RVA: 0x005AD19E File Offset: 0x005AB39E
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

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x005AD1B1 File Offset: 0x005AB3B1
		// (set) Token: 0x06002E22 RID: 11810 RVA: 0x005AD1C3 File Offset: 0x005AB3C3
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

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x005AD1D6 File Offset: 0x005AB3D6
		// (set) Token: 0x06002E24 RID: 11812 RVA: 0x005AD1E8 File Offset: 0x005AB3E8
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

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x005AD1FB File Offset: 0x005AB3FB
		// (set) Token: 0x06002E26 RID: 11814 RVA: 0x005AD20D File Offset: 0x005AB40D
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

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x005AD220 File Offset: 0x005AB420
		// (set) Token: 0x06002E28 RID: 11816 RVA: 0x005AD232 File Offset: 0x005AB432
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

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06002E29 RID: 11817 RVA: 0x005AD245 File Offset: 0x005AB445
		// (set) Token: 0x06002E2A RID: 11818 RVA: 0x005AD257 File Offset: 0x005AB457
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

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x005AD26A File Offset: 0x005AB46A
		// (set) Token: 0x06002E2C RID: 11820 RVA: 0x005AD27C File Offset: 0x005AB47C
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

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x005AD28F File Offset: 0x005AB48F
		// (set) Token: 0x06002E2E RID: 11822 RVA: 0x005AD2A1 File Offset: 0x005AB4A1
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

		// Token: 0x06002E2F RID: 11823 RVA: 0x005AD2B4 File Offset: 0x005AB4B4
		public void Reset()
		{
			string[] array = this.KeyStatus.Keys.ToArray<string>();
			for (int i = 0; i < array.Length; i++)
			{
				this.KeyStatus[array[i]] = false;
			}
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x005AD2F0 File Offset: 0x005AB4F0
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

		// Token: 0x06002E31 RID: 11825 RVA: 0x005AD390 File Offset: 0x005AB590
		public void SetupKeys()
		{
			this.KeyStatus.Clear();
			foreach (string key in PlayerInput.KnownTriggers)
			{
				this.KeyStatus.Add(key, false);
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x005AD3F4 File Offset: 0x005AB5F4
		public Vector2 DirectionsRaw
		{
			get
			{
				return new Vector2((float)(this.Right.ToInt() - this.Left.ToInt()), (float)(this.Down.ToInt() - this.Up.ToInt()));
			}
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x005AD42C File Offset: 0x005AB62C
		public Vector2 GetNavigatorDirections()
		{
			bool flag = Main.gameMenu || Main.ingameOptionsWindow || Main.editChest || Main.editSign || ((Main.playerInventory || Main.LocalPlayer.talkNPC != -1) && PlayerInput.CurrentProfile.UsingDpadMovekeys());
			bool value = this.Up || (flag && this.MenuUp);
			bool value2 = this.Right || (flag && this.MenuRight);
			bool value3 = this.Down || (flag && this.MenuDown);
			bool value4 = this.Left || (flag && this.MenuLeft);
			return new Vector2((float)(value2.ToInt() - value4.ToInt()), (float)(value3.ToInt() - value.ToInt()));
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x005AD4FC File Offset: 0x005AB6FC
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

		// Token: 0x06002E35 RID: 11829 RVA: 0x005AD844 File Offset: 0x005ABA44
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

		// Token: 0x06002E36 RID: 11830 RVA: 0x005AD928 File Offset: 0x005ABB28
		private bool ShouldLockTileUsage()
		{
			return PlayerInput.LockGamepadTileUseButton && PlayerInput.UsingGamepad;
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x005AD938 File Offset: 0x005ABB38
		private bool IsInputFromGamepad(InputMode mode)
		{
			return mode > InputMode.Mouse;
		}

		// Token: 0x04005EE8 RID: 24296
		public Dictionary<string, bool> KeyStatus = new Dictionary<string, bool>();

		// Token: 0x04005EE9 RID: 24297
		public Dictionary<string, InputMode> LatestInputMode = new Dictionary<string, InputMode>();

		// Token: 0x04005EEA RID: 24298
		public bool UsedMovementKey = true;

		// Token: 0x04005EEB RID: 24299
		public int HotbarScrollCD;

		// Token: 0x04005EEC RID: 24300
		public int HotbarHoldTime;
	}
}
