using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x020004CA RID: 1226
	public abstract class NPCDamageTracker
	{
		// Token: 0x06002E39 RID: 11833 RVA: 0x005AD968 File Offset: 0x005ABB68
		public static NPCDamageTracker.CustomDefinition RegisterCompositeTypeBoss(params int[] types)
		{
			NPCDamageTracker.CustomDefinition customDefinition = new NPCDamageTracker.CustomDefinition
			{
				NPCTypes = types.ToList<int>()
			};
			foreach (int num in types)
			{
				NPCDamageTracker.CustomBossDefinitions[num] = customDefinition;
			}
			return customDefinition;
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x005AD9A4 File Offset: 0x005ABBA4
		public static void RegisterMobsForBoss(int bossType, params int[] mobTypes)
		{
			foreach (int num in mobTypes)
			{
				NPCDamageTracker.BossTypeForMob[num] = bossType;
			}
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x005AD9D0 File Offset: 0x005ABBD0
		static NPCDamageTracker()
		{
			NPCDamageTracker.RegisterMobsForBoss(50, new int[]
			{
				1,
				535
			});
			NPCDamageTracker.RegisterMobsForBoss(4, new int[]
			{
				5
			});
			NPCDamageTracker.RegisterMobsForBoss(222, new int[]
			{
				210,
				211
			});
			NPCDamageTracker.RegisterCompositeTypeBoss(new int[]
			{
				13,
				14,
				15
			});
			NPCDamageTracker.RegisterCompositeTypeBoss(new int[]
			{
				266,
				267
			});
			NPCDamageTracker.RegisterCompositeTypeBoss(new int[]
			{
				35,
				36
			});
			NPCDamageTracker.RegisterMobsForBoss(113, new int[]
			{
				115,
				116,
				117,
				118,
				119
			});
			NPCDamageTracker.RegisterMobsForBoss(657, new int[]
			{
				658,
				659,
				660
			});
			NPCDamageTracker.RegisterCompositeTypeBoss(new int[]
			{
				126,
				125
			}).Name = Language.GetText("Enemies.TheTwins");
			NPCDamageTracker.RegisterCompositeTypeBoss(new int[]
			{
				127,
				128,
				129,
				130,
				131
			});
			NPCDamageTracker.RegisterMobsForBoss(134, new int[]
			{
				139
			});
			NPCDamageTracker.RegisterMobsForBoss(262, new int[]
			{
				264
			});
			NPCDamageTracker.RegisterCompositeTypeBoss(new int[]
			{
				245,
				246,
				247,
				248
			});
			NPCDamageTracker.RegisterMobsForBoss(370, new int[]
			{
				372,
				373
			});
			NPCDamageTracker.RegisterMobsForBoss(439, new int[]
			{
				454,
				455,
				456,
				457,
				458,
				459
			});
			NPCDamageTracker.RegisterCompositeTypeBoss(new int[]
			{
				398,
				396,
				397
			}).Name = Language.GetText("Enemies.MoonLord");
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x005ADBDC File Offset: 0x005ABDDC
		internal static void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddRef<List<NPCDamageTracker>>("NPCDamageTracker._activeTrackers", () => NPCDamageTracker._activeTrackers, delegate(List<NPCDamageTracker> v)
			{
				NPCDamageTracker._activeTrackers = v;
			});
			StateSnapshot.Gameplay.AddRef<List<NPCDamageTracker>>("NPCDamageTracker._recentFinishedTrackers", () => NPCDamageTracker._recentFinishedTrackers, delegate(List<NPCDamageTracker> v)
			{
				NPCDamageTracker._recentFinishedTrackers = v;
			});
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x005ADC83 File Offset: 0x005ABE83
		private static bool GetRealActiveNPC(ref NPC npc)
		{
			if (npc.realLife >= 0)
			{
				npc = Main.npc[npc.realLife];
			}
			return npc.active;
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x005ADCAC File Offset: 0x005ABEAC
		private static bool TryGetTrackerFor(NPC npc, out NPCDamageTracker tracker)
		{
			tracker = null;
			if (!NPCDamageTracker.GetRealActiveNPC(ref npc))
			{
				return false;
			}
			foreach (NPCDamageTracker npcdamageTracker in NPCDamageTracker._activeTrackers)
			{
				if (npcdamageTracker.IncludeDamageFor(npc))
				{
					tracker = npcdamageTracker;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x005ADD18 File Offset: 0x005ABF18
		private static bool CreateTrackerFor(NPC npc, out NPCDamageTracker tracker)
		{
			tracker = null;
			NPCDamageTracker.CustomDefinition customDefinition = NPCDamageTracker.CustomBossDefinitions[npc.type];
			if (customDefinition == null && !npc.boss)
			{
				return false;
			}
			tracker = new BossDamageTracker(npc.type, customDefinition);
			return true;
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x005ADD54 File Offset: 0x005ABF54
		public static void AddDamage(NPC npc, int owner, int damage)
		{
			if (!NPCDamageTracker.GetRealActiveNPC(ref npc) || npc.life <= 0)
			{
				return;
			}
			NPCDamageTracker npcdamageTracker;
			if (!NPCDamageTracker.TryGetTrackerFor(npc, out npcdamageTracker))
			{
				if (!NPCDamageTracker.CreateTrackerFor(npc, out npcdamageTracker))
				{
					return;
				}
				NPCDamageTracker.Start(npcdamageTracker);
			}
			npcdamageTracker.AddDamage(owner, Math.Min(damage, npc.life));
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x005ADDA4 File Offset: 0x005ABFA4
		public static void AddDamageToLastAttack(NPC npc, int damage)
		{
			if (!NPCDamageTracker.GetRealActiveNPC(ref npc) || npc.life <= 0)
			{
				return;
			}
			NPCDamageTracker npcdamageTracker;
			if (!NPCDamageTracker.TryGetTrackerFor(npc, out npcdamageTracker))
			{
				return;
			}
			npcdamageTracker.AddDamageToLastAttack(Math.Min(damage, npc.life));
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x005ADDE1 File Offset: 0x005ABFE1
		public static void SetSourceForNextHit(NPC npc, PlayerNPCHitSource source)
		{
			NPCDamageTracker._nextHitSource = source;
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x005ADDEC File Offset: 0x005ABFEC
		public static void BossKilled(NPC npc)
		{
			NPCDamageTracker npcdamageTracker;
			if (NPCDamageTracker.TryGetTrackerFor(npc, out npcdamageTracker))
			{
				npcdamageTracker.OnBossKilled(npc);
			}
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x005ADE0A File Offset: 0x005AC00A
		public static void Start(NPCDamageTracker tracker)
		{
			NPCDamageTracker._activeTrackers.Add(tracker);
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x005ADE17 File Offset: 0x005AC017
		public static void Reset()
		{
			NPCDamageTracker._activeTrackers.Clear();
			NPCDamageTracker._recentFinishedTrackers.Clear();
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x005ADE2D File Offset: 0x005AC02D
		public static IEnumerable<NPCDamageTracker> RecentAttempts()
		{
			return NPCDamageTracker._recentFinishedTrackers;
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x005ADE34 File Offset: 0x005AC034
		public static void Update()
		{
			foreach (NPCDamageTracker npcdamageTracker in NPCDamageTracker._activeTrackers)
			{
				npcdamageTracker.Tick();
			}
			foreach (NPCDamageTracker npcdamageTracker2 in NPCDamageTracker._recentFinishedTrackers)
			{
				npcdamageTracker2.Tick();
			}
			for (int i = NPCDamageTracker._activeTrackers.Count - 1; i >= 0; i--)
			{
				NPCDamageTracker._activeTrackers[i].CheckActive();
			}
			while (NPCDamageTracker._recentFinishedTrackers.Count > 1 && NPCDamageTracker._recentFinishedTrackers[0].TimeSinceLastHit > NPCDamageTracker.EXTRA_RECENT_TRACKER_EXPIRY_TIME)
			{
				NPCDamageTracker._recentFinishedTrackers.RemoveAt(0);
			}
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x005ADF1C File Offset: 0x005AC11C
		private static void StopTracking(NPCDamageTracker tracker)
		{
			if (!NPCDamageTracker._activeTrackers.Remove(tracker) || tracker.IsEmpty)
			{
				return;
			}
			NPCDamageTracker._recentFinishedTrackers.Add(tracker);
			if (NPCDamageTracker._recentFinishedTrackers.Count > NPCDamageTracker.MAX_RECENT_TRACKERS)
			{
				NPCDamageTracker._recentFinishedTrackers.RemoveAt(0);
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x005ADF5B File Offset: 0x005AC15B
		public bool IsEmpty
		{
			get
			{
				return this._list.Count == 0;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x005ADF6B File Offset: 0x005AC16B
		public int Duration
		{
			get
			{
				return this._lastHitTime;
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x005ADF73 File Offset: 0x005AC173
		public int TimeSinceLastHit
		{
			get
			{
				return this._ticks - this._lastHitTime;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06002E4C RID: 11852
		public abstract LocalizedText Name { get; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06002E4D RID: 11853
		public abstract LocalizedText KillTimeMessage { get; }

		// Token: 0x06002E4E RID: 11854
		protected abstract bool IncludeDamageFor(NPC npc);

		// Token: 0x06002E4F RID: 11855 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void CheckActive()
		{
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void OnBossKilled(NPC npc)
		{
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x005ADF82 File Offset: 0x005AC182
		private void Tick()
		{
			this._ticks++;
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x005ADF92 File Offset: 0x005AC192
		protected void Stop()
		{
			NPCDamageTracker.StopTracking(this);
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x005ADF9C File Offset: 0x005AC19C
		public void AddDamage(int owner, int damage)
		{
			this._lastHitTime = this._ticks;
			NPCDamageTracker.CreditEntry orAddEntry = this.GetOrAddEntry(owner);
			orAddEntry.Damage += damage;
			orAddEntry.HitCount++;
			this._lastAttacker = orAddEntry;
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x005ADFE0 File Offset: 0x005AC1E0
		public void AddDamageToLastAttack(int damage)
		{
			this._lastAttacker.Damage += damage;
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x005ADFF8 File Offset: 0x005AC1F8
		protected virtual NPCDamageTracker.CreditEntry GetOrAddEntry(int owner)
		{
			PlayerNPCHitSource playerNPCHitSource = NPCDamageTracker._nextHitSource;
			NPCDamageTracker._nextHitSource = default(PlayerNPCHitSource);
			if (!NPCDamageTracker.UseExpandedSources)
			{
				playerNPCHitSource = default(PlayerNPCHitSource);
			}
			if (owner < 0 || owner >= 255)
			{
				if (this._worldCredit == null)
				{
					this._worldCredit = new NPCDamageTracker.WorldCreditEntry();
					this._list.Add(this._worldCredit);
				}
				return this._worldCredit;
			}
			string name = Main.player[owner].name;
			foreach (NPCDamageTracker.CreditEntry creditEntry in this._list)
			{
				NPCDamageTracker.PlayerCreditEntry playerCreditEntry = creditEntry as NPCDamageTracker.PlayerCreditEntry;
				if (playerCreditEntry != null && playerCreditEntry.PlayerName == name && playerCreditEntry.Source == playerNPCHitSource)
				{
					return playerCreditEntry;
				}
			}
			NPCDamageTracker.PlayerCreditEntry playerCreditEntry2 = new NPCDamageTracker.PlayerCreditEntry(name, playerNPCHitSource);
			this._list.Add(playerCreditEntry2);
			return playerCreditEntry2;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x005AE0F0 File Offset: 0x005AC2F0
		public NetworkText GetReport(Player forPlayer = null)
		{
			this._list.Sort();
			int[] array = (from x in this._list
			select x.Damage).ToArray<int>();
			int[] array2 = NPCDamageTracker.CalculatePercentages(array);
			int length = array.Max().ToString().Length;
			List<NetworkText> list = new List<NetworkText>(this._list.Count + 2);
			StringBuilder stringBuilder = new StringBuilder("{0}");
			list.Add(NetworkText.FromKey("BossDamageCommand.Title", new object[]
			{
				this.Name.ToNetworkText()
			}));
			LocalizedText killTimeMessage = this.KillTimeMessage;
			if (killTimeMessage != null)
			{
				stringBuilder.Append("\n{1}");
				TimeSpan timeSpan = TimeSpan.FromSeconds((double)this.Duration / 60.0);
				string text = string.Format("{0}:{1:00}", (int)timeSpan.TotalMinutes, timeSpan.Seconds);
				list.Add(killTimeMessage.ToNetworkText(new object[]
				{
					text
				}));
			}
			for (int i = 0; i < this._list.Count; i++)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(array2[i]).Append('%');
				while (stringBuilder2.Length < 6)
				{
					stringBuilder2.Append(' ');
				}
				stringBuilder2.Append(array[i]);
				while (stringBuilder2.Length < 8 + length)
				{
					stringBuilder2.Append(' ');
				}
				NPCDamageTracker.CreditEntry creditEntry = this._list[i];
				stringBuilder2.Append('{').Append(list.Count).Append('}');
				list.Add(creditEntry.Name);
				if (NPCDamageTracker.UseExpandedSources)
				{
					stringBuilder2.Append(" - ").Append(creditEntry.HitCount).Append(" hits");
				}
				string text2 = stringBuilder2.ToString();
				if (forPlayer != null && creditEntry is NPCDamageTracker.PlayerCreditEntry && ((NPCDamageTracker.PlayerCreditEntry)creditEntry).PlayerName == forPlayer.name)
				{
					text2 = "[c/FFAF00:" + text2 + "]";
				}
				stringBuilder.Append('\n').Append(text2);
			}
			string text3 = stringBuilder.ToString();
			object[] substitutions = list.ToArray();
			return NetworkText.FromFormattable(text3, substitutions);
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x005AE348 File Offset: 0x005AC548
		public static int[] CalculatePercentages(int[] damages)
		{
			int num = damages.Sum();
			int[] array = new int[damages.Length];
			double[] array2 = new double[damages.Length];
			int i = 0;
			for (int j = 0; j < damages.Length; j++)
			{
				double num2 = (double)(damages[j] * 100) / (double)num;
				int num3 = (int)num2;
				array[j] = num3;
				array2[j] = num2 - (double)num3;
				i += num3;
			}
			while (i < 100)
			{
				int num4 = 0;
				double num5 = 0.0;
				for (int k = 0; k < damages.Length; k++)
				{
					if (array2[k] > num5)
					{
						num5 = array2[k];
						num4 = k;
					}
				}
				array2[num4] = 0.0;
				array[num4]++;
				i++;
			}
			return array;
		}

		// Token: 0x04005EED RID: 24301
		public static NPCDamageTracker.CustomDefinition[] CustomBossDefinitions = NPCID.Sets.Factory.CreateCustomSet<NPCDamageTracker.CustomDefinition>(null, new object[0]);

		// Token: 0x04005EEE RID: 24302
		public static int[] BossTypeForMob = NPCID.Sets.Factory.CreateIntSet(new int[0]);

		// Token: 0x04005EEF RID: 24303
		private static List<NPCDamageTracker> _activeTrackers = new List<NPCDamageTracker>();

		// Token: 0x04005EF0 RID: 24304
		private static List<NPCDamageTracker> _recentFinishedTrackers = new List<NPCDamageTracker>();

		// Token: 0x04005EF1 RID: 24305
		private static readonly int MAX_RECENT_TRACKERS = 3;

		// Token: 0x04005EF2 RID: 24306
		private static readonly int EXTRA_RECENT_TRACKER_EXPIRY_TIME = 54000;

		// Token: 0x04005EF3 RID: 24307
		private static PlayerNPCHitSource _nextHitSource;

		// Token: 0x04005EF4 RID: 24308
		public static bool UseExpandedSources = false;

		// Token: 0x04005EF5 RID: 24309
		private readonly List<NPCDamageTracker.CreditEntry> _list = new List<NPCDamageTracker.CreditEntry>(255);

		// Token: 0x04005EF6 RID: 24310
		private NPCDamageTracker.WorldCreditEntry _worldCredit;

		// Token: 0x04005EF7 RID: 24311
		private NPCDamageTracker.CreditEntry _lastAttacker;

		// Token: 0x04005EF8 RID: 24312
		private int _ticks;

		// Token: 0x04005EF9 RID: 24313
		private int _lastHitTime;

		// Token: 0x020004CB RID: 1227
		public class CustomDefinition
		{
			// Token: 0x04005EFA RID: 24314
			public List<int> NPCTypes;

			// Token: 0x04005EFB RID: 24315
			public LocalizedText Name;
		}

		// Token: 0x020004CC RID: 1228
		protected abstract class CreditEntry : IComparable<NPCDamageTracker.CreditEntry>
		{
			// Token: 0x170003FC RID: 1020
			// (get) Token: 0x06002E5A RID: 11866 RVA: 0x005AE419 File Offset: 0x005AC619
			// (set) Token: 0x06002E5B RID: 11867 RVA: 0x005AE421 File Offset: 0x005AC621
			public int Damage { get; set; }

			// Token: 0x170003FD RID: 1021
			// (get) Token: 0x06002E5C RID: 11868 RVA: 0x005AE42A File Offset: 0x005AC62A
			// (set) Token: 0x06002E5D RID: 11869 RVA: 0x005AE432 File Offset: 0x005AC632
			public int HitCount { get; set; }

			// Token: 0x170003FE RID: 1022
			// (get) Token: 0x06002E5E RID: 11870
			public abstract NetworkText Name { get; }

			// Token: 0x06002E5F RID: 11871 RVA: 0x005AE43C File Offset: 0x005AC63C
			public int CompareTo(NPCDamageTracker.CreditEntry other)
			{
				int num = 0;
				if (num == 0)
				{
					num = -this.Damage.CompareTo(other.Damage);
				}
				if (num == 0)
				{
					num = -this.HitCount.CompareTo(other.HitCount);
				}
				return num;
			}
		}

		// Token: 0x020004CD RID: 1229
		private class PlayerCreditEntry : NPCDamageTracker.CreditEntry
		{
			// Token: 0x06002E61 RID: 11873 RVA: 0x005AE47E File Offset: 0x005AC67E
			public PlayerCreditEntry(string name, PlayerNPCHitSource source)
			{
				this.PlayerName = name;
				this.Source = source;
			}

			// Token: 0x170003FF RID: 1023
			// (get) Token: 0x06002E62 RID: 11874 RVA: 0x005AE494 File Offset: 0x005AC694
			public override NetworkText Name
			{
				get
				{
					string text = this.PlayerName;
					if (this.Source != default(PlayerNPCHitSource))
					{
						text = text + " - " + this.Source.Name;
					}
					return NetworkText.FromLiteral(text);
				}
			}

			// Token: 0x04005EFE RID: 24318
			public readonly string PlayerName;

			// Token: 0x04005EFF RID: 24319
			public readonly PlayerNPCHitSource Source;
		}

		// Token: 0x020004CE RID: 1230
		private class WorldCreditEntry : NPCDamageTracker.CreditEntry
		{
			// Token: 0x17000400 RID: 1024
			// (get) Token: 0x06002E63 RID: 11875 RVA: 0x005AE4DE File Offset: 0x005AC6DE
			public override NetworkText Name
			{
				get
				{
					return NetworkText.FromKey("BossDamageCommand.WorldCreditName", new object[0]);
				}
			}
		}
	}
}
