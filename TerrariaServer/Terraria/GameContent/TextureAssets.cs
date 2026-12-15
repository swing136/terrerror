using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x02000591 RID: 1425
	public static class TextureAssets
	{
		// Token: 0x04006192 RID: 24978
		public static Asset<Texture2D>[] InfoIcon = new Asset<Texture2D>[14];

		// Token: 0x04006193 RID: 24979
		public static Asset<Texture2D>[] WireUi = new Asset<Texture2D>[12];

		// Token: 0x04006194 RID: 24980
		public static Asset<Texture2D> BuilderAcc;

		// Token: 0x04006195 RID: 24981
		public static Asset<Texture2D> QuicksIcon;

		// Token: 0x04006196 RID: 24982
		public static Asset<Texture2D>[] Clothes = new Asset<Texture2D>[6];

		// Token: 0x04006197 RID: 24983
		public static Asset<Texture2D>[] MapIcon = new Asset<Texture2D>[9];

		// Token: 0x04006198 RID: 24984
		public static Asset<Texture2D>[] Underworld = new Asset<Texture2D>[14];

		// Token: 0x04006199 RID: 24985
		public static Asset<Texture2D> MapPing;

		// Token: 0x0400619A RID: 24986
		public static Asset<Texture2D> Map;

		// Token: 0x0400619B RID: 24987
		public static Asset<Texture2D>[] MapBGs = new Asset<Texture2D>[42];

		// Token: 0x0400619C RID: 24988
		public static Asset<Texture2D> Hue;

		// Token: 0x0400619D RID: 24989
		public static Asset<Texture2D> FlameRing;

		// Token: 0x0400619E RID: 24990
		public static Asset<Texture2D> MapDeath;

		// Token: 0x0400619F RID: 24991
		public static Asset<Texture2D> ColorSlider;

		// Token: 0x040061A0 RID: 24992
		public static Asset<Texture2D> ColorBar;

		// Token: 0x040061A1 RID: 24993
		public static Asset<Texture2D> ColorBlip;

		// Token: 0x040061A2 RID: 24994
		public static Asset<Texture2D> SmartDig;

		// Token: 0x040061A3 RID: 24995
		public static Asset<Texture2D> SmartCursorArrow;

		// Token: 0x040061A4 RID: 24996
		public static Asset<Texture2D> ColorHighlight;

		// Token: 0x040061A5 RID: 24997
		public static Asset<Texture2D> TileCrack;

		// Token: 0x040061A6 RID: 24998
		public static Asset<Texture2D> LockOnCursor;

		// Token: 0x040061A7 RID: 24999
		public static Asset<Texture2D> IceBarrier;

		// Token: 0x040061A8 RID: 25000
		public static Asset<Texture2D>[] ChestStack = new Asset<Texture2D>[4];

		// Token: 0x040061A9 RID: 25001
		public static Asset<Texture2D>[] NpcHead = new Asset<Texture2D>[NPCHeadID.Count];

		// Token: 0x040061AA RID: 25002
		public static Asset<Texture2D>[] NpcHeadBoss = new Asset<Texture2D>[40];

		// Token: 0x040061AB RID: 25003
		public static Asset<Texture2D>[] CraftToggle = new Asset<Texture2D>[6];

		// Token: 0x040061AC RID: 25004
		public static Asset<Texture2D>[] ChestCraft = new Asset<Texture2D>[4];

		// Token: 0x040061AD RID: 25005
		public static Asset<Texture2D>[] BannerToggle = new Asset<Texture2D>[4];

		// Token: 0x040061AE RID: 25006
		public static Asset<Texture2D>[] InventorySort = new Asset<Texture2D>[2];

		// Token: 0x040061AF RID: 25007
		public static Asset<Texture2D>[] TextGlyph = new Asset<Texture2D>[1];

		// Token: 0x040061B0 RID: 25008
		public static Asset<Texture2D>[] HotbarRadial = new Asset<Texture2D>[3];

		// Token: 0x040061B1 RID: 25009
		public static Asset<Texture2D> CraftUpButton;

		// Token: 0x040061B2 RID: 25010
		public static Asset<Texture2D> CraftDownButton;

		// Token: 0x040061B3 RID: 25011
		public static Asset<Texture2D> ScrollLeftButton;

		// Token: 0x040061B4 RID: 25012
		public static Asset<Texture2D> ScrollRightButton;

		// Token: 0x040061B5 RID: 25013
		public static Asset<Texture2D> Frozen;

		// Token: 0x040061B6 RID: 25014
		public static Asset<Texture2D> MagicPixel;

		// Token: 0x040061B7 RID: 25015
		public static Asset<Texture2D> SettingsPanel;

		// Token: 0x040061B8 RID: 25016
		public static Asset<Texture2D> SettingsPanel2;

		// Token: 0x040061B9 RID: 25017
		public static Asset<Texture2D>[] Dest = new Asset<Texture2D>[3];

		// Token: 0x040061BA RID: 25018
		public static Asset<Texture2D>[] Gem = new Asset<Texture2D>[7];

		// Token: 0x040061BB RID: 25019
		public static Asset<Texture2D>[] RudolphMount = new Asset<Texture2D>[3];

		// Token: 0x040061BC RID: 25020
		public static Asset<Texture2D> BunnyMount;

		// Token: 0x040061BD RID: 25021
		public static Asset<Texture2D> PigronMount;

		// Token: 0x040061BE RID: 25022
		public static Asset<Texture2D> SlimeMount;

		// Token: 0x040061BF RID: 25023
		public static Asset<Texture2D> MinecartMount;

		// Token: 0x040061C0 RID: 25024
		public static Asset<Texture2D> TurtleMount;

		// Token: 0x040061C1 RID: 25025
		public static Asset<Texture2D> DesertMinecartMount;

		// Token: 0x040061C2 RID: 25026
		public static Asset<Texture2D> FishMinecartMount;

		// Token: 0x040061C3 RID: 25027
		public static Asset<Texture2D>[] BeeMount = new Asset<Texture2D>[2];

		// Token: 0x040061C4 RID: 25028
		public static Asset<Texture2D>[] UfoMount = new Asset<Texture2D>[2];

		// Token: 0x040061C5 RID: 25029
		public static Asset<Texture2D>[] DrillMount = new Asset<Texture2D>[6];

		// Token: 0x040061C6 RID: 25030
		public static Asset<Texture2D>[] ScutlixMount = new Asset<Texture2D>[3];

		// Token: 0x040061C7 RID: 25031
		public static Asset<Texture2D> UnicornMount;

		// Token: 0x040061C8 RID: 25032
		public static Asset<Texture2D> BasiliskMount;

		// Token: 0x040061C9 RID: 25033
		public static Asset<Texture2D>[] MinecartMechMount = new Asset<Texture2D>[2];

		// Token: 0x040061CA RID: 25034
		public static Asset<Texture2D>[] CuteFishronMount = new Asset<Texture2D>[2];

		// Token: 0x040061CB RID: 25035
		public static Asset<Texture2D> MinecartWoodMount;

		// Token: 0x040061CC RID: 25036
		public static Asset<Texture2D>[] Wings = new Asset<Texture2D>[ArmorIDs.Wing.Count];

		// Token: 0x040061CD RID: 25037
		public static Asset<Texture2D>[] ArmorHead = new Asset<Texture2D>[ArmorIDs.Head.Count];

		// Token: 0x040061CE RID: 25038
		public static Asset<Texture2D>[] ArmorBody = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x040061CF RID: 25039
		public static Asset<Texture2D>[] ArmorBodyComposite = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x040061D0 RID: 25040
		public static Asset<Texture2D>[] FemaleBody = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x040061D1 RID: 25041
		public static Asset<Texture2D>[] ArmorArm = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x040061D2 RID: 25042
		public static Asset<Texture2D>[] ArmorLeg = new Asset<Texture2D>[ArmorIDs.Legs.Count];

		// Token: 0x040061D3 RID: 25043
		public static Asset<Texture2D>[] AccHandsOn = new Asset<Texture2D>[ArmorIDs.HandOn.Count];

		// Token: 0x040061D4 RID: 25044
		public static Asset<Texture2D>[] AccHandsOnComposite = new Asset<Texture2D>[ArmorIDs.HandOn.Count];

		// Token: 0x040061D5 RID: 25045
		public static Asset<Texture2D>[] AccHandsOff = new Asset<Texture2D>[ArmorIDs.HandOff.Count];

		// Token: 0x040061D6 RID: 25046
		public static Asset<Texture2D>[] AccHandsOffComposite = new Asset<Texture2D>[ArmorIDs.HandOff.Count];

		// Token: 0x040061D7 RID: 25047
		public static Asset<Texture2D>[] AccBack = new Asset<Texture2D>[ArmorIDs.Back.Count];

		// Token: 0x040061D8 RID: 25048
		public static Asset<Texture2D>[] AccFront = new Asset<Texture2D>[ArmorIDs.Front.Count];

		// Token: 0x040061D9 RID: 25049
		public static Asset<Texture2D>[] AccShoes = new Asset<Texture2D>[ArmorIDs.Shoe.Count];

		// Token: 0x040061DA RID: 25050
		public static Asset<Texture2D>[] AccWaist = new Asset<Texture2D>[ArmorIDs.Waist.Count];

		// Token: 0x040061DB RID: 25051
		public static Asset<Texture2D>[] AccShield = new Asset<Texture2D>[ArmorIDs.Shield.Count];

		// Token: 0x040061DC RID: 25052
		public static Asset<Texture2D>[] AccNeck = new Asset<Texture2D>[ArmorIDs.Neck.Count];

		// Token: 0x040061DD RID: 25053
		public static Asset<Texture2D>[] AccFace = new Asset<Texture2D>[(int)ArmorIDs.Face.Count];

		// Token: 0x040061DE RID: 25054
		public static Asset<Texture2D>[] AccBalloon = new Asset<Texture2D>[ArmorIDs.Balloon.Count];

		// Token: 0x040061DF RID: 25055
		public static Asset<Texture2D>[] AccBeard = new Asset<Texture2D>[(int)ArmorIDs.Beard.Count];

		// Token: 0x040061E0 RID: 25056
		public static Asset<Texture2D> Pulley;

		// Token: 0x040061E1 RID: 25057
		public static Asset<Texture2D>[] XmasTree = new Asset<Texture2D>[5];

		// Token: 0x040061E2 RID: 25058
		public static Asset<Texture2D>[] Flames = new Asset<Texture2D>[18];

		// Token: 0x040061E3 RID: 25059
		public static Asset<Texture2D> Timer;

		// Token: 0x040061E4 RID: 25060
		public static Asset<Texture2D>[] Reforge = new Asset<Texture2D>[2];

		// Token: 0x040061E5 RID: 25061
		public static Asset<Texture2D> EmoteMenuButton;

		// Token: 0x040061E6 RID: 25062
		public static Asset<Texture2D> BestiaryMenuButton;

		// Token: 0x040061E7 RID: 25063
		public static Asset<Texture2D> WallOutline;

		// Token: 0x040061E8 RID: 25064
		public static Asset<Texture2D> Actuator;

		// Token: 0x040061E9 RID: 25065
		public static Asset<Texture2D> Wire;

		// Token: 0x040061EA RID: 25066
		public static Asset<Texture2D> Wire2;

		// Token: 0x040061EB RID: 25067
		public static Asset<Texture2D> Wire3;

		// Token: 0x040061EC RID: 25068
		public static Asset<Texture2D> Wire4;

		// Token: 0x040061ED RID: 25069
		public static Asset<Texture2D> WireNew;

		// Token: 0x040061EE RID: 25070
		public static Asset<Texture2D>[] Camera = new Asset<Texture2D>[8];

		// Token: 0x040061EF RID: 25071
		public static Asset<Texture2D> FlyingCarpet;

		// Token: 0x040061F0 RID: 25072
		public static Asset<Texture2D> Grid;

		// Token: 0x040061F1 RID: 25073
		public static Asset<Texture2D> LightDisc;

		// Token: 0x040061F2 RID: 25074
		public static Asset<Texture2D> EyeLaser;

		// Token: 0x040061F3 RID: 25075
		public static Asset<Texture2D> BoneEyes;

		// Token: 0x040061F4 RID: 25076
		public static Asset<Texture2D> BoneLaser;

		// Token: 0x040061F5 RID: 25077
		public static Asset<Texture2D> Trash;

		// Token: 0x040061F6 RID: 25078
		public static Asset<Texture2D> FishingLine;

		// Token: 0x040061F7 RID: 25079
		public static Asset<Texture2D> Beetle;

		// Token: 0x040061F8 RID: 25080
		public static Asset<Texture2D> Probe;

		// Token: 0x040061F9 RID: 25081
		public static Asset<Texture2D> EyeLaserSmall;

		// Token: 0x040061FA RID: 25082
		public static Asset<Texture2D> XmasLight;

		// Token: 0x040061FB RID: 25083
		public static Asset<Texture2D>[] Golem = new Asset<Texture2D>[4];

		// Token: 0x040061FC RID: 25084
		public static Asset<Texture2D> Confuse;

		// Token: 0x040061FD RID: 25085
		public static Asset<Texture2D> SunOrb;

		// Token: 0x040061FE RID: 25086
		public static Asset<Texture2D> SunAltar;

		// Token: 0x040061FF RID: 25087
		public static Asset<Texture2D>[] Chains = new Asset<Texture2D>[(int)ChainID.Count];

		// Token: 0x04006200 RID: 25088
		public static Asset<Texture2D> Chain;

		// Token: 0x04006201 RID: 25089
		public static Asset<Texture2D>[] GemChain = new Asset<Texture2D>[7];

		// Token: 0x04006202 RID: 25090
		public static Asset<Texture2D> Chain2;

		// Token: 0x04006203 RID: 25091
		public static Asset<Texture2D> Chain3;

		// Token: 0x04006204 RID: 25092
		public static Asset<Texture2D> Chain4;

		// Token: 0x04006205 RID: 25093
		public static Asset<Texture2D> Chain5;

		// Token: 0x04006206 RID: 25094
		public static Asset<Texture2D> Chain6;

		// Token: 0x04006207 RID: 25095
		public static Asset<Texture2D> Chain7;

		// Token: 0x04006208 RID: 25096
		public static Asset<Texture2D> Chain8;

		// Token: 0x04006209 RID: 25097
		public static Asset<Texture2D> Chain9;

		// Token: 0x0400620A RID: 25098
		public static Asset<Texture2D> Chain10;

		// Token: 0x0400620B RID: 25099
		public static Asset<Texture2D> Chain11;

		// Token: 0x0400620C RID: 25100
		public static Asset<Texture2D> Chain12;

		// Token: 0x0400620D RID: 25101
		public static Asset<Texture2D> Chain13;

		// Token: 0x0400620E RID: 25102
		public static Asset<Texture2D> Chain14;

		// Token: 0x0400620F RID: 25103
		public static Asset<Texture2D> Chain15;

		// Token: 0x04006210 RID: 25104
		public static Asset<Texture2D> Chain16;

		// Token: 0x04006211 RID: 25105
		public static Asset<Texture2D> Chain17;

		// Token: 0x04006212 RID: 25106
		public static Asset<Texture2D> Chain18;

		// Token: 0x04006213 RID: 25107
		public static Asset<Texture2D> Chain19;

		// Token: 0x04006214 RID: 25108
		public static Asset<Texture2D> Chain20;

		// Token: 0x04006215 RID: 25109
		public static Asset<Texture2D> Chain21;

		// Token: 0x04006216 RID: 25110
		public static Asset<Texture2D> Chain22;

		// Token: 0x04006217 RID: 25111
		public static Asset<Texture2D> Chain23;

		// Token: 0x04006218 RID: 25112
		public static Asset<Texture2D> Chain24;

		// Token: 0x04006219 RID: 25113
		public static Asset<Texture2D> Chain25;

		// Token: 0x0400621A RID: 25114
		public static Asset<Texture2D> Chain26;

		// Token: 0x0400621B RID: 25115
		public static Asset<Texture2D> Chain27;

		// Token: 0x0400621C RID: 25116
		public static Asset<Texture2D> Chain28;

		// Token: 0x0400621D RID: 25117
		public static Asset<Texture2D> Chain29;

		// Token: 0x0400621E RID: 25118
		public static Asset<Texture2D> Chain30;

		// Token: 0x0400621F RID: 25119
		public static Asset<Texture2D> Chain31;

		// Token: 0x04006220 RID: 25120
		public static Asset<Texture2D> Chain32;

		// Token: 0x04006221 RID: 25121
		public static Asset<Texture2D> Chain33;

		// Token: 0x04006222 RID: 25122
		public static Asset<Texture2D> Chain34;

		// Token: 0x04006223 RID: 25123
		public static Asset<Texture2D> Chain35;

		// Token: 0x04006224 RID: 25124
		public static Asset<Texture2D> Chain36;

		// Token: 0x04006225 RID: 25125
		public static Asset<Texture2D> Chain37;

		// Token: 0x04006226 RID: 25126
		public static Asset<Texture2D> Chain38;

		// Token: 0x04006227 RID: 25127
		public static Asset<Texture2D> Chain39;

		// Token: 0x04006228 RID: 25128
		public static Asset<Texture2D> Chain40;

		// Token: 0x04006229 RID: 25129
		public static Asset<Texture2D> Chain41;

		// Token: 0x0400622A RID: 25130
		public static Asset<Texture2D> Chain42;

		// Token: 0x0400622B RID: 25131
		public static Asset<Texture2D> Chain43;

		// Token: 0x0400622C RID: 25132
		public static Asset<Texture2D> Hb1;

		// Token: 0x0400622D RID: 25133
		public static Asset<Texture2D> Hb2;

		// Token: 0x0400622E RID: 25134
		public static Asset<Texture2D> Chaos;

		// Token: 0x0400622F RID: 25135
		public static Asset<Texture2D> Cd;

		// Token: 0x04006230 RID: 25136
		public static Asset<Texture2D> Wof;

		// Token: 0x04006231 RID: 25137
		public static Asset<Texture2D> BoneArm;

		// Token: 0x04006232 RID: 25138
		public static Asset<Texture2D> BoneArm2;

		// Token: 0x04006233 RID: 25139
		public static Asset<Texture2D> BoneArm3;

		// Token: 0x04006234 RID: 25140
		public static Asset<Texture2D> PumpkingArm;

		// Token: 0x04006235 RID: 25141
		public static Asset<Texture2D> PumpkingCloak;

		// Token: 0x04006236 RID: 25142
		public static Asset<Texture2D>[] EquipPage = new Asset<Texture2D>[11];

		// Token: 0x04006237 RID: 25143
		public static Asset<Texture2D> HouseBanner;

		// Token: 0x04006238 RID: 25144
		public static Asset<Texture2D>[] Invite = new Asset<Texture2D>[2];

		// Token: 0x04006239 RID: 25145
		public static Asset<Texture2D> NPCHappiness;

		// Token: 0x0400623A RID: 25146
		public static Asset<Texture2D>[] Pvp = new Asset<Texture2D>[3];

		// Token: 0x0400623B RID: 25147
		public static Asset<Texture2D>[] NpcToggle = new Asset<Texture2D>[2];

		// Token: 0x0400623C RID: 25148
		public static Asset<Texture2D>[] HbLock = new Asset<Texture2D>[2];

		// Token: 0x0400623D RID: 25149
		public static Asset<Texture2D>[] blockReplaceIcon = new Asset<Texture2D>[2];

		// Token: 0x0400623E RID: 25150
		public static Asset<Texture2D>[] Buff = new Asset<Texture2D>[BuffID.Count];

		// Token: 0x0400623F RID: 25151
		public static Asset<Texture2D>[] Item = new Asset<Texture2D>[(int)ItemID.Count];

		// Token: 0x04006240 RID: 25152
		public static Asset<Texture2D>[] ItemFlame = new Asset<Texture2D>[(int)ItemID.Count];

		// Token: 0x04006241 RID: 25153
		public static Asset<Texture2D>[] Npc = new Asset<Texture2D>[(int)NPCID.Count];

		// Token: 0x04006242 RID: 25154
		public static Asset<Texture2D>[] Projectile = new Asset<Texture2D>[(int)ProjectileID.Count];

		// Token: 0x04006243 RID: 25155
		public static Asset<Texture2D>[] Gore = new Asset<Texture2D>[GoreID.Count];

		// Token: 0x04006244 RID: 25156
		public static Asset<Texture2D>[] BackPack = new Asset<Texture2D>[10];

		// Token: 0x04006245 RID: 25157
		public static Asset<Texture2D> Rain;

		// Token: 0x04006246 RID: 25158
		public static Asset<Texture2D>[] GlowMask = new Asset<Texture2D>[(int)GlowMaskID.Count];

		// Token: 0x04006247 RID: 25159
		public static Asset<Texture2D>[] Extra = new Asset<Texture2D>[(int)ExtrasID.Count];

		// Token: 0x04006248 RID: 25160
		public static Asset<Texture2D>[] HighlightMask = new Asset<Texture2D>[(int)TileID.Count];

		// Token: 0x04006249 RID: 25161
		public static Asset<Texture2D>[] Coin = new Asset<Texture2D>[4];

		// Token: 0x0400624A RID: 25162
		public static Asset<Texture2D>[] Cursors = new Asset<Texture2D>[18];

		// Token: 0x0400624B RID: 25163
		public static Asset<Texture2D> CursorRadial;

		// Token: 0x0400624C RID: 25164
		public static Asset<Texture2D> Dust;

		// Token: 0x0400624D RID: 25165
		public static Asset<Texture2D> Sun;

		// Token: 0x0400624E RID: 25166
		public static Asset<Texture2D> Sun2;

		// Token: 0x0400624F RID: 25167
		public static Asset<Texture2D> Sun3;

		// Token: 0x04006250 RID: 25168
		public static Asset<Texture2D>[] Moon = new Asset<Texture2D>[9];

		// Token: 0x04006251 RID: 25169
		public static Asset<Texture2D> SmileyMoon;

		// Token: 0x04006252 RID: 25170
		public static Asset<Texture2D> PumpkinMoon;

		// Token: 0x04006253 RID: 25171
		public static Asset<Texture2D> SnowMoon;

		// Token: 0x04006254 RID: 25172
		public static Asset<Texture2D> OneDropLogo;

		// Token: 0x04006255 RID: 25173
		public static Asset<Texture2D>[] Tile = new Asset<Texture2D>[(int)TileID.Count];

		// Token: 0x04006256 RID: 25174
		public static Asset<Texture2D> BlackTile;

		// Token: 0x04006257 RID: 25175
		public static Asset<Texture2D>[] Wall = new Asset<Texture2D>[(int)WallID.Count];

		// Token: 0x04006258 RID: 25176
		public static Asset<Texture2D>[] Background = new Asset<Texture2D>[Main.maxBackgrounds];

		// Token: 0x04006259 RID: 25177
		public static Asset<Texture2D>[] Cloud = new Asset<Texture2D>[CloudID.Count];

		// Token: 0x0400625A RID: 25178
		public static Asset<Texture2D>[] Star = new Asset<Texture2D>[4];

		// Token: 0x0400625B RID: 25179
		public static Asset<Texture2D>[] Liquid = new Asset<Texture2D>[15];

		// Token: 0x0400625C RID: 25180
		public static Asset<Texture2D>[] LiquidSlope = new Asset<Texture2D>[15];

		// Token: 0x0400625D RID: 25181
		public static Asset<Texture2D> Heart;

		// Token: 0x0400625E RID: 25182
		public static Asset<Texture2D> Heart2;

		// Token: 0x0400625F RID: 25183
		public static Asset<Texture2D> Mana;

		// Token: 0x04006260 RID: 25184
		public static Asset<Texture2D> Bubble;

		// Token: 0x04006261 RID: 25185
		public static Asset<Texture2D> Flame;

		// Token: 0x04006262 RID: 25186
		public static Asset<Texture2D>[] CageTop = new Asset<Texture2D>[5];

		// Token: 0x04006263 RID: 25187
		public static Asset<Texture2D>[] TreeTop = new Asset<Texture2D>[32];

		// Token: 0x04006264 RID: 25188
		public static Asset<Texture2D>[] TreeBranch = new Asset<Texture2D>[32];

		// Token: 0x04006265 RID: 25189
		public static Asset<Texture2D>[] Wood = new Asset<Texture2D>[7];

		// Token: 0x04006266 RID: 25190
		public static Asset<Texture2D> ShroomCap;

		// Token: 0x04006267 RID: 25191
		public static Asset<Texture2D> InventoryBack;

		// Token: 0x04006268 RID: 25192
		public static Asset<Texture2D> InventoryBack2;

		// Token: 0x04006269 RID: 25193
		public static Asset<Texture2D> InventoryBack3;

		// Token: 0x0400626A RID: 25194
		public static Asset<Texture2D> InventoryBack4;

		// Token: 0x0400626B RID: 25195
		public static Asset<Texture2D> InventoryBack5;

		// Token: 0x0400626C RID: 25196
		public static Asset<Texture2D> InventoryBack6;

		// Token: 0x0400626D RID: 25197
		public static Asset<Texture2D> InventoryBack7;

		// Token: 0x0400626E RID: 25198
		public static Asset<Texture2D> InventoryBack8;

		// Token: 0x0400626F RID: 25199
		public static Asset<Texture2D> InventoryBack9;

		// Token: 0x04006270 RID: 25200
		public static Asset<Texture2D> InventoryBack10;

		// Token: 0x04006271 RID: 25201
		public static Asset<Texture2D> InventoryBack11;

		// Token: 0x04006272 RID: 25202
		public static Asset<Texture2D> InventoryBack12;

		// Token: 0x04006273 RID: 25203
		public static Asset<Texture2D> InventoryBack13;

		// Token: 0x04006274 RID: 25204
		public static Asset<Texture2D> InventoryBack14;

		// Token: 0x04006275 RID: 25205
		public static Asset<Texture2D> InventoryBack15;

		// Token: 0x04006276 RID: 25206
		public static Asset<Texture2D> InventoryBack16;

		// Token: 0x04006277 RID: 25207
		public static Asset<Texture2D> InventoryBack17;

		// Token: 0x04006278 RID: 25208
		public static Asset<Texture2D> InventoryBack18;

		// Token: 0x04006279 RID: 25209
		public static Asset<Texture2D> InventoryBack19;

		// Token: 0x0400627A RID: 25210
		public static Asset<Texture2D> InventoryBack20;

		// Token: 0x0400627B RID: 25211
		public static Asset<Texture2D> InventoryBack21;

		// Token: 0x0400627C RID: 25212
		public static Asset<Texture2D> InventoryBack22;

		// Token: 0x0400627D RID: 25213
		public static Asset<Texture2D> InventoryBack23;

		// Token: 0x0400627E RID: 25214
		public static Asset<Texture2D> InventoryBack24;

		// Token: 0x0400627F RID: 25215
		public static Asset<Texture2D> InventoryBack25;

		// Token: 0x04006280 RID: 25216
		public static Asset<Texture2D> HairStyleBack;

		// Token: 0x04006281 RID: 25217
		public static Asset<Texture2D> ClothesStyleBack;

		// Token: 0x04006282 RID: 25218
		public static Asset<Texture2D> InventoryTickOn;

		// Token: 0x04006283 RID: 25219
		public static Asset<Texture2D> InventoryTickOff;

		// Token: 0x04006284 RID: 25220
		public static Asset<Texture2D> SplashTexture16x9;

		// Token: 0x04006285 RID: 25221
		public static Asset<Texture2D> SplashTexture4x3;

		// Token: 0x04006286 RID: 25222
		public static Asset<Texture2D> SplashTextureLegoBack;

		// Token: 0x04006287 RID: 25223
		public static Asset<Texture2D> SplashTextureLegoResonanace;

		// Token: 0x04006288 RID: 25224
		public static Asset<Texture2D> SplashTextureLegoTree;

		// Token: 0x04006289 RID: 25225
		public static Asset<Texture2D> SplashTextureLegoFront;

		// Token: 0x0400628A RID: 25226
		public static Asset<Texture2D> Logo;

		// Token: 0x0400628B RID: 25227
		public static Asset<Texture2D> Logo2;

		// Token: 0x0400628C RID: 25228
		public static Asset<Texture2D> Logo3;

		// Token: 0x0400628D RID: 25229
		public static Asset<Texture2D> Logo4;

		// Token: 0x0400628E RID: 25230
		public static Asset<Texture2D> Logo5;

		// Token: 0x0400628F RID: 25231
		public static Asset<Texture2D> Logo6;

		// Token: 0x04006290 RID: 25232
		public static Asset<Texture2D> TextBack;

		// Token: 0x04006291 RID: 25233
		public static Asset<Texture2D> Chat;

		// Token: 0x04006292 RID: 25234
		public static Asset<Texture2D> Chat2;

		// Token: 0x04006293 RID: 25235
		public static Asset<Texture2D> ChatBack;

		// Token: 0x04006294 RID: 25236
		public static Asset<Texture2D> Team;

		// Token: 0x04006295 RID: 25237
		public static Asset<Texture2D> Re;

		// Token: 0x04006296 RID: 25238
		public static Asset<Texture2D> Ra;

		// Token: 0x04006297 RID: 25239
		public static Asset<Texture2D> Splash;

		// Token: 0x04006298 RID: 25240
		public static Asset<Texture2D> Fade;

		// Token: 0x04006299 RID: 25241
		public static Asset<Texture2D> Ninja;

		// Token: 0x0400629A RID: 25242
		public static Asset<Texture2D> AntLion;

		// Token: 0x0400629B RID: 25243
		public static Asset<Texture2D> SpikeBase;

		// Token: 0x0400629C RID: 25244
		public static Asset<Texture2D> Ghost;

		// Token: 0x0400629D RID: 25245
		public static Asset<Texture2D> EvilCactus;

		// Token: 0x0400629E RID: 25246
		public static Asset<Texture2D> GoodCactus;

		// Token: 0x0400629F RID: 25247
		public static Asset<Texture2D> CrimsonCactus;

		// Token: 0x040062A0 RID: 25248
		public static Asset<Texture2D> WraithEye;

		// Token: 0x040062A1 RID: 25249
		public static Asset<Texture2D> Firefly;

		// Token: 0x040062A2 RID: 25250
		public static Asset<Texture2D> FireflyJar;

		// Token: 0x040062A3 RID: 25251
		public static Asset<Texture2D> Lightningbug;

		// Token: 0x040062A4 RID: 25252
		public static Asset<Texture2D> LightningbugJar;

		// Token: 0x040062A5 RID: 25253
		public static Asset<Texture2D>[] JellyfishBowl = new Asset<Texture2D>[3];

		// Token: 0x040062A6 RID: 25254
		public static Asset<Texture2D> GlowSnail;

		// Token: 0x040062A7 RID: 25255
		public static Asset<Texture2D> IceQueen;

		// Token: 0x040062A8 RID: 25256
		public static Asset<Texture2D> SantaTank;

		// Token: 0x040062A9 RID: 25257
		public static Asset<Texture2D> ReaperEye;

		// Token: 0x040062AA RID: 25258
		public static Asset<Texture2D> JackHat;

		// Token: 0x040062AB RID: 25259
		public static Asset<Texture2D> TreeFace;

		// Token: 0x040062AC RID: 25260
		public static Asset<Texture2D> PumpkingFace;

		// Token: 0x040062AD RID: 25261
		public static Asset<Texture2D> DukeFishron;

		// Token: 0x040062AE RID: 25262
		public static Asset<Texture2D>[,] Players;

		// Token: 0x040062AF RID: 25263
		public static Asset<Texture2D>[] PlayerHair = new Asset<Texture2D>[228];

		// Token: 0x040062B0 RID: 25264
		public static Asset<Texture2D>[] PlayerHairAlt = new Asset<Texture2D>[228];

		// Token: 0x040062B1 RID: 25265
		public static Asset<Texture2D> LoadingSunflower;

		// Token: 0x040062B2 RID: 25266
		public static Asset<Texture2D> GolfSwingBarPanel;

		// Token: 0x040062B3 RID: 25267
		public static Asset<Texture2D> GolfSwingBarFill;

		// Token: 0x040062B4 RID: 25268
		public static Asset<Texture2D> SpawnPoint;

		// Token: 0x040062B5 RID: 25269
		public static Asset<Texture2D> SpawnBed;

		// Token: 0x040062B6 RID: 25270
		public static Asset<Texture2D> GolfBallArrow;

		// Token: 0x040062B7 RID: 25271
		public static Asset<Texture2D> GolfBallArrowShadow;

		// Token: 0x040062B8 RID: 25272
		public static Asset<Texture2D> GolfBallOutline;

		// Token: 0x040062B9 RID: 25273
		public static Asset<Texture2D> TexturePackButtons;

		// Token: 0x040062BA RID: 25274
		public static Asset<Texture2D> NpcPortraitBackground;

		// Token: 0x02000592 RID: 1426
		public static class RenderTargets
		{
			// Token: 0x040062BB RID: 25275
			public static PlayerRainbowWingsTextureContent PlayerRainbowWings;

			// Token: 0x040062BC RID: 25276
			public static PlayerTitaniumStormBuffTextureContent PlayerTitaniumStormBuff;

			// Token: 0x040062BD RID: 25277
			public static PlayerQueenSlimeMountTextureContent QueenSlimeMount;
		}
	}
}
