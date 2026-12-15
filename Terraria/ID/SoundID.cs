using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria.Audio;
using Terraria.Testing;

namespace Terraria.ID
{
	// Token: 0x0200040D RID: 1037
	public class SoundID
	{
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06002AC8 RID: 10952 RVA: 0x00572993 File Offset: 0x00570B93
		public static int TrackableLegacySoundCount
		{
			get
			{
				return SoundID._trackableLegacySoundPathList.Count;
			}
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x0057299F File Offset: 0x00570B9F
		public static string GetTrackableLegacySoundPath(int id)
		{
			return SoundID._trackableLegacySoundPathList[id];
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x005729AC File Offset: 0x00570BAC
		private static LegacySoundStyle CreateTrackable(string name, SoundID.SoundStyleDefaults defaults, int maxInstances = 0)
		{
			return SoundID.CreateTrackable(name, 1, defaults.Type, maxInstances).WithPitchVariance(defaults.PitchVariance).WithVolume(defaults.Volume);
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x005729D2 File Offset: 0x00570BD2
		private static LegacySoundStyle CreateTrackable(string name, int variations, SoundID.SoundStyleDefaults defaults, int maxInstances = 0)
		{
			return SoundID.CreateTrackable(name, variations, defaults.Type, maxInstances).WithPitchVariance(defaults.PitchVariance).WithVolume(defaults.Volume);
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x005729F8 File Offset: 0x00570BF8
		private static LegacySoundStyle CreateTrackable(string name, SoundType type = SoundType.Sound, int maxInstances = 0)
		{
			return SoundID.CreateTrackable(name, 1, type, maxInstances);
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x00572A04 File Offset: 0x00570C04
		private static LegacySoundStyle CreateTrackable(string name, int variations, SoundType type = SoundType.Sound, int maxInstances = 0)
		{
			if (SoundID._trackableLegacySoundPathList == null)
			{
				SoundID._trackableLegacySoundPathList = new List<string>();
			}
			int count = SoundID._trackableLegacySoundPathList.Count;
			Invariant.Assert(variations > 0, "Sounds should always have at least one variation, as it is inclusive of the base sound.");
			if (variations == 1)
			{
				SoundID._trackableLegacySoundPathList.Add(name);
			}
			else
			{
				for (int i = 0; i < variations; i++)
				{
					SoundID._trackableLegacySoundPathList.Add(name + "_" + i);
				}
			}
			return new LegacySoundStyle(42, count, variations, type, maxInstances);
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x00572A80 File Offset: 0x00570C80
		public static void FillAccessMap()
		{
			Dictionary<string, LegacySoundStyle> ret = new Dictionary<string, LegacySoundStyle>();
			Dictionary<string, ushort> ret2 = new Dictionary<string, ushort>();
			Dictionary<ushort, LegacySoundStyle> ret3 = new Dictionary<ushort, LegacySoundStyle>();
			ushort nextIndex = 0;
			List<FieldInfo> list = (from f in typeof(SoundID).GetFields(BindingFlags.Static | BindingFlags.Public)
			where f.FieldType == typeof(LegacySoundStyle)
			select f).ToList<FieldInfo>();
			list.Sort((FieldInfo a, FieldInfo b) => string.Compare(a.Name, b.Name));
			list.ForEach(delegate(FieldInfo field)
			{
				ret[field.Name] = (LegacySoundStyle)field.GetValue(null);
				ushort nextIndex;
				ret2[field.Name] = nextIndex;
				ret3[nextIndex] = (LegacySoundStyle)field.GetValue(null);
				nextIndex = nextIndex;
				nextIndex += 1;
			});
			SoundID.SoundByName = ret;
			SoundID.IndexByName = ret2;
			SoundID.SoundByIndex = ret3;
		}

		// Token: 0x04002942 RID: 10562
		private static readonly SoundID.SoundStyleDefaults ItemDefaults = new SoundID.SoundStyleDefaults(1f, 0.06f, SoundType.Sound);

		// Token: 0x04002943 RID: 10563
		public const int Dig = 0;

		// Token: 0x04002944 RID: 10564
		public const int PlayerHit = 1;

		// Token: 0x04002945 RID: 10565
		public const int Item = 2;

		// Token: 0x04002946 RID: 10566
		public const int NPCHit = 3;

		// Token: 0x04002947 RID: 10567
		public const int NPCKilled = 4;

		// Token: 0x04002948 RID: 10568
		public const int PlayerKilled = 5;

		// Token: 0x04002949 RID: 10569
		public const int Grass = 6;

		// Token: 0x0400294A RID: 10570
		public const int Grab = 7;

		// Token: 0x0400294B RID: 10571
		public const int DoorOpen = 8;

		// Token: 0x0400294C RID: 10572
		public const int DoorClosed = 9;

		// Token: 0x0400294D RID: 10573
		public const int MenuOpen = 10;

		// Token: 0x0400294E RID: 10574
		public const int MenuClose = 11;

		// Token: 0x0400294F RID: 10575
		public const int MenuTick = 12;

		// Token: 0x04002950 RID: 10576
		public const int Shatter = 13;

		// Token: 0x04002951 RID: 10577
		public const int ZombieMoan = 14;

		// Token: 0x04002952 RID: 10578
		public const int Roar = 15;

		// Token: 0x04002953 RID: 10579
		public const int DoubleJump = 16;

		// Token: 0x04002954 RID: 10580
		public const int Run = 17;

		// Token: 0x04002955 RID: 10581
		public const int Coins = 18;

		// Token: 0x04002956 RID: 10582
		public const int Splash = 19;

		// Token: 0x04002957 RID: 10583
		public const int FemaleHit = 20;

		// Token: 0x04002958 RID: 10584
		public const int Tink = 21;

		// Token: 0x04002959 RID: 10585
		public const int Unlock = 22;

		// Token: 0x0400295A RID: 10586
		public const int Drown = 23;

		// Token: 0x0400295B RID: 10587
		public const int Chat = 24;

		// Token: 0x0400295C RID: 10588
		public const int MaxMana = 25;

		// Token: 0x0400295D RID: 10589
		public const int Mummy = 26;

		// Token: 0x0400295E RID: 10590
		public const int Pixie = 27;

		// Token: 0x0400295F RID: 10591
		public const int Mech = 28;

		// Token: 0x04002960 RID: 10592
		public const int Zombie = 29;

		// Token: 0x04002961 RID: 10593
		public const int Duck = 30;

		// Token: 0x04002962 RID: 10594
		public const int Frog = 31;

		// Token: 0x04002963 RID: 10595
		public const int Bird = 32;

		// Token: 0x04002964 RID: 10596
		public const int Critter = 33;

		// Token: 0x04002965 RID: 10597
		public const int Waterfall = 34;

		// Token: 0x04002966 RID: 10598
		public const int Lavafall = 35;

		// Token: 0x04002967 RID: 10599
		public const int ForceRoar = 36;

		// Token: 0x04002968 RID: 10600
		public const int Meowmere = 37;

		// Token: 0x04002969 RID: 10601
		public const int CoinPickup = 38;

		// Token: 0x0400296A RID: 10602
		public const int Drip = 39;

		// Token: 0x0400296B RID: 10603
		public const int Camera = 40;

		// Token: 0x0400296C RID: 10604
		public const int MoonLord = 41;

		// Token: 0x0400296D RID: 10605
		public const int Trackable = 42;

		// Token: 0x0400296E RID: 10606
		public const int Thunder = 43;

		// Token: 0x0400296F RID: 10607
		public const int Seagull = 44;

		// Token: 0x04002970 RID: 10608
		public const int Dolphin = 45;

		// Token: 0x04002971 RID: 10609
		public const int Owl = 46;

		// Token: 0x04002972 RID: 10610
		public const int GuitarC = 47;

		// Token: 0x04002973 RID: 10611
		public const int GuitarD = 48;

		// Token: 0x04002974 RID: 10612
		public const int GuitarEm = 49;

		// Token: 0x04002975 RID: 10613
		public const int GuitarG = 50;

		// Token: 0x04002976 RID: 10614
		public const int GuitarBm = 51;

		// Token: 0x04002977 RID: 10615
		public const int GuitarAm = 52;

		// Token: 0x04002978 RID: 10616
		public const int DrumHiHat = 53;

		// Token: 0x04002979 RID: 10617
		public const int DrumTomHigh = 54;

		// Token: 0x0400297A RID: 10618
		public const int DrumTomLow = 55;

		// Token: 0x0400297B RID: 10619
		public const int DrumTomMid = 56;

		// Token: 0x0400297C RID: 10620
		public const int DrumClosedHiHat = 57;

		// Token: 0x0400297D RID: 10621
		public const int DrumCymbal1 = 58;

		// Token: 0x0400297E RID: 10622
		public const int DrumCymbal2 = 59;

		// Token: 0x0400297F RID: 10623
		public const int DrumKick = 60;

		// Token: 0x04002980 RID: 10624
		public const int DrumTamaSnare = 61;

		// Token: 0x04002981 RID: 10625
		public const int DrumFloorTom = 62;

		// Token: 0x04002982 RID: 10626
		public const int Research = 63;

		// Token: 0x04002983 RID: 10627
		public const int ResearchComplete = 64;

		// Token: 0x04002984 RID: 10628
		public const int QueenSlime = 65;

		// Token: 0x04002985 RID: 10629
		public const int Clown = 66;

		// Token: 0x04002986 RID: 10630
		public const int Cockatiel = 67;

		// Token: 0x04002987 RID: 10631
		public const int Macaw = 68;

		// Token: 0x04002988 RID: 10632
		public const int Toucan = 69;

		// Token: 0x04002989 RID: 10633
		public static readonly LegacySoundStyle NPCHit1 = new LegacySoundStyle(3, 1, SoundType.Sound, 0);

		// Token: 0x0400298A RID: 10634
		public static readonly LegacySoundStyle NPCHit2 = new LegacySoundStyle(3, 2, SoundType.Sound, 0);

		// Token: 0x0400298B RID: 10635
		public static readonly LegacySoundStyle NPCHit3 = new LegacySoundStyle(3, 3, SoundType.Sound, 0);

		// Token: 0x0400298C RID: 10636
		public static readonly LegacySoundStyle NPCHit4 = new LegacySoundStyle(3, 4, SoundType.Sound, 0);

		// Token: 0x0400298D RID: 10637
		public static readonly LegacySoundStyle NPCHit5 = new LegacySoundStyle(3, 5, SoundType.Sound, 0);

		// Token: 0x0400298E RID: 10638
		public static readonly LegacySoundStyle NPCHit6 = new LegacySoundStyle(3, 6, SoundType.Sound, 0);

		// Token: 0x0400298F RID: 10639
		public static readonly LegacySoundStyle NPCHit7 = new LegacySoundStyle(3, 7, SoundType.Sound, 0);

		// Token: 0x04002990 RID: 10640
		public static readonly LegacySoundStyle NPCHit8 = new LegacySoundStyle(3, 8, SoundType.Sound, 0);

		// Token: 0x04002991 RID: 10641
		public static readonly LegacySoundStyle NPCHit9 = new LegacySoundStyle(3, 9, SoundType.Sound, 0);

		// Token: 0x04002992 RID: 10642
		public static readonly LegacySoundStyle NPCHit10 = new LegacySoundStyle(3, 10, SoundType.Sound, 0);

		// Token: 0x04002993 RID: 10643
		public static readonly LegacySoundStyle NPCHit11 = new LegacySoundStyle(3, 11, SoundType.Sound, 0);

		// Token: 0x04002994 RID: 10644
		public static readonly LegacySoundStyle NPCHit12 = new LegacySoundStyle(3, 12, SoundType.Sound, 0);

		// Token: 0x04002995 RID: 10645
		public static readonly LegacySoundStyle NPCHit13 = new LegacySoundStyle(3, 13, SoundType.Sound, 0);

		// Token: 0x04002996 RID: 10646
		public static readonly LegacySoundStyle NPCHit14 = new LegacySoundStyle(3, 14, SoundType.Sound, 0);

		// Token: 0x04002997 RID: 10647
		public static readonly LegacySoundStyle NPCHit15 = new LegacySoundStyle(3, 15, SoundType.Sound, 0);

		// Token: 0x04002998 RID: 10648
		public static readonly LegacySoundStyle NPCHit16 = new LegacySoundStyle(3, 16, SoundType.Sound, 0);

		// Token: 0x04002999 RID: 10649
		public static readonly LegacySoundStyle NPCHit17 = new LegacySoundStyle(3, 17, SoundType.Sound, 0);

		// Token: 0x0400299A RID: 10650
		public static readonly LegacySoundStyle NPCHit18 = new LegacySoundStyle(3, 18, SoundType.Sound, 0);

		// Token: 0x0400299B RID: 10651
		public static readonly LegacySoundStyle NPCHit19 = new LegacySoundStyle(3, 19, SoundType.Sound, 0);

		// Token: 0x0400299C RID: 10652
		public static readonly LegacySoundStyle NPCHit20 = new LegacySoundStyle(3, 20, SoundType.Sound, 0);

		// Token: 0x0400299D RID: 10653
		public static readonly LegacySoundStyle NPCHit21 = new LegacySoundStyle(3, 21, SoundType.Sound, 0);

		// Token: 0x0400299E RID: 10654
		public static readonly LegacySoundStyle NPCHit22 = new LegacySoundStyle(3, 22, SoundType.Sound, 0);

		// Token: 0x0400299F RID: 10655
		public static readonly LegacySoundStyle NPCHit23 = new LegacySoundStyle(3, 23, SoundType.Sound, 0);

		// Token: 0x040029A0 RID: 10656
		public static readonly LegacySoundStyle NPCHit24 = new LegacySoundStyle(3, 24, SoundType.Sound, 0);

		// Token: 0x040029A1 RID: 10657
		public static readonly LegacySoundStyle NPCHit25 = new LegacySoundStyle(3, 25, SoundType.Sound, 0);

		// Token: 0x040029A2 RID: 10658
		public static readonly LegacySoundStyle NPCHit26 = new LegacySoundStyle(3, 26, SoundType.Sound, 0);

		// Token: 0x040029A3 RID: 10659
		public static readonly LegacySoundStyle NPCHit27 = new LegacySoundStyle(3, 27, SoundType.Sound, 0);

		// Token: 0x040029A4 RID: 10660
		public static readonly LegacySoundStyle NPCHit28 = new LegacySoundStyle(3, 28, SoundType.Sound, 0);

		// Token: 0x040029A5 RID: 10661
		public static readonly LegacySoundStyle NPCHit29 = new LegacySoundStyle(3, 29, SoundType.Sound, 0);

		// Token: 0x040029A6 RID: 10662
		public static readonly LegacySoundStyle NPCHit30 = new LegacySoundStyle(3, 30, SoundType.Sound, 0);

		// Token: 0x040029A7 RID: 10663
		public static readonly LegacySoundStyle NPCHit31 = new LegacySoundStyle(3, 31, SoundType.Sound, 0);

		// Token: 0x040029A8 RID: 10664
		public static readonly LegacySoundStyle NPCHit32 = new LegacySoundStyle(3, 32, SoundType.Sound, 0);

		// Token: 0x040029A9 RID: 10665
		public static readonly LegacySoundStyle NPCHit33 = new LegacySoundStyle(3, 33, SoundType.Sound, 0);

		// Token: 0x040029AA RID: 10666
		public static readonly LegacySoundStyle NPCHit34 = new LegacySoundStyle(3, 34, SoundType.Sound, 0);

		// Token: 0x040029AB RID: 10667
		public static readonly LegacySoundStyle NPCHit35 = new LegacySoundStyle(3, 35, SoundType.Sound, 0);

		// Token: 0x040029AC RID: 10668
		public static readonly LegacySoundStyle NPCHit36 = new LegacySoundStyle(3, 36, SoundType.Sound, 0);

		// Token: 0x040029AD RID: 10669
		public static readonly LegacySoundStyle NPCHit37 = new LegacySoundStyle(3, 37, SoundType.Sound, 0);

		// Token: 0x040029AE RID: 10670
		public static readonly LegacySoundStyle NPCHit38 = new LegacySoundStyle(3, 38, SoundType.Sound, 0);

		// Token: 0x040029AF RID: 10671
		public static readonly LegacySoundStyle NPCHit39 = new LegacySoundStyle(3, 39, SoundType.Sound, 0);

		// Token: 0x040029B0 RID: 10672
		public static readonly LegacySoundStyle NPCHit40 = new LegacySoundStyle(3, 40, SoundType.Sound, 0);

		// Token: 0x040029B1 RID: 10673
		public static readonly LegacySoundStyle NPCHit41 = new LegacySoundStyle(3, 41, SoundType.Sound, 0);

		// Token: 0x040029B2 RID: 10674
		public static readonly LegacySoundStyle NPCHit42 = new LegacySoundStyle(3, 42, SoundType.Sound, 0);

		// Token: 0x040029B3 RID: 10675
		public static readonly LegacySoundStyle NPCHit43 = new LegacySoundStyle(3, 43, SoundType.Sound, 0);

		// Token: 0x040029B4 RID: 10676
		public static readonly LegacySoundStyle NPCHit44 = new LegacySoundStyle(3, 44, SoundType.Sound, 0);

		// Token: 0x040029B5 RID: 10677
		public static readonly LegacySoundStyle NPCHit45 = new LegacySoundStyle(3, 45, SoundType.Sound, 0);

		// Token: 0x040029B6 RID: 10678
		public static readonly LegacySoundStyle NPCHit46 = new LegacySoundStyle(3, 46, SoundType.Sound, 0);

		// Token: 0x040029B7 RID: 10679
		public static readonly LegacySoundStyle NPCHit47 = new LegacySoundStyle(3, 47, SoundType.Sound, 0);

		// Token: 0x040029B8 RID: 10680
		public static readonly LegacySoundStyle NPCHit48 = new LegacySoundStyle(3, 48, SoundType.Sound, 0);

		// Token: 0x040029B9 RID: 10681
		public static readonly LegacySoundStyle NPCHit49 = new LegacySoundStyle(3, 49, SoundType.Sound, 0);

		// Token: 0x040029BA RID: 10682
		public static readonly LegacySoundStyle NPCHit50 = new LegacySoundStyle(3, 50, SoundType.Sound, 0);

		// Token: 0x040029BB RID: 10683
		public static readonly LegacySoundStyle NPCHit51 = new LegacySoundStyle(3, 51, SoundType.Sound, 0);

		// Token: 0x040029BC RID: 10684
		public static readonly LegacySoundStyle NPCHit52 = new LegacySoundStyle(3, 52, SoundType.Sound, 0);

		// Token: 0x040029BD RID: 10685
		public static readonly LegacySoundStyle NPCHit53 = new LegacySoundStyle(3, 53, SoundType.Sound, 0);

		// Token: 0x040029BE RID: 10686
		public static readonly LegacySoundStyle NPCHit54 = new LegacySoundStyle(3, 54, SoundType.Sound, 0);

		// Token: 0x040029BF RID: 10687
		public static readonly LegacySoundStyle NPCHit55 = new LegacySoundStyle(3, 55, SoundType.Sound, 0);

		// Token: 0x040029C0 RID: 10688
		public static readonly LegacySoundStyle NPCHit56 = new LegacySoundStyle(3, 56, SoundType.Sound, 0);

		// Token: 0x040029C1 RID: 10689
		public static readonly LegacySoundStyle NPCHit57 = new LegacySoundStyle(3, 57, SoundType.Sound, 0);

		// Token: 0x040029C2 RID: 10690
		public static readonly LegacySoundStyle NPCHit58 = new LegacySoundStyle(3, 58, SoundType.Sound, 0);

		// Token: 0x040029C3 RID: 10691
		public static readonly LegacySoundStyle NPCDeath1 = new LegacySoundStyle(4, 1, SoundType.Sound, 0);

		// Token: 0x040029C4 RID: 10692
		public static readonly LegacySoundStyle NPCDeath2 = new LegacySoundStyle(4, 2, SoundType.Sound, 0);

		// Token: 0x040029C5 RID: 10693
		public static readonly LegacySoundStyle NPCDeath3 = new LegacySoundStyle(4, 3, SoundType.Sound, 0);

		// Token: 0x040029C6 RID: 10694
		public static readonly LegacySoundStyle NPCDeath4 = new LegacySoundStyle(4, 4, SoundType.Sound, 0);

		// Token: 0x040029C7 RID: 10695
		public static readonly LegacySoundStyle NPCDeath5 = new LegacySoundStyle(4, 5, SoundType.Sound, 0);

		// Token: 0x040029C8 RID: 10696
		public static readonly LegacySoundStyle NPCDeath6 = new LegacySoundStyle(4, 6, SoundType.Sound, 0);

		// Token: 0x040029C9 RID: 10697
		public static readonly LegacySoundStyle NPCDeath7 = new LegacySoundStyle(4, 7, SoundType.Sound, 0);

		// Token: 0x040029CA RID: 10698
		public static readonly LegacySoundStyle NPCDeath8 = new LegacySoundStyle(4, 8, SoundType.Sound, 0);

		// Token: 0x040029CB RID: 10699
		public static readonly LegacySoundStyle NPCDeath9 = new LegacySoundStyle(4, 9, SoundType.Sound, 0);

		// Token: 0x040029CC RID: 10700
		public static readonly LegacySoundStyle NPCDeath10 = new LegacySoundStyle(4, 10, SoundType.Sound, 0);

		// Token: 0x040029CD RID: 10701
		public static readonly LegacySoundStyle NPCDeath11 = new LegacySoundStyle(4, 11, SoundType.Sound, 0);

		// Token: 0x040029CE RID: 10702
		public static readonly LegacySoundStyle NPCDeath12 = new LegacySoundStyle(4, 12, SoundType.Sound, 0);

		// Token: 0x040029CF RID: 10703
		public static readonly LegacySoundStyle NPCDeath13 = new LegacySoundStyle(4, 13, SoundType.Sound, 0);

		// Token: 0x040029D0 RID: 10704
		public static readonly LegacySoundStyle NPCDeath14 = new LegacySoundStyle(4, 14, SoundType.Sound, 0);

		// Token: 0x040029D1 RID: 10705
		public static readonly LegacySoundStyle NPCDeath15 = new LegacySoundStyle(4, 15, SoundType.Sound, 0);

		// Token: 0x040029D2 RID: 10706
		public static readonly LegacySoundStyle NPCDeath16 = new LegacySoundStyle(4, 16, SoundType.Sound, 0);

		// Token: 0x040029D3 RID: 10707
		public static readonly LegacySoundStyle NPCDeath17 = new LegacySoundStyle(4, 17, SoundType.Sound, 0);

		// Token: 0x040029D4 RID: 10708
		public static readonly LegacySoundStyle NPCDeath18 = new LegacySoundStyle(4, 18, SoundType.Sound, 0);

		// Token: 0x040029D5 RID: 10709
		public static readonly LegacySoundStyle NPCDeath19 = new LegacySoundStyle(4, 19, SoundType.Sound, 0);

		// Token: 0x040029D6 RID: 10710
		public static readonly LegacySoundStyle NPCDeath20 = new LegacySoundStyle(4, 20, SoundType.Sound, 0);

		// Token: 0x040029D7 RID: 10711
		public static readonly LegacySoundStyle NPCDeath21 = new LegacySoundStyle(4, 21, SoundType.Sound, 0);

		// Token: 0x040029D8 RID: 10712
		public static readonly LegacySoundStyle NPCDeath22 = new LegacySoundStyle(4, 22, SoundType.Sound, 0);

		// Token: 0x040029D9 RID: 10713
		public static readonly LegacySoundStyle NPCDeath23 = new LegacySoundStyle(4, 23, SoundType.Sound, 0);

		// Token: 0x040029DA RID: 10714
		public static readonly LegacySoundStyle NPCDeath24 = new LegacySoundStyle(4, 24, SoundType.Sound, 0);

		// Token: 0x040029DB RID: 10715
		public static readonly LegacySoundStyle NPCDeath25 = new LegacySoundStyle(4, 25, SoundType.Sound, 0);

		// Token: 0x040029DC RID: 10716
		public static readonly LegacySoundStyle NPCDeath26 = new LegacySoundStyle(4, 26, SoundType.Sound, 0);

		// Token: 0x040029DD RID: 10717
		public static readonly LegacySoundStyle NPCDeath27 = new LegacySoundStyle(4, 27, SoundType.Sound, 0);

		// Token: 0x040029DE RID: 10718
		public static readonly LegacySoundStyle NPCDeath28 = new LegacySoundStyle(4, 28, SoundType.Sound, 0);

		// Token: 0x040029DF RID: 10719
		public static readonly LegacySoundStyle NPCDeath29 = new LegacySoundStyle(4, 29, SoundType.Sound, 0);

		// Token: 0x040029E0 RID: 10720
		public static readonly LegacySoundStyle NPCDeath30 = new LegacySoundStyle(4, 30, SoundType.Sound, 0);

		// Token: 0x040029E1 RID: 10721
		public static readonly LegacySoundStyle NPCDeath31 = new LegacySoundStyle(4, 31, SoundType.Sound, 0);

		// Token: 0x040029E2 RID: 10722
		public static readonly LegacySoundStyle NPCDeath32 = new LegacySoundStyle(4, 32, SoundType.Sound, 0);

		// Token: 0x040029E3 RID: 10723
		public static readonly LegacySoundStyle NPCDeath33 = new LegacySoundStyle(4, 33, SoundType.Sound, 0);

		// Token: 0x040029E4 RID: 10724
		public static readonly LegacySoundStyle NPCDeath34 = new LegacySoundStyle(4, 34, SoundType.Sound, 0);

		// Token: 0x040029E5 RID: 10725
		public static readonly LegacySoundStyle NPCDeath35 = new LegacySoundStyle(4, 35, SoundType.Sound, 0);

		// Token: 0x040029E6 RID: 10726
		public static readonly LegacySoundStyle NPCDeath36 = new LegacySoundStyle(4, 36, SoundType.Sound, 0);

		// Token: 0x040029E7 RID: 10727
		public static readonly LegacySoundStyle NPCDeath37 = new LegacySoundStyle(4, 37, SoundType.Sound, 0);

		// Token: 0x040029E8 RID: 10728
		public static readonly LegacySoundStyle NPCDeath38 = new LegacySoundStyle(4, 38, SoundType.Sound, 0);

		// Token: 0x040029E9 RID: 10729
		public static readonly LegacySoundStyle NPCDeath39 = new LegacySoundStyle(4, 39, SoundType.Sound, 0);

		// Token: 0x040029EA RID: 10730
		public static readonly LegacySoundStyle NPCDeath40 = new LegacySoundStyle(4, 40, SoundType.Sound, 0);

		// Token: 0x040029EB RID: 10731
		public static readonly LegacySoundStyle NPCDeath41 = new LegacySoundStyle(4, 41, SoundType.Sound, 0);

		// Token: 0x040029EC RID: 10732
		public static readonly LegacySoundStyle NPCDeath42 = new LegacySoundStyle(4, 42, SoundType.Sound, 0);

		// Token: 0x040029ED RID: 10733
		public static readonly LegacySoundStyle NPCDeath43 = new LegacySoundStyle(4, 43, SoundType.Sound, 0);

		// Token: 0x040029EE RID: 10734
		public static readonly LegacySoundStyle NPCDeath44 = new LegacySoundStyle(4, 44, SoundType.Sound, 0);

		// Token: 0x040029EF RID: 10735
		public static readonly LegacySoundStyle NPCDeath45 = new LegacySoundStyle(4, 45, SoundType.Sound, 0);

		// Token: 0x040029F0 RID: 10736
		public static readonly LegacySoundStyle NPCDeath46 = new LegacySoundStyle(4, 46, SoundType.Sound, 0);

		// Token: 0x040029F1 RID: 10737
		public static readonly LegacySoundStyle NPCDeath47 = new LegacySoundStyle(4, 47, SoundType.Sound, 0);

		// Token: 0x040029F2 RID: 10738
		public static readonly LegacySoundStyle NPCDeath48 = new LegacySoundStyle(4, 48, SoundType.Sound, 0);

		// Token: 0x040029F3 RID: 10739
		public static readonly LegacySoundStyle NPCDeath49 = new LegacySoundStyle(4, 49, SoundType.Sound, 0);

		// Token: 0x040029F4 RID: 10740
		public static readonly LegacySoundStyle NPCDeath50 = new LegacySoundStyle(4, 50, SoundType.Sound, 0);

		// Token: 0x040029F5 RID: 10741
		public static readonly LegacySoundStyle NPCDeath51 = new LegacySoundStyle(4, 51, SoundType.Sound, 0);

		// Token: 0x040029F6 RID: 10742
		public static readonly LegacySoundStyle NPCDeath52 = new LegacySoundStyle(4, 52, SoundType.Sound, 0);

		// Token: 0x040029F7 RID: 10743
		public static readonly LegacySoundStyle NPCDeath53 = new LegacySoundStyle(4, 53, SoundType.Sound, 0);

		// Token: 0x040029F8 RID: 10744
		public static readonly LegacySoundStyle NPCDeath54 = new LegacySoundStyle(4, 54, SoundType.Sound, 0);

		// Token: 0x040029F9 RID: 10745
		public static readonly LegacySoundStyle NPCDeath55 = new LegacySoundStyle(4, 55, SoundType.Sound, 0);

		// Token: 0x040029FA RID: 10746
		public static readonly LegacySoundStyle NPCDeath56 = new LegacySoundStyle(4, 56, SoundType.Sound, 0);

		// Token: 0x040029FB RID: 10747
		public static readonly LegacySoundStyle NPCDeath57 = new LegacySoundStyle(4, 57, SoundType.Sound, 0);

		// Token: 0x040029FC RID: 10748
		public static readonly LegacySoundStyle NPCDeath58 = new LegacySoundStyle(4, 58, SoundType.Sound, 0);

		// Token: 0x040029FD RID: 10749
		public static readonly LegacySoundStyle NPCDeath59 = new LegacySoundStyle(4, 59, SoundType.Sound, 0);

		// Token: 0x040029FE RID: 10750
		public static readonly LegacySoundStyle NPCDeath60 = new LegacySoundStyle(4, 60, SoundType.Sound, 0);

		// Token: 0x040029FF RID: 10751
		public static readonly LegacySoundStyle NPCDeath61 = new LegacySoundStyle(4, 61, SoundType.Sound, 0);

		// Token: 0x04002A00 RID: 10752
		public static readonly LegacySoundStyle NPCDeath62 = new LegacySoundStyle(4, 62, SoundType.Sound, 0);

		// Token: 0x04002A01 RID: 10753
		public static readonly LegacySoundStyle NPCDeath63 = new LegacySoundStyle(4, 63, SoundType.Sound, 0);

		// Token: 0x04002A02 RID: 10754
		public static readonly LegacySoundStyle NPCDeath64 = new LegacySoundStyle(4, 64, SoundType.Sound, 0);

		// Token: 0x04002A03 RID: 10755
		public static readonly LegacySoundStyle NPCDeath65 = new LegacySoundStyle(4, 65, SoundType.Sound, 0);

		// Token: 0x04002A04 RID: 10756
		public static readonly LegacySoundStyle NPCDeath66 = new LegacySoundStyle(4, 66, SoundType.Sound, 0);

		// Token: 0x04002A05 RID: 10757
		public static readonly LegacySoundStyle NPCDeath67 = new LegacySoundStyle(4, 67, SoundType.Sound, 0);

		// Token: 0x04002A06 RID: 10758
		public static readonly LegacySoundStyle NPCDeath68 = new LegacySoundStyle(4, 68, SoundType.Sound, 0);

		// Token: 0x04002A07 RID: 10759
		public static short NPCDeathCount = 69;

		// Token: 0x04002A08 RID: 10760
		public static readonly LegacySoundStyle Item1 = new LegacySoundStyle(2, 1, SoundType.Sound, 0);

		// Token: 0x04002A09 RID: 10761
		public static readonly LegacySoundStyle Item2 = new LegacySoundStyle(2, 2, SoundType.Sound, 0);

		// Token: 0x04002A0A RID: 10762
		public static readonly LegacySoundStyle Item3 = new LegacySoundStyle(2, 3, SoundType.Sound, 0);

		// Token: 0x04002A0B RID: 10763
		public static readonly LegacySoundStyle Item4 = new LegacySoundStyle(2, 4, SoundType.Sound, 0);

		// Token: 0x04002A0C RID: 10764
		public static readonly LegacySoundStyle Item5 = new LegacySoundStyle(2, 5, SoundType.Sound, 0);

		// Token: 0x04002A0D RID: 10765
		public static readonly LegacySoundStyle Item6 = new LegacySoundStyle(2, 6, SoundType.Sound, 0);

		// Token: 0x04002A0E RID: 10766
		public static readonly LegacySoundStyle Item7 = new LegacySoundStyle(2, 7, SoundType.Sound, 0);

		// Token: 0x04002A0F RID: 10767
		public static readonly LegacySoundStyle Item8 = new LegacySoundStyle(2, 8, SoundType.Sound, 0);

		// Token: 0x04002A10 RID: 10768
		public static readonly LegacySoundStyle Item9 = new LegacySoundStyle(2, 9, SoundType.Sound, 0);

		// Token: 0x04002A11 RID: 10769
		public static readonly LegacySoundStyle Item10 = new LegacySoundStyle(2, 10, SoundType.Sound, 0);

		// Token: 0x04002A12 RID: 10770
		public static readonly LegacySoundStyle Item11 = new LegacySoundStyle(2, 11, SoundType.Sound, 0);

		// Token: 0x04002A13 RID: 10771
		public static readonly LegacySoundStyle Item12 = new LegacySoundStyle(2, 12, SoundType.Sound, 0);

		// Token: 0x04002A14 RID: 10772
		public static readonly LegacySoundStyle Item13 = new LegacySoundStyle(2, 13, SoundType.Sound, 0);

		// Token: 0x04002A15 RID: 10773
		public static readonly LegacySoundStyle Item14 = new LegacySoundStyle(2, 14, SoundType.Sound, 0);

		// Token: 0x04002A16 RID: 10774
		public static readonly LegacySoundStyle Item15 = new LegacySoundStyle(2, 15, SoundType.Sound, 0);

		// Token: 0x04002A17 RID: 10775
		public static readonly LegacySoundStyle Item16 = new LegacySoundStyle(2, 16, SoundType.Sound, 0);

		// Token: 0x04002A18 RID: 10776
		public static readonly LegacySoundStyle Item17 = new LegacySoundStyle(2, 17, SoundType.Sound, 0);

		// Token: 0x04002A19 RID: 10777
		public static readonly LegacySoundStyle Item18 = new LegacySoundStyle(2, 18, SoundType.Sound, 0);

		// Token: 0x04002A1A RID: 10778
		public static readonly LegacySoundStyle Item19 = new LegacySoundStyle(2, 19, SoundType.Sound, 0);

		// Token: 0x04002A1B RID: 10779
		public static readonly LegacySoundStyle Item20 = new LegacySoundStyle(2, 20, SoundType.Sound, 0);

		// Token: 0x04002A1C RID: 10780
		public static readonly LegacySoundStyle Item21 = new LegacySoundStyle(2, 21, SoundType.Sound, 0);

		// Token: 0x04002A1D RID: 10781
		public static readonly LegacySoundStyle Item22 = new LegacySoundStyle(2, 22, SoundType.Sound, 0);

		// Token: 0x04002A1E RID: 10782
		public static readonly LegacySoundStyle Item23 = new LegacySoundStyle(2, 23, SoundType.Sound, 0);

		// Token: 0x04002A1F RID: 10783
		public static readonly LegacySoundStyle Item24 = new LegacySoundStyle(2, 24, SoundType.Sound, 0);

		// Token: 0x04002A20 RID: 10784
		public static readonly LegacySoundStyle Item25 = new LegacySoundStyle(2, 25, SoundType.Sound, 0);

		// Token: 0x04002A21 RID: 10785
		public static readonly LegacySoundStyle Item26 = new LegacySoundStyle(2, 26, SoundType.Sound, 0);

		// Token: 0x04002A22 RID: 10786
		public static readonly LegacySoundStyle Item27 = new LegacySoundStyle(2, 27, SoundType.Sound, 0);

		// Token: 0x04002A23 RID: 10787
		public static readonly LegacySoundStyle Item28 = new LegacySoundStyle(2, 28, SoundType.Sound, 0);

		// Token: 0x04002A24 RID: 10788
		public static readonly LegacySoundStyle Item29 = new LegacySoundStyle(2, 29, SoundType.Sound, 0);

		// Token: 0x04002A25 RID: 10789
		public static readonly LegacySoundStyle Item30 = new LegacySoundStyle(2, 30, SoundType.Sound, 0);

		// Token: 0x04002A26 RID: 10790
		public static readonly LegacySoundStyle Item31 = new LegacySoundStyle(2, 31, SoundType.Sound, 0);

		// Token: 0x04002A27 RID: 10791
		public static readonly LegacySoundStyle Item32 = new LegacySoundStyle(2, 32, SoundType.Sound, 0);

		// Token: 0x04002A28 RID: 10792
		public static readonly LegacySoundStyle Item33 = new LegacySoundStyle(2, 33, SoundType.Sound, 0);

		// Token: 0x04002A29 RID: 10793
		public static readonly LegacySoundStyle Item34 = new LegacySoundStyle(2, 34, SoundType.Sound, 0);

		// Token: 0x04002A2A RID: 10794
		public static readonly LegacySoundStyle Item35 = new LegacySoundStyle(2, 35, SoundType.Sound, 0);

		// Token: 0x04002A2B RID: 10795
		public static readonly LegacySoundStyle Item36 = new LegacySoundStyle(2, 36, SoundType.Sound, 0);

		// Token: 0x04002A2C RID: 10796
		public static readonly LegacySoundStyle Item37 = new LegacySoundStyle(2, 37, SoundType.Sound, 0);

		// Token: 0x04002A2D RID: 10797
		public static readonly LegacySoundStyle Item38 = new LegacySoundStyle(2, 38, SoundType.Sound, 0);

		// Token: 0x04002A2E RID: 10798
		public static readonly LegacySoundStyle Item39 = new LegacySoundStyle(2, 39, SoundType.Sound, 0);

		// Token: 0x04002A2F RID: 10799
		public static readonly LegacySoundStyle Item40 = new LegacySoundStyle(2, 40, SoundType.Sound, 0);

		// Token: 0x04002A30 RID: 10800
		public static readonly LegacySoundStyle Item41 = new LegacySoundStyle(2, 41, SoundType.Sound, 0);

		// Token: 0x04002A31 RID: 10801
		public static readonly LegacySoundStyle Item42 = new LegacySoundStyle(2, 42, SoundType.Sound, 0);

		// Token: 0x04002A32 RID: 10802
		public static readonly LegacySoundStyle Item43 = new LegacySoundStyle(2, 43, SoundType.Sound, 0);

		// Token: 0x04002A33 RID: 10803
		public static readonly LegacySoundStyle Item44 = new LegacySoundStyle(2, 44, SoundType.Sound, 0);

		// Token: 0x04002A34 RID: 10804
		public static readonly LegacySoundStyle Item45 = new LegacySoundStyle(2, 45, SoundType.Sound, 0);

		// Token: 0x04002A35 RID: 10805
		public static readonly LegacySoundStyle Item46 = new LegacySoundStyle(2, 46, SoundType.Sound, 0);

		// Token: 0x04002A36 RID: 10806
		public static readonly LegacySoundStyle Item47 = new LegacySoundStyle(2, 47, SoundType.Sound, 0);

		// Token: 0x04002A37 RID: 10807
		public static readonly LegacySoundStyle Item48 = new LegacySoundStyle(2, 48, SoundType.Sound, 0);

		// Token: 0x04002A38 RID: 10808
		public static readonly LegacySoundStyle Item49 = new LegacySoundStyle(2, 49, SoundType.Sound, 0);

		// Token: 0x04002A39 RID: 10809
		public static readonly LegacySoundStyle Item50 = new LegacySoundStyle(2, 50, SoundType.Sound, 0);

		// Token: 0x04002A3A RID: 10810
		public static readonly LegacySoundStyle Item51 = new LegacySoundStyle(2, 51, SoundType.Sound, 0);

		// Token: 0x04002A3B RID: 10811
		public static readonly LegacySoundStyle Item52 = new LegacySoundStyle(2, 52, SoundType.Sound, 0);

		// Token: 0x04002A3C RID: 10812
		public static readonly LegacySoundStyle Item53 = new LegacySoundStyle(2, 53, SoundType.Sound, 0);

		// Token: 0x04002A3D RID: 10813
		public static readonly LegacySoundStyle Item54 = new LegacySoundStyle(2, 54, SoundType.Sound, 0);

		// Token: 0x04002A3E RID: 10814
		public static readonly LegacySoundStyle Item55 = new LegacySoundStyle(2, 55, SoundType.Sound, 0);

		// Token: 0x04002A3F RID: 10815
		public static readonly LegacySoundStyle Item56 = new LegacySoundStyle(2, 56, SoundType.Sound, 0);

		// Token: 0x04002A40 RID: 10816
		public static readonly LegacySoundStyle Item57 = new LegacySoundStyle(2, 57, SoundType.Sound, 0);

		// Token: 0x04002A41 RID: 10817
		public static readonly LegacySoundStyle Item58 = new LegacySoundStyle(2, 58, SoundType.Sound, 0);

		// Token: 0x04002A42 RID: 10818
		public static readonly LegacySoundStyle Item59 = new LegacySoundStyle(2, 59, SoundType.Sound, 0);

		// Token: 0x04002A43 RID: 10819
		public static readonly LegacySoundStyle Item60 = new LegacySoundStyle(2, 60, SoundType.Sound, 0);

		// Token: 0x04002A44 RID: 10820
		public static readonly LegacySoundStyle Item61 = new LegacySoundStyle(2, 61, SoundType.Sound, 0);

		// Token: 0x04002A45 RID: 10821
		public static readonly LegacySoundStyle Item62 = new LegacySoundStyle(2, 62, SoundType.Sound, 0);

		// Token: 0x04002A46 RID: 10822
		public static readonly LegacySoundStyle Item63 = new LegacySoundStyle(2, 63, SoundType.Sound, 0);

		// Token: 0x04002A47 RID: 10823
		public static readonly LegacySoundStyle Item64 = new LegacySoundStyle(2, 64, SoundType.Sound, 0);

		// Token: 0x04002A48 RID: 10824
		public static readonly LegacySoundStyle Item65 = new LegacySoundStyle(2, 65, SoundType.Sound, 0);

		// Token: 0x04002A49 RID: 10825
		public static readonly LegacySoundStyle Item66 = new LegacySoundStyle(2, 66, SoundType.Sound, 0);

		// Token: 0x04002A4A RID: 10826
		public static readonly LegacySoundStyle Item67 = new LegacySoundStyle(2, 67, SoundType.Sound, 0);

		// Token: 0x04002A4B RID: 10827
		public static readonly LegacySoundStyle Item68 = new LegacySoundStyle(2, 68, SoundType.Sound, 0);

		// Token: 0x04002A4C RID: 10828
		public static readonly LegacySoundStyle Item69 = new LegacySoundStyle(2, 69, SoundType.Sound, 0);

		// Token: 0x04002A4D RID: 10829
		public static readonly LegacySoundStyle Item70 = new LegacySoundStyle(2, 70, SoundType.Sound, 0);

		// Token: 0x04002A4E RID: 10830
		public static readonly LegacySoundStyle Item71 = new LegacySoundStyle(2, 71, SoundType.Sound, 0);

		// Token: 0x04002A4F RID: 10831
		public static readonly LegacySoundStyle Item72 = new LegacySoundStyle(2, 72, SoundType.Sound, 0);

		// Token: 0x04002A50 RID: 10832
		public static readonly LegacySoundStyle Item73 = new LegacySoundStyle(2, 73, SoundType.Sound, 0);

		// Token: 0x04002A51 RID: 10833
		public static readonly LegacySoundStyle Item74 = new LegacySoundStyle(2, 74, SoundType.Sound, 0);

		// Token: 0x04002A52 RID: 10834
		public static readonly LegacySoundStyle Item75 = new LegacySoundStyle(2, 75, SoundType.Sound, 0);

		// Token: 0x04002A53 RID: 10835
		public static readonly LegacySoundStyle Item76 = new LegacySoundStyle(2, 76, SoundType.Sound, 0);

		// Token: 0x04002A54 RID: 10836
		public static readonly LegacySoundStyle Item77 = new LegacySoundStyle(2, 77, SoundType.Sound, 0);

		// Token: 0x04002A55 RID: 10837
		public static readonly LegacySoundStyle Item78 = new LegacySoundStyle(2, 78, SoundType.Sound, 0);

		// Token: 0x04002A56 RID: 10838
		public static readonly LegacySoundStyle Item79 = new LegacySoundStyle(2, 79, SoundType.Sound, 0);

		// Token: 0x04002A57 RID: 10839
		public static readonly LegacySoundStyle Item80 = new LegacySoundStyle(2, 80, SoundType.Sound, 0);

		// Token: 0x04002A58 RID: 10840
		public static readonly LegacySoundStyle Item81 = new LegacySoundStyle(2, 81, SoundType.Sound, 0);

		// Token: 0x04002A59 RID: 10841
		public static readonly LegacySoundStyle Item82 = new LegacySoundStyle(2, 82, SoundType.Sound, 0);

		// Token: 0x04002A5A RID: 10842
		public static readonly LegacySoundStyle Item83 = new LegacySoundStyle(2, 83, SoundType.Sound, 0);

		// Token: 0x04002A5B RID: 10843
		public static readonly LegacySoundStyle Item84 = new LegacySoundStyle(2, 84, SoundType.Sound, 0);

		// Token: 0x04002A5C RID: 10844
		public static readonly LegacySoundStyle Item85 = new LegacySoundStyle(2, 85, SoundType.Sound, 0);

		// Token: 0x04002A5D RID: 10845
		public static readonly LegacySoundStyle Item86 = new LegacySoundStyle(2, 86, SoundType.Sound, 0);

		// Token: 0x04002A5E RID: 10846
		public static readonly LegacySoundStyle Item87 = new LegacySoundStyle(2, 87, SoundType.Sound, 0);

		// Token: 0x04002A5F RID: 10847
		public static readonly LegacySoundStyle Item88 = new LegacySoundStyle(2, 88, SoundType.Sound, 0);

		// Token: 0x04002A60 RID: 10848
		public static readonly LegacySoundStyle Item89 = new LegacySoundStyle(2, 89, SoundType.Sound, 0);

		// Token: 0x04002A61 RID: 10849
		public static readonly LegacySoundStyle Item90 = new LegacySoundStyle(2, 90, SoundType.Sound, 0);

		// Token: 0x04002A62 RID: 10850
		public static readonly LegacySoundStyle Item91 = new LegacySoundStyle(2, 91, SoundType.Sound, 0);

		// Token: 0x04002A63 RID: 10851
		public static readonly LegacySoundStyle Item92 = new LegacySoundStyle(2, 92, SoundType.Sound, 0);

		// Token: 0x04002A64 RID: 10852
		public static readonly LegacySoundStyle Item93 = new LegacySoundStyle(2, 93, SoundType.Sound, 0);

		// Token: 0x04002A65 RID: 10853
		public static readonly LegacySoundStyle Item94 = new LegacySoundStyle(2, 94, SoundType.Sound, 0);

		// Token: 0x04002A66 RID: 10854
		public static readonly LegacySoundStyle Item95 = new LegacySoundStyle(2, 95, SoundType.Sound, 0);

		// Token: 0x04002A67 RID: 10855
		public static readonly LegacySoundStyle Item96 = new LegacySoundStyle(2, 96, SoundType.Sound, 0);

		// Token: 0x04002A68 RID: 10856
		public static readonly LegacySoundStyle Item97 = new LegacySoundStyle(2, 97, SoundType.Sound, 0);

		// Token: 0x04002A69 RID: 10857
		public static readonly LegacySoundStyle Item98 = new LegacySoundStyle(2, 98, SoundType.Sound, 0);

		// Token: 0x04002A6A RID: 10858
		public static readonly LegacySoundStyle Item99 = new LegacySoundStyle(2, 99, SoundType.Sound, 0);

		// Token: 0x04002A6B RID: 10859
		public static readonly LegacySoundStyle Item100 = new LegacySoundStyle(2, 100, SoundType.Sound, 0);

		// Token: 0x04002A6C RID: 10860
		public static readonly LegacySoundStyle Item101 = new LegacySoundStyle(2, 101, SoundType.Sound, 0);

		// Token: 0x04002A6D RID: 10861
		public static readonly LegacySoundStyle Item102 = new LegacySoundStyle(2, 102, SoundType.Sound, 0);

		// Token: 0x04002A6E RID: 10862
		public static readonly LegacySoundStyle Item103 = new LegacySoundStyle(2, 103, SoundType.Sound, 0);

		// Token: 0x04002A6F RID: 10863
		public static readonly LegacySoundStyle Item104 = new LegacySoundStyle(2, 104, SoundType.Sound, 0);

		// Token: 0x04002A70 RID: 10864
		public static readonly LegacySoundStyle Item105 = new LegacySoundStyle(2, 105, SoundType.Sound, 0);

		// Token: 0x04002A71 RID: 10865
		public static readonly LegacySoundStyle Item106 = new LegacySoundStyle(2, 106, SoundType.Sound, 0);

		// Token: 0x04002A72 RID: 10866
		public static readonly LegacySoundStyle Item107 = new LegacySoundStyle(2, 107, SoundType.Sound, 0);

		// Token: 0x04002A73 RID: 10867
		public static readonly LegacySoundStyle Item108 = new LegacySoundStyle(2, 108, SoundType.Sound, 0);

		// Token: 0x04002A74 RID: 10868
		public static readonly LegacySoundStyle Item109 = new LegacySoundStyle(2, 109, SoundType.Sound, 0);

		// Token: 0x04002A75 RID: 10869
		public static readonly LegacySoundStyle Item110 = new LegacySoundStyle(2, 110, SoundType.Sound, 0);

		// Token: 0x04002A76 RID: 10870
		public static readonly LegacySoundStyle Item111 = new LegacySoundStyle(2, 111, SoundType.Sound, 0);

		// Token: 0x04002A77 RID: 10871
		public static readonly LegacySoundStyle Item112 = new LegacySoundStyle(2, 112, SoundType.Sound, 0);

		// Token: 0x04002A78 RID: 10872
		public static readonly LegacySoundStyle Item113 = new LegacySoundStyle(2, 113, SoundType.Sound, 0);

		// Token: 0x04002A79 RID: 10873
		public static readonly LegacySoundStyle Item113_Quiet = new LegacySoundStyle(2, 113, SoundType.Sound, 0).WithVolumePerceived(0.6666667f);

		// Token: 0x04002A7A RID: 10874
		public static readonly LegacySoundStyle Item114 = new LegacySoundStyle(2, 114, SoundType.Sound, 0);

		// Token: 0x04002A7B RID: 10875
		public static readonly LegacySoundStyle Item115 = new LegacySoundStyle(2, 115, SoundType.Sound, 0);

		// Token: 0x04002A7C RID: 10876
		public static readonly LegacySoundStyle Item116 = new LegacySoundStyle(2, 116, SoundType.Sound, 0);

		// Token: 0x04002A7D RID: 10877
		public static readonly LegacySoundStyle Item117 = new LegacySoundStyle(2, 117, SoundType.Sound, 0);

		// Token: 0x04002A7E RID: 10878
		public static readonly LegacySoundStyle Item118 = new LegacySoundStyle(2, 118, SoundType.Sound, 0);

		// Token: 0x04002A7F RID: 10879
		public static readonly LegacySoundStyle Item119 = new LegacySoundStyle(2, 119, SoundType.Sound, 0);

		// Token: 0x04002A80 RID: 10880
		public static readonly LegacySoundStyle Item120 = new LegacySoundStyle(2, 120, SoundType.Sound, 0);

		// Token: 0x04002A81 RID: 10881
		public static readonly LegacySoundStyle Item121 = new LegacySoundStyle(2, 121, SoundType.Sound, 0);

		// Token: 0x04002A82 RID: 10882
		public static readonly LegacySoundStyle Item122 = new LegacySoundStyle(2, 122, SoundType.Sound, 0);

		// Token: 0x04002A83 RID: 10883
		public static readonly LegacySoundStyle Item123 = new LegacySoundStyle(2, 123, SoundType.Sound, 0);

		// Token: 0x04002A84 RID: 10884
		public static readonly LegacySoundStyle Item124 = new LegacySoundStyle(2, 124, SoundType.Sound, 0);

		// Token: 0x04002A85 RID: 10885
		public static readonly LegacySoundStyle Item125 = new LegacySoundStyle(2, 125, SoundType.Sound, 0);

		// Token: 0x04002A86 RID: 10886
		public static readonly LegacySoundStyle Item126 = new LegacySoundStyle(2, 126, SoundType.Sound, 0);

		// Token: 0x04002A87 RID: 10887
		public static readonly LegacySoundStyle Item127 = new LegacySoundStyle(2, 127, SoundType.Sound, 0);

		// Token: 0x04002A88 RID: 10888
		public static readonly LegacySoundStyle Item128 = new LegacySoundStyle(2, 128, SoundType.Sound, 0);

		// Token: 0x04002A89 RID: 10889
		public static readonly LegacySoundStyle Item129 = new LegacySoundStyle(2, 129, SoundType.Sound, 0);

		// Token: 0x04002A8A RID: 10890
		public static readonly LegacySoundStyle Item130 = new LegacySoundStyle(2, 130, SoundType.Sound, 0);

		// Token: 0x04002A8B RID: 10891
		public static readonly LegacySoundStyle Item131 = new LegacySoundStyle(2, 131, SoundType.Sound, 0);

		// Token: 0x04002A8C RID: 10892
		public static readonly LegacySoundStyle Item132 = new LegacySoundStyle(2, 132, SoundType.Sound, 0);

		// Token: 0x04002A8D RID: 10893
		public static readonly LegacySoundStyle Item133 = new LegacySoundStyle(2, 133, SoundType.Sound, 0);

		// Token: 0x04002A8E RID: 10894
		public static readonly LegacySoundStyle Item134 = new LegacySoundStyle(2, 134, SoundType.Sound, 0);

		// Token: 0x04002A8F RID: 10895
		public static readonly LegacySoundStyle Item135 = new LegacySoundStyle(2, 135, SoundType.Sound, 0);

		// Token: 0x04002A90 RID: 10896
		public static readonly LegacySoundStyle Item136 = new LegacySoundStyle(2, 136, SoundType.Sound, 0);

		// Token: 0x04002A91 RID: 10897
		public static readonly LegacySoundStyle Item137 = new LegacySoundStyle(2, 137, SoundType.Sound, 0);

		// Token: 0x04002A92 RID: 10898
		public static readonly LegacySoundStyle Item138 = new LegacySoundStyle(2, 138, SoundType.Sound, 0);

		// Token: 0x04002A93 RID: 10899
		public static readonly LegacySoundStyle Item139 = new LegacySoundStyle(2, 139, SoundType.Sound, 0);

		// Token: 0x04002A94 RID: 10900
		public static readonly LegacySoundStyle Item140 = new LegacySoundStyle(2, 140, SoundType.Sound, 0);

		// Token: 0x04002A95 RID: 10901
		public static readonly LegacySoundStyle Item141 = new LegacySoundStyle(2, 141, SoundType.Sound, 0);

		// Token: 0x04002A96 RID: 10902
		public static readonly LegacySoundStyle Item142 = new LegacySoundStyle(2, 142, SoundType.Sound, 0);

		// Token: 0x04002A97 RID: 10903
		public static readonly LegacySoundStyle Item143 = new LegacySoundStyle(2, 143, SoundType.Sound, 0);

		// Token: 0x04002A98 RID: 10904
		public static readonly LegacySoundStyle Item144 = new LegacySoundStyle(2, 144, SoundType.Sound, 0);

		// Token: 0x04002A99 RID: 10905
		public static readonly LegacySoundStyle Item145 = new LegacySoundStyle(2, 145, SoundType.Sound, 0);

		// Token: 0x04002A9A RID: 10906
		public static readonly LegacySoundStyle Item146 = new LegacySoundStyle(2, 146, SoundType.Sound, 0);

		// Token: 0x04002A9B RID: 10907
		public static readonly LegacySoundStyle Item147 = new LegacySoundStyle(2, 147, SoundType.Sound, 0);

		// Token: 0x04002A9C RID: 10908
		public static readonly LegacySoundStyle Item148 = new LegacySoundStyle(2, 148, SoundType.Sound, 0);

		// Token: 0x04002A9D RID: 10909
		public static readonly LegacySoundStyle Item149 = new LegacySoundStyle(2, 149, SoundType.Sound, 0);

		// Token: 0x04002A9E RID: 10910
		public static readonly LegacySoundStyle Item150 = new LegacySoundStyle(2, 150, SoundType.Sound, 0);

		// Token: 0x04002A9F RID: 10911
		public static readonly LegacySoundStyle Item151 = new LegacySoundStyle(2, 151, SoundType.Sound, 0);

		// Token: 0x04002AA0 RID: 10912
		public static readonly LegacySoundStyle Item152 = new LegacySoundStyle(2, 152, SoundType.Sound, 0);

		// Token: 0x04002AA1 RID: 10913
		public static readonly LegacySoundStyle Item153 = new LegacySoundStyle(2, 153, SoundType.Sound, 0);

		// Token: 0x04002AA2 RID: 10914
		public static readonly LegacySoundStyle Item154 = new LegacySoundStyle(2, 154, SoundType.Sound, 0);

		// Token: 0x04002AA3 RID: 10915
		public static readonly LegacySoundStyle Item155 = new LegacySoundStyle(2, 155, SoundType.Sound, 0);

		// Token: 0x04002AA4 RID: 10916
		public static readonly LegacySoundStyle Item156 = new LegacySoundStyle(2, 156, SoundType.Sound, 0);

		// Token: 0x04002AA5 RID: 10917
		public static readonly LegacySoundStyle Item157 = new LegacySoundStyle(2, 157, SoundType.Sound, 0);

		// Token: 0x04002AA6 RID: 10918
		public static readonly LegacySoundStyle Item158 = new LegacySoundStyle(2, 158, SoundType.Sound, 0);

		// Token: 0x04002AA7 RID: 10919
		public static readonly LegacySoundStyle Item159 = new LegacySoundStyle(2, 159, SoundType.Sound, 0);

		// Token: 0x04002AA8 RID: 10920
		public static readonly LegacySoundStyle Item160 = new LegacySoundStyle(2, 160, SoundType.Sound, 0);

		// Token: 0x04002AA9 RID: 10921
		public static readonly LegacySoundStyle Item161 = new LegacySoundStyle(2, 161, SoundType.Sound, 0);

		// Token: 0x04002AAA RID: 10922
		public static readonly LegacySoundStyle Item162 = new LegacySoundStyle(2, 162, SoundType.Sound, 0);

		// Token: 0x04002AAB RID: 10923
		public static readonly LegacySoundStyle Item163 = new LegacySoundStyle(2, 163, SoundType.Sound, 0);

		// Token: 0x04002AAC RID: 10924
		public static readonly LegacySoundStyle Item164 = new LegacySoundStyle(2, 164, SoundType.Sound, 0);

		// Token: 0x04002AAD RID: 10925
		public static readonly LegacySoundStyle Item165 = new LegacySoundStyle(2, 165, SoundType.Sound, 0);

		// Token: 0x04002AAE RID: 10926
		public static readonly LegacySoundStyle Item166 = new LegacySoundStyle(2, 166, SoundType.Sound, 0);

		// Token: 0x04002AAF RID: 10927
		public static readonly LegacySoundStyle Item167 = new LegacySoundStyle(2, 167, SoundType.Sound, 0);

		// Token: 0x04002AB0 RID: 10928
		public static readonly LegacySoundStyle Item168 = new LegacySoundStyle(2, 168, SoundType.Sound, 0);

		// Token: 0x04002AB1 RID: 10929
		public static readonly LegacySoundStyle Item169 = new LegacySoundStyle(2, 169, SoundType.Sound, 0);

		// Token: 0x04002AB2 RID: 10930
		public static readonly LegacySoundStyle Item170 = new LegacySoundStyle(2, 170, SoundType.Sound, 0);

		// Token: 0x04002AB3 RID: 10931
		public static readonly LegacySoundStyle Item171 = new LegacySoundStyle(2, 171, SoundType.Sound, 0);

		// Token: 0x04002AB4 RID: 10932
		public static readonly LegacySoundStyle Item172 = new LegacySoundStyle(2, 172, SoundType.Sound, 0);

		// Token: 0x04002AB5 RID: 10933
		public static readonly LegacySoundStyle Item173 = new LegacySoundStyle(2, 173, SoundType.Sound, 0);

		// Token: 0x04002AB6 RID: 10934
		public static readonly LegacySoundStyle Item174 = new LegacySoundStyle(2, 174, SoundType.Sound, 0);

		// Token: 0x04002AB7 RID: 10935
		public static readonly LegacySoundStyle Item175 = new LegacySoundStyle(2, 175, SoundType.Sound, 0);

		// Token: 0x04002AB8 RID: 10936
		public static readonly LegacySoundStyle Item176 = new LegacySoundStyle(2, 176, SoundType.Sound, 0);

		// Token: 0x04002AB9 RID: 10937
		public static readonly LegacySoundStyle Item177 = new LegacySoundStyle(2, 177, SoundType.Sound, 0);

		// Token: 0x04002ABA RID: 10938
		public static readonly LegacySoundStyle Item178 = new LegacySoundStyle(2, 178, SoundType.Sound, 0);

		// Token: 0x04002ABB RID: 10939
		public static readonly LegacySoundStyle Item179 = new LegacySoundStyle(2, 179, SoundType.Sound, 0).WithVolume(0.6f);

		// Token: 0x04002ABC RID: 10940
		public static readonly LegacySoundStyle Item180 = new LegacySoundStyle(2, 180, SoundType.Sound, 0);

		// Token: 0x04002ABD RID: 10941
		public static readonly LegacySoundStyle Item181 = new LegacySoundStyle(2, 181, SoundType.Sound, 0);

		// Token: 0x04002ABE RID: 10942
		public static readonly LegacySoundStyle Item182 = new LegacySoundStyle(2, 182, SoundType.Sound, 0);

		// Token: 0x04002ABF RID: 10943
		public static readonly LegacySoundStyle Item183 = new LegacySoundStyle(2, 183, SoundType.Sound, 0);

		// Token: 0x04002AC0 RID: 10944
		public static readonly LegacySoundStyle Item184 = new LegacySoundStyle(2, 184, SoundType.Sound, 0);

		// Token: 0x04002AC1 RID: 10945
		public static readonly LegacySoundStyle Item185 = new LegacySoundStyle(2, 185, SoundType.Sound, 0);

		// Token: 0x04002AC2 RID: 10946
		public static readonly LegacySoundStyle Item186 = new LegacySoundStyle(2, 186, SoundType.Sound, 0);

		// Token: 0x04002AC3 RID: 10947
		public static readonly LegacySoundStyle Item187 = new LegacySoundStyle(2, 187, SoundType.Sound, 0);

		// Token: 0x04002AC4 RID: 10948
		public static readonly LegacySoundStyle Item188 = new LegacySoundStyle(2, 188, SoundType.Sound, 0);

		// Token: 0x04002AC5 RID: 10949
		public static readonly LegacySoundStyle Item189 = new LegacySoundStyle(2, 189, SoundType.Sound, 0);

		// Token: 0x04002AC6 RID: 10950
		public static readonly LegacySoundStyle Item190 = new LegacySoundStyle(2, 190, SoundType.Sound, 0);

		// Token: 0x04002AC7 RID: 10951
		public static readonly LegacySoundStyle Item191 = new LegacySoundStyle(2, 191, SoundType.Sound, 0);

		// Token: 0x04002AC8 RID: 10952
		public static readonly LegacySoundStyle Item192 = new LegacySoundStyle(2, 192, SoundType.Sound, 0);

		// Token: 0x04002AC9 RID: 10953
		public static readonly LegacySoundStyle Item193 = new LegacySoundStyle(2, 193, SoundType.Sound, 0);

		// Token: 0x04002ACA RID: 10954
		public static readonly LegacySoundStyle Item194 = new LegacySoundStyle(2, 194, SoundType.Sound, 0);

		// Token: 0x04002ACB RID: 10955
		public static readonly LegacySoundStyle Item195 = new LegacySoundStyle(2, 195, SoundType.Sound, 0);

		// Token: 0x04002ACC RID: 10956
		public static readonly LegacySoundStyle Item196 = new LegacySoundStyle(2, 196, SoundType.Sound, 0);

		// Token: 0x04002ACD RID: 10957
		public static readonly LegacySoundStyle Item197 = new LegacySoundStyle(2, 197, SoundType.Sound, 0);

		// Token: 0x04002ACE RID: 10958
		public static readonly LegacySoundStyle Item198 = new LegacySoundStyle(2, 198, SoundType.Sound, 0);

		// Token: 0x04002ACF RID: 10959
		public static readonly LegacySoundStyle Item199 = new LegacySoundStyle(2, 199, SoundType.Sound, 0);

		// Token: 0x04002AD0 RID: 10960
		public static readonly LegacySoundStyle MysticBloom = new LegacySoundStyle(2, 60, SoundType.Sound, 0).WithVolumePerceived(0.65f);

		// Token: 0x04002AD1 RID: 10961
		public static readonly LegacySoundStyle GlacierFang_Muzzle = new LegacySoundStyle(2, 201, SoundType.Sound, 0);

		// Token: 0x04002AD2 RID: 10962
		public static readonly LegacySoundStyle Unused = new LegacySoundStyle(2, 202, SoundType.Sound, 0);

		// Token: 0x04002AD3 RID: 10963
		public static readonly LegacySoundStyle ArcSurge = new LegacySoundStyle(2, 203, SoundType.Sound, 0).WithVolumePerceived(0.4f);

		// Token: 0x04002AD4 RID: 10964
		public static readonly LegacySoundStyle LightningStrikeHit = new LegacySoundStyle(2, 204, SoundType.Sound, 0);

		// Token: 0x04002AD5 RID: 10965
		public static readonly LegacySoundStyle StackableItem8ForRubyStaff = new LegacySoundStyle(2, 205, SoundType.Sound, 0);

		// Token: 0x04002AD6 RID: 10966
		public static readonly LegacySoundStyle PyroclasticStone = new LegacySoundStyle(2, 206, SoundType.Sound, 0);

		// Token: 0x04002AD7 RID: 10967
		public static readonly LegacySoundStyle ArmletOfRuin = new LegacySoundStyle(2, 207, SoundType.Sound, 0);

		// Token: 0x04002AD8 RID: 10968
		public static readonly LegacySoundStyle Unused2 = new LegacySoundStyle(2, 208, SoundType.Sound, 0);

		// Token: 0x04002AD9 RID: 10969
		public static readonly LegacySoundStyle Unused3 = new LegacySoundStyle(2, 209, SoundType.Sound, 0);

		// Token: 0x04002ADA RID: 10970
		public static readonly LegacySoundStyle GlacierFang_Charging = new LegacySoundStyle(2, 210, SoundType.Sound, 0);

		// Token: 0x04002ADB RID: 10971
		public static short ItemSoundCount = 211;

		// Token: 0x04002ADC RID: 10972
		public static readonly LegacySoundStyle DD2_GoblinBomb = new LegacySoundStyle(2, 14, SoundType.Sound, 0).WithVolume(0.5f);

		// Token: 0x04002ADD RID: 10973
		public static readonly LegacySoundStyle AchievementComplete = SoundID.CreateTrackable("achievement_complete", SoundType.Sound, 0);

		// Token: 0x04002ADE RID: 10974
		public static readonly LegacySoundStyle BlizzardInsideBuildingLoop = SoundID.CreateTrackable("blizzard_inside_building_loop", SoundType.Ambient, 0);

		// Token: 0x04002ADF RID: 10975
		public static readonly LegacySoundStyle BlizzardStrongLoop = SoundID.CreateTrackable("blizzard_strong_loop", SoundType.Ambient, 0).WithVolume(0.5f);

		// Token: 0x04002AE0 RID: 10976
		public static readonly LegacySoundStyle LiquidsHoneyWater = SoundID.CreateTrackable("liquids_honey_water", 3, SoundType.Ambient, 0);

		// Token: 0x04002AE1 RID: 10977
		public static readonly LegacySoundStyle LiquidsHoneyLava = SoundID.CreateTrackable("liquids_honey_lava", 3, SoundType.Ambient, 0);

		// Token: 0x04002AE2 RID: 10978
		public static readonly LegacySoundStyle LiquidsWaterLava = SoundID.CreateTrackable("liquids_water_lava", 3, SoundType.Ambient, 0);

		// Token: 0x04002AE3 RID: 10979
		public static readonly LegacySoundStyle DD2_BallistaTowerShot = SoundID.CreateTrackable("dd2_ballista_tower_shot", 3, SoundType.Sound, 0);

		// Token: 0x04002AE4 RID: 10980
		public static readonly LegacySoundStyle DD2_ExplosiveTrapExplode = SoundID.CreateTrackable("dd2_explosive_trap_explode", 3, SoundType.Sound, 0);

		// Token: 0x04002AE5 RID: 10981
		public static readonly LegacySoundStyle DD2_FlameburstTowerShot = SoundID.CreateTrackable("dd2_flameburst_tower_shot", 3, SoundType.Sound, 6);

		// Token: 0x04002AE6 RID: 10982
		public static readonly LegacySoundStyle DD2_LightningAuraZap = SoundID.CreateTrackable("dd2_lightning_aura_zap", 4, SoundType.Sound, 0);

		// Token: 0x04002AE7 RID: 10983
		public static readonly LegacySoundStyle DD2_DefenseTowerSpawn = SoundID.CreateTrackable("dd2_defense_tower_spawn", SoundType.Sound, 0);

		// Token: 0x04002AE8 RID: 10984
		public static readonly LegacySoundStyle DD2_BetsyDeath = SoundID.CreateTrackable("dd2_betsy_death", 3, SoundType.Sound, 0);

		// Token: 0x04002AE9 RID: 10985
		public static readonly LegacySoundStyle DD2_BetsyFireballShot = SoundID.CreateTrackable("dd2_betsy_fireball_shot", 3, SoundType.Sound, 0);

		// Token: 0x04002AEA RID: 10986
		public static readonly LegacySoundStyle DD2_BetsyFireballImpact = SoundID.CreateTrackable("dd2_betsy_fireball_impact", 3, SoundType.Sound, 0);

		// Token: 0x04002AEB RID: 10987
		public static readonly LegacySoundStyle DD2_BetsyFlameBreath = SoundID.CreateTrackable("dd2_betsy_flame_breath", SoundType.Sound, 0);

		// Token: 0x04002AEC RID: 10988
		public static readonly LegacySoundStyle DD2_BetsyFlyingCircleAttack = SoundID.CreateTrackable("dd2_betsy_flying_circle_attack", SoundType.Sound, 0);

		// Token: 0x04002AED RID: 10989
		public static readonly LegacySoundStyle DD2_BetsyHurt = SoundID.CreateTrackable("dd2_betsy_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002AEE RID: 10990
		public static readonly LegacySoundStyle DD2_BetsyScream = SoundID.CreateTrackable("dd2_betsy_scream", SoundType.Sound, 0);

		// Token: 0x04002AEF RID: 10991
		public static readonly LegacySoundStyle DD2_BetsySummon = SoundID.CreateTrackable("dd2_betsy_summon", 3, SoundType.Sound, 0);

		// Token: 0x04002AF0 RID: 10992
		public static readonly LegacySoundStyle DD2_BetsyWindAttack = SoundID.CreateTrackable("dd2_betsy_wind_attack", 3, SoundType.Sound, 0);

		// Token: 0x04002AF1 RID: 10993
		public static readonly LegacySoundStyle DD2_DarkMageAttack = SoundID.CreateTrackable("dd2_dark_mage_attack", 3, SoundType.Sound, 0);

		// Token: 0x04002AF2 RID: 10994
		public static readonly LegacySoundStyle DD2_DarkMageCastHeal = SoundID.CreateTrackable("dd2_dark_mage_cast_heal", 3, SoundType.Sound, 0);

		// Token: 0x04002AF3 RID: 10995
		public static readonly LegacySoundStyle DD2_DarkMageDeath = SoundID.CreateTrackable("dd2_dark_mage_death", 3, SoundType.Sound, 0);

		// Token: 0x04002AF4 RID: 10996
		public static readonly LegacySoundStyle DD2_DarkMageHealImpact = SoundID.CreateTrackable("dd2_dark_mage_heal_impact", 3, SoundType.Sound, 0);

		// Token: 0x04002AF5 RID: 10997
		public static readonly LegacySoundStyle DD2_DarkMageHurt = SoundID.CreateTrackable("dd2_dark_mage_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002AF6 RID: 10998
		public static readonly LegacySoundStyle DD2_DarkMageSummonSkeleton = SoundID.CreateTrackable("dd2_dark_mage_summon_skeleton", 3, SoundType.Sound, 0);

		// Token: 0x04002AF7 RID: 10999
		public static readonly LegacySoundStyle DD2_DrakinBreathIn = SoundID.CreateTrackable("dd2_drakin_breath_in", 3, SoundType.Sound, 0);

		// Token: 0x04002AF8 RID: 11000
		public static readonly LegacySoundStyle DD2_DrakinDeath = SoundID.CreateTrackable("dd2_drakin_death", 3, SoundType.Sound, 0);

		// Token: 0x04002AF9 RID: 11001
		public static readonly LegacySoundStyle DD2_DrakinHurt = SoundID.CreateTrackable("dd2_drakin_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002AFA RID: 11002
		public static readonly LegacySoundStyle DD2_DrakinShot = SoundID.CreateTrackable("dd2_drakin_shot", 3, SoundType.Sound, 0);

		// Token: 0x04002AFB RID: 11003
		public static readonly LegacySoundStyle DD2_GoblinDeath = SoundID.CreateTrackable("dd2_goblin_death", 3, SoundType.Sound, 0);

		// Token: 0x04002AFC RID: 11004
		public static readonly LegacySoundStyle DD2_GoblinHurt = SoundID.CreateTrackable("dd2_goblin_hurt", 6, SoundType.Sound, 0);

		// Token: 0x04002AFD RID: 11005
		public static readonly LegacySoundStyle DD2_GoblinScream = SoundID.CreateTrackable("dd2_goblin_scream", 3, SoundType.Sound, 0);

		// Token: 0x04002AFE RID: 11006
		public static readonly LegacySoundStyle DD2_GoblinBomberDeath = SoundID.CreateTrackable("dd2_goblin_bomber_death", 3, SoundType.Sound, 0);

		// Token: 0x04002AFF RID: 11007
		public static readonly LegacySoundStyle DD2_GoblinBomberHurt = SoundID.CreateTrackable("dd2_goblin_bomber_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B00 RID: 11008
		public static readonly LegacySoundStyle DD2_GoblinBomberScream = SoundID.CreateTrackable("dd2_goblin_bomber_scream", 3, SoundType.Sound, 0);

		// Token: 0x04002B01 RID: 11009
		public static readonly LegacySoundStyle DD2_GoblinBomberThrow = SoundID.CreateTrackable("dd2_goblin_bomber_throw", 3, SoundType.Sound, 0);

		// Token: 0x04002B02 RID: 11010
		public static readonly LegacySoundStyle DD2_JavelinThrowersAttack = SoundID.CreateTrackable("dd2_javelin_throwers_attack", 3, SoundType.Sound, 0);

		// Token: 0x04002B03 RID: 11011
		public static readonly LegacySoundStyle DD2_JavelinThrowersDeath = SoundID.CreateTrackable("dd2_javelin_throwers_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B04 RID: 11012
		public static readonly LegacySoundStyle DD2_JavelinThrowersHurt = SoundID.CreateTrackable("dd2_javelin_throwers_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B05 RID: 11013
		public static readonly LegacySoundStyle DD2_JavelinThrowersTaunt = SoundID.CreateTrackable("dd2_javelin_throwers_taunt", 3, SoundType.Sound, 0);

		// Token: 0x04002B06 RID: 11014
		public static readonly LegacySoundStyle DD2_KoboldDeath = SoundID.CreateTrackable("dd2_kobold_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B07 RID: 11015
		public static readonly LegacySoundStyle DD2_KoboldExplosion = SoundID.CreateTrackable("dd2_kobold_explosion", 3, SoundType.Sound, 0);

		// Token: 0x04002B08 RID: 11016
		public static readonly LegacySoundStyle DD2_KoboldHurt = SoundID.CreateTrackable("dd2_kobold_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B09 RID: 11017
		public static readonly LegacySoundStyle DD2_KoboldIgnite = SoundID.CreateTrackable("dd2_kobold_ignite", SoundType.Sound, 0);

		// Token: 0x04002B0A RID: 11018
		public static readonly LegacySoundStyle DD2_KoboldIgniteLoop = SoundID.CreateTrackable("dd2_kobold_ignite_loop", SoundType.Sound, 0);

		// Token: 0x04002B0B RID: 11019
		public static readonly LegacySoundStyle DD2_KoboldScreamChargeLoop = SoundID.CreateTrackable("dd2_kobold_scream_charge_loop", SoundType.Sound, 0);

		// Token: 0x04002B0C RID: 11020
		public static readonly LegacySoundStyle DD2_KoboldFlyerChargeScream = SoundID.CreateTrackable("dd2_kobold_flyer_charge_scream", 3, SoundType.Sound, 0);

		// Token: 0x04002B0D RID: 11021
		public static readonly LegacySoundStyle DD2_KoboldFlyerDeath = SoundID.CreateTrackable("dd2_kobold_flyer_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B0E RID: 11022
		public static readonly LegacySoundStyle DD2_KoboldFlyerHurt = SoundID.CreateTrackable("dd2_kobold_flyer_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B0F RID: 11023
		public static readonly LegacySoundStyle DD2_LightningBugDeath = SoundID.CreateTrackable("dd2_lightning_bug_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B10 RID: 11024
		public static readonly LegacySoundStyle DD2_LightningBugHurt = SoundID.CreateTrackable("dd2_lightning_bug_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B11 RID: 11025
		public static readonly LegacySoundStyle DD2_LightningBugZap = SoundID.CreateTrackable("dd2_lightning_bug_zap", 3, SoundType.Sound, 0);

		// Token: 0x04002B12 RID: 11026
		public static readonly LegacySoundStyle DD2_OgreAttack = SoundID.CreateTrackable("dd2_ogre_attack", 3, SoundType.Sound, 0);

		// Token: 0x04002B13 RID: 11027
		public static readonly LegacySoundStyle DD2_OgreDeath = SoundID.CreateTrackable("dd2_ogre_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B14 RID: 11028
		public static readonly LegacySoundStyle DD2_OgreGroundPound = SoundID.CreateTrackable("dd2_ogre_ground_pound", SoundType.Sound, 0);

		// Token: 0x04002B15 RID: 11029
		public static readonly LegacySoundStyle DD2_OgreHurt = SoundID.CreateTrackable("dd2_ogre_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B16 RID: 11030
		public static readonly LegacySoundStyle DD2_OgreRoar = SoundID.CreateTrackable("dd2_ogre_roar", 3, SoundType.Sound, 0);

		// Token: 0x04002B17 RID: 11031
		public static readonly LegacySoundStyle DD2_OgreSpit = SoundID.CreateTrackable("dd2_ogre_spit", SoundType.Sound, 0);

		// Token: 0x04002B18 RID: 11032
		public static readonly LegacySoundStyle DD2_SkeletonDeath = SoundID.CreateTrackable("dd2_skeleton_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B19 RID: 11033
		public static readonly LegacySoundStyle DD2_SkeletonHurt = SoundID.CreateTrackable("dd2_skeleton_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B1A RID: 11034
		public static readonly LegacySoundStyle DD2_SkeletonSummoned = SoundID.CreateTrackable("dd2_skeleton_summoned", SoundType.Sound, 0);

		// Token: 0x04002B1B RID: 11035
		public static readonly LegacySoundStyle DD2_WitherBeastAuraPulse = SoundID.CreateTrackable("dd2_wither_beast_aura_pulse", 2, SoundType.Sound, 0);

		// Token: 0x04002B1C RID: 11036
		public static readonly LegacySoundStyle DD2_WitherBeastCrystalImpact = SoundID.CreateTrackable("dd2_wither_beast_crystal_impact", 3, SoundType.Sound, 0);

		// Token: 0x04002B1D RID: 11037
		public static readonly LegacySoundStyle DD2_WitherBeastDeath = SoundID.CreateTrackable("dd2_wither_beast_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B1E RID: 11038
		public static readonly LegacySoundStyle DD2_WitherBeastHurt = SoundID.CreateTrackable("dd2_wither_beast_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B1F RID: 11039
		public static readonly LegacySoundStyle DD2_WyvernDeath = SoundID.CreateTrackable("dd2_wyvern_death", 3, SoundType.Sound, 0);

		// Token: 0x04002B20 RID: 11040
		public static readonly LegacySoundStyle DD2_WyvernHurt = SoundID.CreateTrackable("dd2_wyvern_hurt", 3, SoundType.Sound, 0);

		// Token: 0x04002B21 RID: 11041
		public static readonly LegacySoundStyle DD2_WyvernScream = SoundID.CreateTrackable("dd2_wyvern_scream", 3, SoundType.Sound, 0);

		// Token: 0x04002B22 RID: 11042
		public static readonly LegacySoundStyle DD2_WyvernDiveDown = SoundID.CreateTrackable("dd2_wyvern_dive_down", 3, SoundType.Sound, 0);

		// Token: 0x04002B23 RID: 11043
		public static readonly LegacySoundStyle DD2_EtherianPortalDryadTouch = SoundID.CreateTrackable("dd2_etherian_portal_dryad_touch", SoundType.Sound, 0);

		// Token: 0x04002B24 RID: 11044
		public static readonly LegacySoundStyle DD2_EtherianPortalIdleLoop = SoundID.CreateTrackable("dd2_etherian_portal_idle_loop", SoundType.Sound, 0);

		// Token: 0x04002B25 RID: 11045
		public static readonly LegacySoundStyle DD2_EtherianPortalOpen = SoundID.CreateTrackable("dd2_etherian_portal_open", SoundType.Sound, 0);

		// Token: 0x04002B26 RID: 11046
		public static readonly LegacySoundStyle DD2_EtherianPortalSpawnEnemy = SoundID.CreateTrackable("dd2_etherian_portal_spawn_enemy", 3, SoundType.Sound, 0);

		// Token: 0x04002B27 RID: 11047
		public static readonly LegacySoundStyle DD2_CrystalCartImpact = SoundID.CreateTrackable("dd2_crystal_cart_impact", 3, SoundType.Sound, 0);

		// Token: 0x04002B28 RID: 11048
		public static readonly LegacySoundStyle DD2_DefeatScene = SoundID.CreateTrackable("dd2_defeat_scene", SoundType.Sound, 0);

		// Token: 0x04002B29 RID: 11049
		public static readonly LegacySoundStyle DD2_WinScene = SoundID.CreateTrackable("dd2_win_scene", SoundType.Sound, 0);

		// Token: 0x04002B2A RID: 11050
		public static readonly LegacySoundStyle DD2_BetsysWrathShot = SoundID.DD2_BetsyFireballShot.WithVolume(0.4f);

		// Token: 0x04002B2B RID: 11051
		public static readonly LegacySoundStyle DD2_BetsysWrathImpact = SoundID.DD2_BetsyFireballImpact.WithVolume(0.4f);

		// Token: 0x04002B2C RID: 11052
		public static readonly LegacySoundStyle DD2_BookStaffCast = SoundID.CreateTrackable("dd2_book_staff_cast", 3, SoundType.Sound, 0);

		// Token: 0x04002B2D RID: 11053
		public static readonly LegacySoundStyle DD2_BookStaffTwisterLoop = SoundID.CreateTrackable("dd2_book_staff_twister_loop", SoundType.Sound, 0);

		// Token: 0x04002B2E RID: 11054
		public static readonly LegacySoundStyle DD2_GhastlyGlaiveImpactGhost = SoundID.CreateTrackable("dd2_ghastly_glaive_impact_ghost", 3, SoundType.Sound, 0);

		// Token: 0x04002B2F RID: 11055
		public static readonly LegacySoundStyle DD2_GhastlyGlaivePierce = SoundID.CreateTrackable("dd2_ghastly_glaive_pierce", 3, SoundType.Sound, 0);

		// Token: 0x04002B30 RID: 11056
		public static readonly LegacySoundStyle DD2_MonkStaffGroundImpact = SoundID.CreateTrackable("dd2_monk_staff_ground_impact", 3, SoundType.Sound, 0);

		// Token: 0x04002B31 RID: 11057
		public static readonly LegacySoundStyle DD2_MonkStaffGroundMiss = SoundID.CreateTrackable("dd2_monk_staff_ground_miss", 3, SoundType.Sound, 0);

		// Token: 0x04002B32 RID: 11058
		public static readonly LegacySoundStyle DD2_MonkStaffSwing = SoundID.CreateTrackable("dd2_monk_staff_swing", 4, SoundType.Sound, 0);

		// Token: 0x04002B33 RID: 11059
		public static readonly LegacySoundStyle DD2_PhantomPhoenixShot = SoundID.CreateTrackable("dd2_phantom_phoenix_shot", 3, SoundType.Sound, 0);

		// Token: 0x04002B34 RID: 11060
		public static readonly LegacySoundStyle DD2_SonicBoomBladeSlash = SoundID.CreateTrackable("dd2_sonic_boom_blade_slash", 3, SoundID.ItemDefaults, 0).WithVolume(0.5f);

		// Token: 0x04002B35 RID: 11061
		public static readonly LegacySoundStyle DD2_SkyDragonsFuryCircle = SoundID.CreateTrackable("dd2_sky_dragons_fury_circle", 3, SoundType.Sound, 0);

		// Token: 0x04002B36 RID: 11062
		public static readonly LegacySoundStyle DD2_SkyDragonsFuryShot = SoundID.CreateTrackable("dd2_sky_dragons_fury_shot", 3, SoundType.Sound, 0);

		// Token: 0x04002B37 RID: 11063
		public static readonly LegacySoundStyle DD2_SkyDragonsFurySwing = SoundID.CreateTrackable("dd2_sky_dragons_fury_swing", 4, SoundType.Sound, 0);

		// Token: 0x04002B38 RID: 11064
		public static readonly LegacySoundStyle PlayerHurt1 = new LegacySoundStyle(1, 1, SoundType.Sound, 0);

		// Token: 0x04002B39 RID: 11065
		public static readonly LegacySoundStyle PlayerHurt2 = new LegacySoundStyle(20, 1, SoundType.Sound, 0);

		// Token: 0x04002B3A RID: 11066
		public static readonly LegacySoundStyle LucyTheAxeTalk = SoundID.CreateTrackable("lucyaxe_talk", 5, SoundType.Sound, 0).WithVolume(0.4f).WithPitchVariance(0.1f);

		// Token: 0x04002B3B RID: 11067
		public static readonly LegacySoundStyle DeerclopsHit = SoundID.CreateTrackable("deerclops_hit", 3, SoundType.Sound, 0).WithVolume(0.3f);

		// Token: 0x04002B3C RID: 11068
		public static readonly LegacySoundStyle DeerclopsDeath = SoundID.CreateTrackable("deerclops_death", SoundType.Sound, 0);

		// Token: 0x04002B3D RID: 11069
		public static readonly LegacySoundStyle DeerclopsScream = SoundID.CreateTrackable("deerclops_scream", 3, SoundType.Sound, 0);

		// Token: 0x04002B3E RID: 11070
		public static readonly LegacySoundStyle DeerclopsIceAttack = SoundID.CreateTrackable("deerclops_ice_attack", 3, SoundType.Sound, 0).WithVolume(0.1f);

		// Token: 0x04002B3F RID: 11071
		public static readonly LegacySoundStyle DeerclopsRubbleAttack = SoundID.CreateTrackable("deerclops_rubble_attack", SoundType.Sound, 0).WithVolume(0.5f);

		// Token: 0x04002B40 RID: 11072
		public static readonly LegacySoundStyle DeerclopsStep = SoundID.CreateTrackable("deerclops_step", SoundType.Sound, 0).WithVolume(0.2f);

		// Token: 0x04002B41 RID: 11073
		public static readonly LegacySoundStyle ChesterOpen = SoundID.CreateTrackable("chester_open", 2, SoundType.Sound, 0);

		// Token: 0x04002B42 RID: 11074
		public static readonly LegacySoundStyle ChesterClose = SoundID.CreateTrackable("chester_close", 2, SoundType.Sound, 0);

		// Token: 0x04002B43 RID: 11075
		public static readonly LegacySoundStyle AbigailSummon = SoundID.CreateTrackable("abigail_summon", SoundType.Sound, 0);

		// Token: 0x04002B44 RID: 11076
		public static readonly LegacySoundStyle AbigailCry = SoundID.CreateTrackable("abigail_cry", 3, SoundType.Sound, 0).WithVolume(0.4f);

		// Token: 0x04002B45 RID: 11077
		public static readonly LegacySoundStyle AbigailAttack = SoundID.CreateTrackable("abigail_attack", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B46 RID: 11078
		public static readonly LegacySoundStyle AbigailUpgrade = SoundID.CreateTrackable("abigail_upgrade", 3, SoundType.Sound, 0).WithVolume(0.5f);

		// Token: 0x04002B47 RID: 11079
		public static readonly LegacySoundStyle GlommerBounce = SoundID.CreateTrackable("glommer_bounce", 2, SoundType.Sound, 0).WithVolume(0.5f);

		// Token: 0x04002B48 RID: 11080
		public static readonly LegacySoundStyle DSTMaleHurt = SoundID.CreateTrackable("dst_male_hit", 3, SoundType.Sound, 0).WithVolume(0.1f);

		// Token: 0x04002B49 RID: 11081
		public static readonly LegacySoundStyle DSTFemaleHurt = SoundID.CreateTrackable("dst_female_hit", 3, SoundType.Sound, 0).WithVolume(0.1f);

		// Token: 0x04002B4A RID: 11082
		public static readonly LegacySoundStyle JimsDrone = SoundID.CreateTrackable("Drone", SoundType.Sound, 0).WithVolume(0.1f);

		// Token: 0x04002B4B RID: 11083
		public static readonly LegacySoundStyle RCCar = SoundID.CreateTrackable("rccar", SoundType.Sound, 0).WithVolume(0.015f);

		// Token: 0x04002B4C RID: 11084
		public static readonly LegacySoundStyle VampireSizzle = SoundID.CreateTrackable("sizzle", SoundType.Sound, 0).WithVolume(1f);

		// Token: 0x04002B4D RID: 11085
		public static readonly LegacySoundStyle RainbowBoulder = SoundID.CreateTrackable("rainbow_boulder", SoundType.Sound, 0);

		// Token: 0x04002B4E RID: 11086
		public static readonly LegacySoundStyle MenuAccept = SoundID.CreateTrackable("menu_accept", SoundType.Sound, 0);

		// Token: 0x04002B4F RID: 11087
		public static readonly LegacySoundStyle Hungry = SoundID.CreateTrackable("hungry", SoundType.Sound, 0);

		// Token: 0x04002B50 RID: 11088
		public static readonly LegacySoundStyle PalSummon = SoundID.CreateTrackable("pal_summon", SoundType.Sound, 0).WithVolume(0.15f);

		// Token: 0x04002B51 RID: 11089
		public static readonly LegacySoundStyle PalCattiva = SoundID.CreateTrackable("pal_cattiva", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B52 RID: 11090
		public static readonly LegacySoundStyle PalCattivaPain = SoundID.CreateTrackable("pal_cattiva_pain", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B53 RID: 11091
		public static readonly LegacySoundStyle PalCattivaJoy = SoundID.CreateTrackable("pal_cattiva_joy", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B54 RID: 11092
		public static readonly LegacySoundStyle PalChillet = SoundID.CreateTrackable("pal_chillet", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B55 RID: 11093
		public static readonly LegacySoundStyle PalChilletJoy = SoundID.CreateTrackable("pal_chillet_joy", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B56 RID: 11094
		public static readonly LegacySoundStyle PalChilletAttack = SoundID.CreateTrackable("pal_chillet_attack", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B57 RID: 11095
		public static readonly LegacySoundStyle PalFoxparks = SoundID.CreateTrackable("pal_foxparks", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B58 RID: 11096
		public static readonly LegacySoundStyle PalFoxparksPain = SoundID.CreateTrackable("pal_foxparks_pain", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B59 RID: 11097
		public static readonly LegacySoundStyle PalFoxparksJoy = SoundID.CreateTrackable("pal_foxparks_joy", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B5A RID: 11098
		public static readonly LegacySoundStyle PalFoxparksAttack = SoundID.CreateTrackable("pal_foxparks_attack", SoundType.Sound, 0).WithVolume(0.18f);

		// Token: 0x04002B5B RID: 11099
		public static readonly LegacySoundStyle PalDigtoise = SoundID.CreateTrackable("pal_digtoise", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B5C RID: 11100
		public static readonly LegacySoundStyle PalDigtoiseJoy = SoundID.CreateTrackable("pal_digtoise_joy", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B5D RID: 11101
		public static readonly LegacySoundStyle FoxparksFlame = new LegacySoundStyle(2, 34, SoundType.Sound, 0).WithVolume(0.15f);

		// Token: 0x04002B5E RID: 11102
		public static readonly LegacySoundStyle LeafBlower = new LegacySoundStyle(2, 34, SoundType.Sound, 0).WithVolume(0.13f);

		// Token: 0x04002B5F RID: 11103
		public static readonly LegacySoundStyle DeadCellsBarrelLauncherFire = SoundID.CreateTrackable("deadcells_barrel_launcher_fire", SoundType.Sound, 0).WithVolume(0.5f);

		// Token: 0x04002B60 RID: 11104
		public static readonly LegacySoundStyle DeadCellsBarrelLauncherExplode = SoundID.CreateTrackable("deadcells_barrel_launcher_explode", SoundType.Sound, 0).WithVolume(0.6f);

		// Token: 0x04002B61 RID: 11105
		public static readonly LegacySoundStyle DeadCellsMushroomSummon = SoundID.CreateTrackable("deadcells_mushroom_summon", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B62 RID: 11106
		public static readonly LegacySoundStyle DeadCellsMushroomLand = SoundID.CreateTrackable("deadcells_mushroom_land", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B63 RID: 11107
		public static readonly LegacySoundStyle DeadCellsMushroomJump = SoundID.CreateTrackable("deadcells_mushroom_jump", SoundType.Sound, 0).WithVolume(0.35f);

		// Token: 0x04002B64 RID: 11108
		public static readonly LegacySoundStyle DeadCellsMushroomExplode = SoundID.CreateTrackable("deadcells_mushroom_explode", SoundType.Sound, 0).WithVolume(0.15f);

		// Token: 0x04002B65 RID: 11109
		public static readonly LegacySoundStyle DeadCellsFlintCharge = SoundID.CreateTrackable("deadcells_flint_charge", SoundType.Sound, 0).WithVolume(0.5f);

		// Token: 0x04002B66 RID: 11110
		public static readonly LegacySoundStyle DeadCellsFlintRelease = SoundID.CreateTrackable("deadcells_flint_release", SoundType.Sound, 0).WithVolume(0.5f);

		// Token: 0x04002B67 RID: 11111
		public static readonly LegacySoundStyle DeadCellsFlintWave = SoundID.CreateTrackable("deadcells_flint_wave", SoundType.Sound, 0).WithVolume(0.1f);

		// Token: 0x04002B68 RID: 11112
		public static readonly LegacySoundStyle MeteorShower = SoundID.CreateTrackable("meteor_shower", 6, SoundType.Sound, 0).WithVolume(0.8f).WithPitchVariance(0.3f);

		// Token: 0x04002B69 RID: 11113
		public static readonly LegacySoundStyle BestReforge = SoundID.CreateTrackable("best_reforge", SoundType.Sound, 0).WithPitchVariance(0.1f);

		// Token: 0x04002B6A RID: 11114
		public static readonly LegacySoundStyle TrashItem = SoundID.CreateTrackable("trash_item", 2, SoundType.Sound, 0).WithVolume(0.55f).WithPitchVariance(0.25f);

		// Token: 0x04002B6B RID: 11115
		public static readonly LegacySoundStyle InstantThunder = SoundID.CreateTrackable("instant_thunder", 3, SoundType.Sound, 0);

		// Token: 0x04002B6C RID: 11116
		public static readonly LegacySoundStyle SonarPotion = SoundID.CreateTrackable("sonar_potion", SoundType.Sound, 0).WithVolume(0.65f).WithPitchVariance(0.03f);

		// Token: 0x04002B6D RID: 11117
		public static readonly LegacySoundStyle StatueMimicScare = SoundID.CreateTrackable("statuemimic_scare", SoundType.Sound, 0).WithVolume(0.8f).WithPitchVariance(0.1f);

		// Token: 0x04002B6E RID: 11118
		public static readonly LegacySoundStyle StatueMimicJump = SoundID.CreateTrackable("statuemimic_jump", SoundType.Sound, 0).WithVolume(0.3f).WithPitchVariance(0.1f);

		// Token: 0x04002B6F RID: 11119
		public static readonly LegacySoundStyle StatueMimicLaugh = SoundID.CreateTrackable("statuemimic_laugh", 3, SoundType.Sound, 0).WithVolume(0.8f).WithPitchVariance(0.1f);

		// Token: 0x04002B70 RID: 11120
		public const float playerVoicePitchVariance = 0.4f;

		// Token: 0x04002B71 RID: 11121
		public static readonly LegacySoundStyle DefaultPlayerHurt = SoundID.CreateTrackable("player_hit_default", SoundType.Sound, 0).WithVolume(0.9f).WithPitchVariance(0.2f);

		// Token: 0x04002B72 RID: 11122
		public static readonly LegacySoundStyle BellHurt = new LegacySoundStyle(2, 35, SoundType.Sound, 0).WithPitchVariance(0.4f);

		// Token: 0x04002B73 RID: 11123
		public static readonly LegacySoundStyle ChickenHurt = SoundID.CreateTrackable("player_hit_chicken", SoundType.Sound, 0).WithVolume(0.8f).WithPitchVariance(0.4f);

		// Token: 0x04002B74 RID: 11124
		public static readonly LegacySoundStyle ChickenHurtRare = SoundID.CreateTrackable("player_hit_chicken_rare", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B75 RID: 11125
		public static readonly LegacySoundStyle FrogHurt = SoundID.CreateTrackable("player_hit_frog", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B76 RID: 11126
		public static readonly LegacySoundStyle GoatHurt = SoundID.CreateTrackable("player_hit_goat", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B77 RID: 11127
		public static readonly LegacySoundStyle RetroHurt = SoundID.CreateTrackable("player_hit_retro", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B78 RID: 11128
		public static readonly LegacySoundStyle RetroDeath = SoundID.CreateTrackable("player_death_retro", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B79 RID: 11129
		public static readonly LegacySoundStyle CatHurt = SoundID.CreateTrackable("player_hit_cat", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B7A RID: 11130
		public static readonly LegacySoundStyle DogHurt = SoundID.CreateTrackable("player_hit_dog", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B7B RID: 11131
		public static readonly LegacySoundStyle TurkeyHurt = SoundID.CreateTrackable("player_hit_turkey", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B7C RID: 11132
		public static readonly LegacySoundStyle GoblinHurt = SoundID.CreateTrackable("player_hit_goblin", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B7D RID: 11133
		public static readonly LegacySoundStyle CrowHurt = SoundID.CreateTrackable("player_hit_crow", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B7E RID: 11134
		public static readonly LegacySoundStyle BalloonHurt = SoundID.CreateTrackable("player_hit_balloon", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B7F RID: 11135
		public static readonly LegacySoundStyle BalloonDeath = SoundID.CreateTrackable("player_hit_balloon", SoundType.Sound, 0).WithVolume(0.8f).WithPitchVariance(0.4f);

		// Token: 0x04002B80 RID: 11136
		public static readonly LegacySoundStyle UndeadHurt = SoundID.CreateTrackable("player_hit_undead", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B81 RID: 11137
		public static readonly LegacySoundStyle VampireHurt = SoundID.CreateTrackable("player_hit_vampire", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B82 RID: 11138
		public static readonly LegacySoundStyle FairyHurt = SoundID.CreateTrackable("player_hit_fairy", SoundType.Sound, 0).WithVolume(0.5f).WithPitchVariance(0.4f);

		// Token: 0x04002B83 RID: 11139
		public static readonly LegacySoundStyle FishSplash = SoundID.CreateTrackable("fish_splash", SoundType.Sound, 0).WithVolume(1f).WithPitchVariance(0.02f);

		// Token: 0x04002B84 RID: 11140
		public static readonly LegacySoundStyle EOWDiggin = SoundID.CreateTrackable("eow_dig", SoundType.Sound, 0).WithVolume(1f).WithPitchVariance(0.02f);

		// Token: 0x04002B85 RID: 11141
		public static readonly LegacySoundStyle BombFuse = SoundID.CreateTrackable("fuse", SoundType.Sound, 0).WithVolume(0.2f);

		// Token: 0x04002B86 RID: 11142
		private static List<string> _trackableLegacySoundPathList;

		// Token: 0x04002B87 RID: 11143
		public static Dictionary<string, LegacySoundStyle> SoundByName = null;

		// Token: 0x04002B88 RID: 11144
		public static Dictionary<string, ushort> IndexByName = null;

		// Token: 0x04002B89 RID: 11145
		public static Dictionary<ushort, LegacySoundStyle> SoundByIndex = null;

		// Token: 0x0200040E RID: 1038
		private struct SoundStyleDefaults
		{
			// Token: 0x06002AD1 RID: 10961 RVA: 0x00574F97 File Offset: 0x00573197
			public SoundStyleDefaults(float volume, float pitchVariance, SoundType type = SoundType.Sound)
			{
				this.PitchVariance = pitchVariance;
				this.Volume = volume;
				this.Type = type;
			}

			// Token: 0x04002B8A RID: 11146
			public readonly float PitchVariance;

			// Token: 0x04002B8B RID: 11147
			public readonly float Volume;

			// Token: 0x04002B8C RID: 11148
			public readonly SoundType Type;
		}
	}
}
