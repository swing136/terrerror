using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x020004DA RID: 1242
	public abstract class NPCDamageTracker
	{
		// Token: 0x06002E4C RID: 11852 RVA: 0x005AF984 File Offset: 0x005ADB84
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

		// Token: 0x06002E4D RID: 11853 RVA: 0x005AF9C0 File Offset: 0x005ADBC0
		public static void RegisterMobsForBoss(int bossType, params int[] mobTypes)
		{
			foreach (int num in mobTypes)
			{
				NPCDamageTracker.BossTypeForMob[num] = bossType;
			}
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x005AF9EC File Offset: 0x005ADBEC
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

		// Token: 0x06002E4F RID: 11855 RVA: 0x005AFBF8 File Offset: 0x005ADDF8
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

		// Token: 0x06002E50 RID: 11856 RVA: 0x005AFC9F File Offset: 0x005ADE9F
		private static bool GetRealActiveNPC(ref NPC npc)
		{
			if (npc.realLife >= 0)
			{
				npc = Main.npc[npc.realLife];
			}
			return npc.active;
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x005AFCC8 File Offset: 0x005ADEC8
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

		// Token: 0x06002E52 RID: 11858 RVA: 0x005AFD34 File Offset: 0x005ADF34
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

		// Token: 0x06002E53 RID: 11859 RVA: 0x005AFD70 File Offset: 0x005ADF70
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

		// Token: 0x06002E54 RID: 11860 RVA: 0x005AFDC0 File Offset: 0x005ADFC0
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

		// Token: 0x06002E55 RID: 11861 RVA: 0x005AFDFD File Offset: 0x005ADFFD
		public static void SetSourceForNextHit(NPC npc, PlayerNPCHitSource source)
		{
			NPCDamageTracker._nextHitSource = source;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x005AFE08 File Offset: 0x005AE008
		public static void BossKilled(NPC npc)
		{
			NPCDamageTracker npcdamageTracker;
			if (NPCDamageTracker.TryGetTrackerFor(npc, out npcdamageTracker))
			{
				npcdamageTracker.OnBossKilled(npc);
			}
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x005AFE26 File Offset: 0x005AE026
		public static void Start(NPCDamageTracker tracker)
		{
			NPCDamageTracker._activeTrackers.Add(tracker);
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x005AFE33 File Offset: 0x005AE033
		public static void Reset()
		{
			NPCDamageTracker._activeTrackers.Clear();
			NPCDamageTracker._recentFinishedTrackers.Clear();
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x005AFE49 File Offset: 0x005AE049
		public static IEnumerable<NPCDamageTracker> RecentAttempts()
		{
			return NPCDamageTracker._recentFinishedTrackers;
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x005AFE50 File Offset: 0x005AE050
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

		// Token: 0x06002E5B RID: 11867 RVA: 0x005AFF38 File Offset: 0x005AE138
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

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x005AFF77 File Offset: 0x005AE177
		public bool IsEmpty
		{
			get
			{
				return this._list.Count == 0;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x005AFF87 File Offset: 0x005AE187
		public int Duration
		{
			get
			{
				return this._lastHitTime;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06002E5E RID: 11870 RVA: 0x005AFF8F File Offset: 0x005AE18F
		public int TimeSinceLastHit
		{
			get
			{
				return this._ticks - this._lastHitTime;
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06002E5F RID: 11871
		public abstract LocalizedText Name { get; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06002E60 RID: 11872
		public abstract LocalizedText KillTimeMessage { get; }

		// Token: 0x06002E61 RID: 11873
		protected abstract bool IncludeDamageFor(NPC npc);

		// Token: 0x06002E62 RID: 11874 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void CheckActive()
		{
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void OnBossKilled(NPC npc)
		{
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x005AFF9E File Offset: 0x005AE19E
		private void Tick()
		{
			this._ticks++;
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x005AFFAE File Offset: 0x005AE1AE
		protected void Stop()
		{
			NPCDamageTracker.StopTracking(this);
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x005AFFB8 File Offset: 0x005AE1B8
		public void AddDamage(int owner, int damage)
		{
			this._lastHitTime = this._ticks;
			NPCDamageTracker.CreditEntry orAddEntry = this.GetOrAddEntry(owner);
			orAddEntry.Damage += damage;
			orAddEntry.HitCount++;
			this._lastAttacker = orAddEntry;
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x005AFFFC File Offset: 0x005AE1FC
		public void AddDamageToLastAttack(int damage)
		{
			this._lastAttacker.Damage += damage;
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x005B0014 File Offset: 0x005AE214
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

		// Token: 0x06002E69 RID: 11881 RVA: 0x005B010C File Offset: 0x005AE30C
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

		// Token: 0x06002E6A RID: 11882 RVA: 0x005B0364 File Offset: 0x005AE564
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

		// Token: 0x04005F61 RID: 24417
		public static NPCDamageTracker.CustomDefinition[] CustomBossDefinitions = NPCID.Sets.Factory.CreateCustomSet<NPCDamageTracker.CustomDefinition>(null, new object[0]);

		// Token: 0x04005F62 RID: 24418
		public static int[] BossTypeForMob = NPCID.Sets.Factory.CreateIntSet(new int[0]);

		// Token: 0x04005F63 RID: 24419
		private static List<NPCDamageTracker> _activeTrackers = new List<NPCDamageTracker>();

		// Token: 0x04005F64 RID: 24420
		private static List<NPCDamageTracker> _recentFinishedTrackers = new List<NPCDamageTracker>();

		// Token: 0x04005F65 RID: 24421
		private static readonly int MAX_RECENT_TRACKERS = 3;

		// Token: 0x04005F66 RID: 24422
		private static readonly int EXTRA_RECENT_TRACKER_EXPIRY_TIME = 54000;

		// Token: 0x04005F67 RID: 24423
		private static PlayerNPCHitSource _nextHitSource;

		// Token: 0x04005F68 RID: 24424
		public static bool UseExpandedSources = false;

		// Token: 0x04005F69 RID: 24425
		private readonly List<NPCDamageTracker.CreditEntry> _list = new List<NPCDamageTracker.CreditEntry>(255);

		// Token: 0x04005F6A RID: 24426
		private NPCDamageTracker.WorldCreditEntry _worldCredit;

		// Token: 0x04005F6B RID: 24427
		private NPCDamageTracker.CreditEntry _lastAttacker;

		// Token: 0x04005F6C RID: 24428
		private int _ticks;

		// Token: 0x04005F6D RID: 24429
		private int _lastHitTime;

		// Token: 0x020004DB RID: 1243
		public class CustomDefinition
		{
			// Token: 0x04005F6E RID: 24430
			public List<int> NPCTypes;

			// Token: 0x04005F6F RID: 24431
			public LocalizedText Name;
		}

		// Token: 0x020004DC RID: 1244
		protected abstract class CreditEntry : IComparable<NPCDamageTracker.CreditEntry>
		{
			// Token: 0x170003FB RID: 1019
			// (get) Token: 0x06002E6D RID: 11885 RVA: 0x005B0435 File Offset: 0x005AE635
			// (set) Token: 0x06002E6E RID: 11886 RVA: 0x005B043D File Offset: 0x005AE63D
			public int Damage { get; set; }

			// Token: 0x170003FC RID: 1020
			// (get) Token: 0x06002E6F RID: 11887 RVA: 0x005B0446 File Offset: 0x005AE646
			// (set) Token: 0x06002E70 RID: 11888 RVA: 0x005B044E File Offset: 0x005AE64E
			public int HitCount { get; set; }

			// Token: 0x170003FD RID: 1021
			// (get) Token: 0x06002E71 RID: 11889
			public abstract NetworkText Name { get; }

			// Token: 0x06002E72 RID: 11890 RVA: 0x005B0458 File Offset: 0x005AE658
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

		// Token: 0x020004DD RID: 1245
		private class PlayerCreditEntry : NPCDamageTracker.CreditEntry
		{
			// Token: 0x06002E74 RID: 11892 RVA: 0x005B049A File Offset: 0x005AE69A
			public PlayerCreditEntry(string name, PlayerNPCHitSource source)
			{
				this.PlayerName = name;
				this.Source = source;
			}

			// Token: 0x170003FE RID: 1022
			// (get) Token: 0x06002E75 RID: 11893 RVA: 0x005B04B0 File Offset: 0x005AE6B0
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

			// Token: 0x04005F72 RID: 24434
			public readonly string PlayerName;

			// Token: 0x04005F73 RID: 24435
			public readonly PlayerNPCHitSource Source;
		}

		// Token: 0x020004DE RID: 1246
		private class WorldCreditEntry : NPCDamageTracker.CreditEntry
		{
			// Token: 0x170003FF RID: 1023
			// (get) Token: 0x06002E76 RID: 11894 RVA: 0x005B04FA File Offset: 0x005AE6FA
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
