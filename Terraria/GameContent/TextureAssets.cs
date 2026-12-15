using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x020005A3 RID: 1443
	public static class TextureAssets
	{
		// Token: 0x040061FF RID: 25087
		public static Asset<Texture2D>[] InfoIcon = new Asset<Texture2D>[14];

		// Token: 0x04006200 RID: 25088
		public static Asset<Texture2D>[] WireUi = new Asset<Texture2D>[12];

		// Token: 0x04006201 RID: 25089
		public static Asset<Texture2D> BuilderAcc;

		// Token: 0x04006202 RID: 25090
		public static Asset<Texture2D> QuicksIcon;

		// Token: 0x04006203 RID: 25091
		public static Asset<Texture2D>[] Clothes = new Asset<Texture2D>[6];

		// Token: 0x04006204 RID: 25092
		public static Asset<Texture2D>[] MapIcon = new Asset<Texture2D>[9];

		// Token: 0x04006205 RID: 25093
		public static Asset<Texture2D>[] Underworld = new Asset<Texture2D>[14];

		// Token: 0x04006206 RID: 25094
		public static Asset<Texture2D> MapPing;

		// Token: 0x04006207 RID: 25095
		public static Asset<Texture2D> Map;

		// Token: 0x04006208 RID: 25096
		public static Asset<Texture2D>[] MapBGs = new Asset<Texture2D>[42];

		// Token: 0x04006209 RID: 25097
		public static Asset<Texture2D> Hue;

		// Token: 0x0400620A RID: 25098
		public static Asset<Texture2D> FlameRing;

		// Token: 0x0400620B RID: 25099
		public static Asset<Texture2D> MapDeath;

		// Token: 0x0400620C RID: 25100
		public static Asset<Texture2D> ColorSlider;

		// Token: 0x0400620D RID: 25101
		public static Asset<Texture2D> ColorBar;

		// Token: 0x0400620E RID: 25102
		public static Asset<Texture2D> ColorBlip;

		// Token: 0x0400620F RID: 25103
		public static Asset<Texture2D> SmartDig;

		// Token: 0x04006210 RID: 25104
		public static Asset<Texture2D> SmartCursorArrow;

		// Token: 0x04006211 RID: 25105
		public static Asset<Texture2D> ColorHighlight;

		// Token: 0x04006212 RID: 25106
		public static Asset<Texture2D> TileCrack;

		// Token: 0x04006213 RID: 25107
		public static Asset<Texture2D> LockOnCursor;

		// Token: 0x04006214 RID: 25108
		public static Asset<Texture2D> IceBarrier;

		// Token: 0x04006215 RID: 25109
		public static Asset<Texture2D>[] ChestStack = new Asset<Texture2D>[4];

		// Token: 0x04006216 RID: 25110
		public static Asset<Texture2D>[] NpcHead = new Asset<Texture2D>[NPCHeadID.Count];

		// Token: 0x04006217 RID: 25111
		public static Asset<Texture2D>[] NpcHeadBoss = new Asset<Texture2D>[40];

		// Token: 0x04006218 RID: 25112
		public static Asset<Texture2D>[] CraftToggle = new Asset<Texture2D>[6];

		// Token: 0x04006219 RID: 25113
		public static Asset<Texture2D>[] ChestCraft = new Asset<Texture2D>[4];

		// Token: 0x0400621A RID: 25114
		public static Asset<Texture2D>[] BannerToggle = new Asset<Texture2D>[4];

		// Token: 0x0400621B RID: 25115
		public static Asset<Texture2D>[] InventorySort = new Asset<Texture2D>[2];

		// Token: 0x0400621C RID: 25116
		public static Asset<Texture2D>[] TextGlyph = new Asset<Texture2D>[1];

		// Token: 0x0400621D RID: 25117
		public static Asset<Texture2D>[] HotbarRadial = new Asset<Texture2D>[3];

		// Token: 0x0400621E RID: 25118
		public static Asset<Texture2D> CraftUpButton;

		// Token: 0x0400621F RID: 25119
		public static Asset<Texture2D> CraftDownButton;

		// Token: 0x04006220 RID: 25120
		public static Asset<Texture2D> ScrollLeftButton;

		// Token: 0x04006221 RID: 25121
		public static Asset<Texture2D> ScrollRightButton;

		// Token: 0x04006222 RID: 25122
		public static Asset<Texture2D> Frozen;

		// Token: 0x04006223 RID: 25123
		public static Asset<Texture2D> MagicPixel;

		// Token: 0x04006224 RID: 25124
		public static Asset<Texture2D> SettingsPanel;

		// Token: 0x04006225 RID: 25125
		public static Asset<Texture2D> SettingsPanel2;

		// Token: 0x04006226 RID: 25126
		public static Asset<Texture2D>[] Dest = new Asset<Texture2D>[3];

		// Token: 0x04006227 RID: 25127
		public static Asset<Texture2D>[] Gem = new Asset<Texture2D>[7];

		// Token: 0x04006228 RID: 25128
		public static Asset<Texture2D>[] RudolphMount = new Asset<Texture2D>[3];

		// Token: 0x04006229 RID: 25129
		public static Asset<Texture2D> BunnyMount;

		// Token: 0x0400622A RID: 25130
		public static Asset<Texture2D> PigronMount;

		// Token: 0x0400622B RID: 25131
		public static Asset<Texture2D> SlimeMount;

		// Token: 0x0400622C RID: 25132
		public static Asset<Texture2D> MinecartMount;

		// Token: 0x0400622D RID: 25133
		public static Asset<Texture2D> TurtleMount;

		// Token: 0x0400622E RID: 25134
		public static Asset<Texture2D> DesertMinecartMount;

		// Token: 0x0400622F RID: 25135
		public static Asset<Texture2D> FishMinecartMount;

		// Token: 0x04006230 RID: 25136
		public static Asset<Texture2D>[] BeeMount = new Asset<Texture2D>[2];

		// Token: 0x04006231 RID: 25137
		public static Asset<Texture2D>[] UfoMount = new Asset<Texture2D>[2];

		// Token: 0x04006232 RID: 25138
		public static Asset<Texture2D>[] DrillMount = new Asset<Texture2D>[6];

		// Token: 0x04006233 RID: 25139
		public static Asset<Texture2D>[] ScutlixMount = new Asset<Texture2D>[3];

		// Token: 0x04006234 RID: 25140
		public static Asset<Texture2D> UnicornMount;

		// Token: 0x04006235 RID: 25141
		public static Asset<Texture2D> BasiliskMount;

		// Token: 0x04006236 RID: 25142
		public static Asset<Texture2D>[] MinecartMechMount = new Asset<Texture2D>[2];

		// Token: 0x04006237 RID: 25143
		public static Asset<Texture2D>[] CuteFishronMount = new Asset<Texture2D>[2];

		// Token: 0x04006238 RID: 25144
		public static Asset<Texture2D> MinecartWoodMount;

		// Token: 0x04006239 RID: 25145
		public static Asset<Texture2D>[] Wings = new Asset<Texture2D>[ArmorIDs.Wing.Count];

		// Token: 0x0400623A RID: 25146
		public static Asset<Texture2D>[] ArmorHead = new Asset<Texture2D>[ArmorIDs.Head.Count];

		// Token: 0x0400623B RID: 25147
		public static Asset<Texture2D>[] ArmorBody = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x0400623C RID: 25148
		public static Asset<Texture2D>[] ArmorBodyComposite = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x0400623D RID: 25149
		public static Asset<Texture2D>[] FemaleBody = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x0400623E RID: 25150
		public static Asset<Texture2D>[] ArmorArm = new Asset<Texture2D>[ArmorIDs.Body.Count];

		// Token: 0x0400623F RID: 25151
		public static Asset<Texture2D>[] ArmorLeg = new Asset<Texture2D>[ArmorIDs.Legs.Count];

		// Token: 0x04006240 RID: 25152
		public static Asset<Texture2D>[] AccHandsOn = new Asset<Texture2D>[ArmorIDs.HandOn.Count];

		// Token: 0x04006241 RID: 25153
		public static Asset<Texture2D>[] AccHandsOnComposite = new Asset<Texture2D>[ArmorIDs.HandOn.Count];

		// Token: 0x04006242 RID: 25154
		public static Asset<Texture2D>[] AccHandsOff = new Asset<Texture2D>[ArmorIDs.HandOff.Count];

		// Token: 0x04006243 RID: 25155
		public static Asset<Texture2D>[] AccHandsOffComposite = new Asset<Texture2D>[ArmorIDs.HandOff.Count];

		// Token: 0x04006244 RID: 25156
		public static Asset<Texture2D>[] AccBack = new Asset<Texture2D>[ArmorIDs.Back.Count];

		// Token: 0x04006245 RID: 25157
		public static Asset<Texture2D>[] AccFront = new Asset<Texture2D>[ArmorIDs.Front.Count];

		// Token: 0x04006246 RID: 25158
		public static Asset<Texture2D>[] AccShoes = new Asset<Texture2D>[ArmorIDs.Shoe.Count];

		// Token: 0x04006247 RID: 25159
		public static Asset<Texture2D>[] AccWaist = new Asset<Texture2D>[ArmorIDs.Waist.Count];

		// Token: 0x04006248 RID: 25160
		public static Asset<Texture2D>[] AccShield = new Asset<Texture2D>[ArmorIDs.Shield.Count];

		// Token: 0x04006249 RID: 25161
		public static Asset<Texture2D>[] AccNeck = new Asset<Texture2D>[ArmorIDs.Neck.Count];

		// Token: 0x0400624A RID: 25162
		public static Asset<Texture2D>[] AccFace = new Asset<Texture2D>[(int)ArmorIDs.Face.Count];

		// Token: 0x0400624B RID: 25163
		public static Asset<Texture2D>[] AccBalloon = new Asset<Texture2D>[ArmorIDs.Balloon.Count];

		// Token: 0x0400624C RID: 25164
		public static Asset<Texture2D>[] AccBeard = new Asset<Texture2D>[(int)ArmorIDs.Beard.Count];

		// Token: 0x0400624D RID: 25165
		public static Asset<Texture2D> Pulley;

		// Token: 0x0400624E RID: 25166
		public static Asset<Texture2D>[] XmasTree = new Asset<Texture2D>[5];

		// Token: 0x0400624F RID: 25167
		public static Asset<Texture2D>[] Flames = new Asset<Texture2D>[18];

		// Token: 0x04006250 RID: 25168
		public static Asset<Texture2D> Timer;

		// Token: 0x04006251 RID: 25169
		public static Asset<Texture2D>[] Reforge = new Asset<Texture2D>[2];

		// Token: 0x04006252 RID: 25170
		public static Asset<Texture2D> EmoteMenuButton;

		// Token: 0x04006253 RID: 25171
		public static Asset<Texture2D> BestiaryMenuButton;

		// Token: 0x04006254 RID: 25172
		public static Asset<Texture2D> WallOutline;

		// Token: 0x04006255 RID: 25173
		public static Asset<Texture2D> Actuator;

		// Token: 0x04006256 RID: 25174
		public static Asset<Texture2D> Wire;

		// Token: 0x04006257 RID: 25175
		public static Asset<Texture2D> Wire2;

		// Token: 0x04006258 RID: 25176
		public static Asset<Texture2D> Wire3;

		// Token: 0x04006259 RID: 25177
		public static Asset<Texture2D> Wire4;

		// Token: 0x0400625A RID: 25178
		public static Asset<Texture2D> WireNew;

		// Token: 0x0400625B RID: 25179
		public static Asset<Texture2D>[] Camera = new Asset<Texture2D>[8];

		// Token: 0x0400625C RID: 25180
		public static Asset<Texture2D> FlyingCarpet;

		// Token: 0x0400625D RID: 25181
		public static Asset<Texture2D> Grid;

		// Token: 0x0400625E RID: 25182
		public static Asset<Texture2D> LightDisc;

		// Token: 0x0400625F RID: 25183
		public static Asset<Texture2D> EyeLaser;

		// Token: 0x04006260 RID: 25184
		public static Asset<Texture2D> BoneEyes;

		// Token: 0x04006261 RID: 25185
		public static Asset<Texture2D> BoneLaser;

		// Token: 0x04006262 RID: 25186
		public static Asset<Texture2D> Trash;

		// Token: 0x04006263 RID: 25187
		public static Asset<Texture2D> FishingLine;

		// Token: 0x04006264 RID: 25188
		public static Asset<Texture2D> Beetle;

		// Token: 0x04006265 RID: 25189
		public static Asset<Texture2D> Probe;

		// Token: 0x04006266 RID: 25190
		public static Asset<Texture2D> EyeLaserSmall;

		// Token: 0x04006267 RID: 25191
		public static Asset<Texture2D> XmasLight;

		// Token: 0x04006268 RID: 25192
		public static Asset<Texture2D>[] Golem = new Asset<Texture2D>[4];

		// Token: 0x04006269 RID: 25193
		public static Asset<Texture2D> Confuse;

		// Token: 0x0400626A RID: 25194
		public static Asset<Texture2D> SunOrb;

		// Token: 0x0400626B RID: 25195
		public static Asset<Texture2D> SunAltar;

		// Token: 0x0400626C RID: 25196
		public static Asset<Texture2D>[] Chains = new Asset<Texture2D>[(int)ChainID.Count];

		// Token: 0x0400626D RID: 25197
		public static Asset<Texture2D> Chain;

		// Token: 0x0400626E RID: 25198
		public static Asset<Texture2D>[] GemChain = new Asset<Texture2D>[7];

		// Token: 0x0400626F RID: 25199
		public static Asset<Texture2D> Chain2;

		// Token: 0x04006270 RID: 25200
		public static Asset<Texture2D> Chain3;

		// Token: 0x04006271 RID: 25201
		public static Asset<Texture2D> Chain4;

		// Token: 0x04006272 RID: 25202
		public static Asset<Texture2D> Chain5;

		// Token: 0x04006273 RID: 25203
		public static Asset<Texture2D> Chain6;

		// Token: 0x04006274 RID: 25204
		public static Asset<Texture2D> Chain7;

		// Token: 0x04006275 RID: 25205
		public static Asset<Texture2D> Chain8;

		// Token: 0x04006276 RID: 25206
		public static Asset<Texture2D> Chain9;

		// Token: 0x04006277 RID: 25207
		public static Asset<Texture2D> Chain10;

		// Token: 0x04006278 RID: 25208
		public static Asset<Texture2D> Chain11;

		// Token: 0x04006279 RID: 25209
		public static Asset<Texture2D> Chain12;

		// Token: 0x0400627A RID: 25210
		public static Asset<Texture2D> Chain13;

		// Token: 0x0400627B RID: 25211
		public static Asset<Texture2D> Chain14;

		// Token: 0x0400627C RID: 25212
		public static Asset<Texture2D> Chain15;

		// Token: 0x0400627D RID: 25213
		public static Asset<Texture2D> Chain16;

		// Token: 0x0400627E RID: 25214
		public static Asset<Texture2D> Chain17;

		// Token: 0x0400627F RID: 25215
		public static Asset<Texture2D> Chain18;

		// Token: 0x04006280 RID: 25216
		public static Asset<Texture2D> Chain19;

		// Token: 0x04006281 RID: 25217
		public static Asset<Texture2D> Chain20;

		// Token: 0x04006282 RID: 25218
		public static Asset<Texture2D> Chain21;

		// Token: 0x04006283 RID: 25219
		public static Asset<Texture2D> Chain22;

		// Token: 0x04006284 RID: 25220
		public static Asset<Texture2D> Chain23;

		// Token: 0x04006285 RID: 25221
		public static Asset<Texture2D> Chain24;

		// Token: 0x04006286 RID: 25222
		public static Asset<Texture2D> Chain25;

		// Token: 0x04006287 RID: 25223
		public static Asset<Texture2D> Chain26;

		// Token: 0x04006288 RID: 25224
		public static Asset<Texture2D> Chain27;

		// Token: 0x04006289 RID: 25225
		public static Asset<Texture2D> Chain28;

		// Token: 0x0400628A RID: 25226
		public static Asset<Texture2D> Chain29;

		// Token: 0x0400628B RID: 25227
		public static Asset<Texture2D> Chain30;

		// Token: 0x0400628C RID: 25228
		public static Asset<Texture2D> Chain31;

		// Token: 0x0400628D RID: 25229
		public static Asset<Texture2D> Chain32;

		// Token: 0x0400628E RID: 25230
		public static Asset<Texture2D> Chain33;

		// Token: 0x0400628F RID: 25231
		public static Asset<Texture2D> Chain34;

		// Token: 0x04006290 RID: 25232
		public static Asset<Texture2D> Chain35;

		// Token: 0x04006291 RID: 25233
		public static Asset<Texture2D> Chain36;

		// Token: 0x04006292 RID: 25234
		public static Asset<Texture2D> Chain37;

		// Token: 0x04006293 RID: 25235
		public static Asset<Texture2D> Chain38;

		// Token: 0x04006294 RID: 25236
		public static Asset<Texture2D> Chain39;

		// Token: 0x04006295 RID: 25237
		public static Asset<Texture2D> Chain40;

		// Token: 0x04006296 RID: 25238
		public static Asset<Texture2D> Chain41;

		// Token: 0x04006297 RID: 25239
		public static Asset<Texture2D> Chain42;

		// Token: 0x04006298 RID: 25240
		public static Asset<Texture2D> Chain43;

		// Token: 0x04006299 RID: 25241
		public static Asset<Texture2D> Hb1;

		// Token: 0x0400629A RID: 25242
		public static Asset<Texture2D> Hb2;

		// Token: 0x0400629B RID: 25243
		public static Asset<Texture2D> Chaos;

		// Token: 0x0400629C RID: 25244
		public static Asset<Texture2D> Cd;

		// Token: 0x0400629D RID: 25245
		public static Asset<Texture2D> Wof;

		// Token: 0x0400629E RID: 25246
		public static Asset<Texture2D> BoneArm;

		// Token: 0x0400629F RID: 25247
		public static Asset<Texture2D> BoneArm2;

		// Token: 0x040062A0 RID: 25248
		public static Asset<Texture2D> BoneArm3;

		// Token: 0x040062A1 RID: 25249
		public static Asset<Texture2D> PumpkingArm;

		// Token: 0x040062A2 RID: 25250
		public static Asset<Texture2D> PumpkingCloak;

		// Token: 0x040062A3 RID: 25251
		public static Asset<Texture2D>[] EquipPage = new Asset<Texture2D>[11];

		// Token: 0x040062A4 RID: 25252
		public static Asset<Texture2D> HouseBanner;

		// Token: 0x040062A5 RID: 25253
		public static Asset<Texture2D>[] Invite = new Asset<Texture2D>[2];

		// Token: 0x040062A6 RID: 25254
		public static Asset<Texture2D> NPCHappiness;

		// Token: 0x040062A7 RID: 25255
		public static Asset<Texture2D>[] Pvp = new Asset<Texture2D>[3];

		// Token: 0x040062A8 RID: 25256
		public static Asset<Texture2D>[] NpcToggle = new Asset<Texture2D>[2];

		// Token: 0x040062A9 RID: 25257
		public static Asset<Texture2D>[] HbLock = new Asset<Texture2D>[2];

		// Token: 0x040062AA RID: 25258
		public static Asset<Texture2D>[] blockReplaceIcon = new Asset<Texture2D>[2];

		// Token: 0x040062AB RID: 25259
		public static Asset<Texture2D>[] Buff = new Asset<Texture2D>[BuffID.Count];

		// Token: 0x040062AC RID: 25260
		public static Asset<Texture2D>[] Item = new Asset<Texture2D>[(int)ItemID.Count];

		// Token: 0x040062AD RID: 25261
		public static Asset<Texture2D>[] ItemFlame = new Asset<Texture2D>[(int)ItemID.Count];

		// Token: 0x040062AE RID: 25262
		public static Asset<Texture2D>[] Npc = new Asset<Texture2D>[(int)NPCID.Count];

		// Token: 0x040062AF RID: 25263
		public static Asset<Texture2D>[] Projectile = new Asset<Texture2D>[(int)ProjectileID.Count];

		// Token: 0x040062B0 RID: 25264
		public static Asset<Texture2D>[] Gore = new Asset<Texture2D>[GoreID.Count];

		// Token: 0x040062B1 RID: 25265
		public static Asset<Texture2D>[] BackPack = new Asset<Texture2D>[10];

		// Token: 0x040062B2 RID: 25266
		public static Asset<Texture2D> Rain;

		// Token: 0x040062B3 RID: 25267
		public static Asset<Texture2D>[] GlowMask = new Asset<Texture2D>[(int)GlowMaskID.Count];

		// Token: 0x040062B4 RID: 25268
		public static Asset<Texture2D>[] Extra = new Asset<Texture2D>[(int)ExtrasID.Count];

		// Token: 0x040062B5 RID: 25269
		public static Asset<Texture2D>[] HighlightMask = new Asset<Texture2D>[(int)TileID.Count];

		// Token: 0x040062B6 RID: 25270
		public static Asset<Texture2D>[] Coin = new Asset<Texture2D>[4];

		// Token: 0x040062B7 RID: 25271
		public static Asset<Texture2D>[] Cursors = new Asset<Texture2D>[18];

		// Token: 0x040062B8 RID: 25272
		public static Asset<Texture2D> CursorRadial;

		// Token: 0x040062B9 RID: 25273
		public static Asset<Texture2D> Dust;

		// Token: 0x040062BA RID: 25274
		public static Asset<Texture2D> Sun;

		// Token: 0x040062BB RID: 25275
		public static Asset<Texture2D> Sun2;

		// Token: 0x040062BC RID: 25276
		public static Asset<Texture2D> Sun3;

		// Token: 0x040062BD RID: 25277
		public static Asset<Texture2D>[] Moon = new Asset<Texture2D>[9];

		// Token: 0x040062BE RID: 25278
		public static Asset<Texture2D> SmileyMoon;

		// Token: 0x040062BF RID: 25279
		public static Asset<Texture2D> PumpkinMoon;

		// Token: 0x040062C0 RID: 25280
		public static Asset<Texture2D> SnowMoon;

		// Token: 0x040062C1 RID: 25281
		public static Asset<Texture2D> OneDropLogo;

		// Token: 0x040062C2 RID: 25282
		public static Asset<Texture2D>[] Tile = new Asset<Texture2D>[(int)TileID.Count];

		// Token: 0x040062C3 RID: 25283
		public static Asset<Texture2D> BlackTile;

		// Token: 0x040062C4 RID: 25284
		public static Asset<Texture2D>[] Wall = new Asset<Texture2D>[(int)WallID.Count];

		// Token: 0x040062C5 RID: 25285
		public static Asset<Texture2D>[] Background = new Asset<Texture2D>[Main.maxBackgrounds];

		// Token: 0x040062C6 RID: 25286
		public static Asset<Texture2D>[] Cloud = new Asset<Texture2D>[CloudID.Count];

		// Token: 0x040062C7 RID: 25287
		public static Asset<Texture2D>[] Star = new Asset<Texture2D>[4];

		// Token: 0x040062C8 RID: 25288
		public static Asset<Texture2D>[] Liquid = new Asset<Texture2D>[15];

		// Token: 0x040062C9 RID: 25289
		public static Asset<Texture2D>[] LiquidSlope = new Asset<Texture2D>[15];

		// Token: 0x040062CA RID: 25290
		public static Asset<Texture2D> Heart;

		// Token: 0x040062CB RID: 25291
		public static Asset<Texture2D> Heart2;

		// Token: 0x040062CC RID: 25292
		public static Asset<Texture2D> Mana;

		// Token: 0x040062CD RID: 25293
		public static Asset<Texture2D> Bubble;

		// Token: 0x040062CE RID: 25294
		public static Asset<Texture2D> Flame;

		// Token: 0x040062CF RID: 25295
		public static Asset<Texture2D>[] CageTop = new Asset<Texture2D>[5];

		// Token: 0x040062D0 RID: 25296
		public static Asset<Texture2D>[] TreeTop = new Asset<Texture2D>[32];

		// Token: 0x040062D1 RID: 25297
		public static Asset<Texture2D>[] TreeBranch = new Asset<Texture2D>[32];

		// Token: 0x040062D2 RID: 25298
		public static Asset<Texture2D>[] Wood = new Asset<Texture2D>[7];

		// Token: 0x040062D3 RID: 25299
		public static Asset<Texture2D> ShroomCap;

		// Token: 0x040062D4 RID: 25300
		public static Asset<Texture2D> InventoryBack;

		// Token: 0x040062D5 RID: 25301
		public static Asset<Texture2D> InventoryBack2;

		// Token: 0x040062D6 RID: 25302
		public static Asset<Texture2D> InventoryBack3;

		// Token: 0x040062D7 RID: 25303
		public static Asset<Texture2D> InventoryBack4;

		// Token: 0x040062D8 RID: 25304
		public static Asset<Texture2D> InventoryBack5;

		// Token: 0x040062D9 RID: 25305
		public static Asset<Texture2D> InventoryBack6;

		// Token: 0x040062DA RID: 25306
		public static Asset<Texture2D> InventoryBack7;

		// Token: 0x040062DB RID: 25307
		public static Asset<Texture2D> InventoryBack8;

		// Token: 0x040062DC RID: 25308
		public static Asset<Texture2D> InventoryBack9;

		// Token: 0x040062DD RID: 25309
		public static Asset<Texture2D> InventoryBack10;

		// Token: 0x040062DE RID: 25310
		public static Asset<Texture2D> InventoryBack11;

		// Token: 0x040062DF RID: 25311
		public static Asset<Texture2D> InventoryBack12;

		// Token: 0x040062E0 RID: 25312
		public static Asset<Texture2D> InventoryBack13;

		// Token: 0x040062E1 RID: 25313
		public static Asset<Texture2D> InventoryBack14;

		// Token: 0x040062E2 RID: 25314
		public static Asset<Texture2D> InventoryBack15;

		// Token: 0x040062E3 RID: 25315
		public static Asset<Texture2D> InventoryBack16;

		// Token: 0x040062E4 RID: 25316
		public static Asset<Texture2D> InventoryBack17;

		// Token: 0x040062E5 RID: 25317
		public static Asset<Texture2D> InventoryBack18;

		// Token: 0x040062E6 RID: 25318
		public static Asset<Texture2D> InventoryBack19;

		// Token: 0x040062E7 RID: 25319
		public static Asset<Texture2D> InventoryBack20;

		// Token: 0x040062E8 RID: 25320
		public static Asset<Texture2D> InventoryBack21;

		// Token: 0x040062E9 RID: 25321
		public static Asset<Texture2D> InventoryBack22;

		// Token: 0x040062EA RID: 25322
		public static Asset<Texture2D> InventoryBack23;

		// Token: 0x040062EB RID: 25323
		public static Asset<Texture2D> InventoryBack24;

		// Token: 0x040062EC RID: 25324
		public static Asset<Texture2D> InventoryBack25;

		// Token: 0x040062ED RID: 25325
		public static Asset<Texture2D> HairStyleBack;

		// Token: 0x040062EE RID: 25326
		public static Asset<Texture2D> ClothesStyleBack;

		// Token: 0x040062EF RID: 25327
		public static Asset<Texture2D> InventoryTickOn;

		// Token: 0x040062F0 RID: 25328
		public static Asset<Texture2D> InventoryTickOff;

		// Token: 0x040062F1 RID: 25329
		public static Asset<Texture2D> SplashTexture16x9;

		// Token: 0x040062F2 RID: 25330
		public static Asset<Texture2D> SplashTexture4x3;

		// Token: 0x040062F3 RID: 25331
		public static Asset<Texture2D> SplashTextureLegoBack;

		// Token: 0x040062F4 RID: 25332
		public static Asset<Texture2D> SplashTextureLegoResonanace;

		// Token: 0x040062F5 RID: 25333
		public static Asset<Texture2D> SplashTextureLegoTree;

		// Token: 0x040062F6 RID: 25334
		public static Asset<Texture2D> SplashTextureLegoFront;

		// Token: 0x040062F7 RID: 25335
		public static Asset<Texture2D> Logo;

		// Token: 0x040062F8 RID: 25336
		public static Asset<Texture2D> Logo2;

		// Token: 0x040062F9 RID: 25337
		public static Asset<Texture2D> Logo3;

		// Token: 0x040062FA RID: 25338
		public static Asset<Texture2D> Logo4;

		// Token: 0x040062FB RID: 25339
		public static Asset<Texture2D> Logo5;

		// Token: 0x040062FC RID: 25340
		public static Asset<Texture2D> Logo6;

		// Token: 0x040062FD RID: 25341
		public static Asset<Texture2D> TextBack;

		// Token: 0x040062FE RID: 25342
		public static Asset<Texture2D> Chat;

		// Token: 0x040062FF RID: 25343
		public static Asset<Texture2D> Chat2;

		// Token: 0x04006300 RID: 25344
		public static Asset<Texture2D> ChatBack;

		// Token: 0x04006301 RID: 25345
		public static Asset<Texture2D> Team;

		// Token: 0x04006302 RID: 25346
		public static Asset<Texture2D> Re;

		// Token: 0x04006303 RID: 25347
		public static Asset<Texture2D> Ra;

		// Token: 0x04006304 RID: 25348
		public static Asset<Texture2D> Splash;

		// Token: 0x04006305 RID: 25349
		public static Asset<Texture2D> Fade;

		// Token: 0x04006306 RID: 25350
		public static Asset<Texture2D> Ninja;

		// Token: 0x04006307 RID: 25351
		public static Asset<Texture2D> AntLion;

		// Token: 0x04006308 RID: 25352
		public static Asset<Texture2D> SpikeBase;

		// Token: 0x04006309 RID: 25353
		public static Asset<Texture2D> Ghost;

		// Token: 0x0400630A RID: 25354
		public static Asset<Texture2D> EvilCactus;

		// Token: 0x0400630B RID: 25355
		public static Asset<Texture2D> GoodCactus;

		// Token: 0x0400630C RID: 25356
		public static Asset<Texture2D> CrimsonCactus;

		// Token: 0x0400630D RID: 25357
		public static Asset<Texture2D> WraithEye;

		// Token: 0x0400630E RID: 25358
		public static Asset<Texture2D> Firefly;

		// Token: 0x0400630F RID: 25359
		public static Asset<Texture2D> FireflyJar;

		// Token: 0x04006310 RID: 25360
		public static Asset<Texture2D> Lightningbug;

		// Token: 0x04006311 RID: 25361
		public static Asset<Texture2D> LightningbugJar;

		// Token: 0x04006312 RID: 25362
		public static Asset<Texture2D>[] JellyfishBowl = new Asset<Texture2D>[3];

		// Token: 0x04006313 RID: 25363
		public static Asset<Texture2D> GlowSnail;

		// Token: 0x04006314 RID: 25364
		public static Asset<Texture2D> IceQueen;

		// Token: 0x04006315 RID: 25365
		public static Asset<Texture2D> SantaTank;

		// Token: 0x04006316 RID: 25366
		public static Asset<Texture2D> ReaperEye;

		// Token: 0x04006317 RID: 25367
		public static Asset<Texture2D> JackHat;

		// Token: 0x04006318 RID: 25368
		public static Asset<Texture2D> TreeFace;

		// Token: 0x04006319 RID: 25369
		public static Asset<Texture2D> PumpkingFace;

		// Token: 0x0400631A RID: 25370
		public static Asset<Texture2D> DukeFishron;

		// Token: 0x0400631B RID: 25371
		public static Asset<Texture2D>[,] Players;

		// Token: 0x0400631C RID: 25372
		public static Asset<Texture2D>[] PlayerHair = new Asset<Texture2D>[228];

		// Token: 0x0400631D RID: 25373
		public static Asset<Texture2D>[] PlayerHairAlt = new Asset<Texture2D>[228];

		// Token: 0x0400631E RID: 25374
		public static Asset<Texture2D> LoadingSunflower;

		// Token: 0x0400631F RID: 25375
		public static Asset<Texture2D> GolfSwingBarPanel;

		// Token: 0x04006320 RID: 25376
		public static Asset<Texture2D> GolfSwingBarFill;

		// Token: 0x04006321 RID: 25377
		public static Asset<Texture2D> SpawnPoint;

		// Token: 0x04006322 RID: 25378
		public static Asset<Texture2D> SpawnBed;

		// Token: 0x04006323 RID: 25379
		public static Asset<Texture2D> GolfBallArrow;

		// Token: 0x04006324 RID: 25380
		public static Asset<Texture2D> GolfBallArrowShadow;

		// Token: 0x04006325 RID: 25381
		public static Asset<Texture2D> GolfBallOutline;

		// Token: 0x04006326 RID: 25382
		public static Asset<Texture2D> TexturePackButtons;

		// Token: 0x04006327 RID: 25383
		public static Asset<Texture2D> NpcPortraitBackground;

		// Token: 0x020005A4 RID: 1444
		public static class RenderTargets
		{
			// Token: 0x04006328 RID: 25384
			public static PlayerRainbowWingsTextureContent PlayerRainbowWings;

			// Token: 0x04006329 RID: 25385
			public static PlayerTitaniumStormBuffTextureContent PlayerTitaniumStormBuff;

			// Token: 0x0400632A RID: 25386
			public static PlayerQueenSlimeMountTextureContent QueenSlimeMount;
		}
	}
}
