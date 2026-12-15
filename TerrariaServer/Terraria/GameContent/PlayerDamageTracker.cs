using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x02000597 RID: 1431
	public class PlayerDamageTracker
	{
		// Token: 0x06003285 RID: 12933 RVA: 0x005CDB6A File Offset: 0x005CBD6A
		public void Reset()
		{
			this._list.Clear();
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x005CDB78 File Offset: 0x005CBD78
		public void AddDamage(PlayerDeathReason damageSource, int damage)
		{
			if (damage <= 0 || !DebugOptions.PracticeMode)
			{
				return;
			}
			PlayerDamageTracker.CreditEntry orAddEntry = this.GetOrAddEntry(PlayerDamageTracker.GetSourceName(damageSource));
			orAddEntry.Damage += damage;
			int hitCount = orAddEntry.HitCount;
			orAddEntry.HitCount = hitCount + 1;
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x005CDBBC File Offset: 0x005CBDBC
		private PlayerDamageTracker.CreditEntry GetOrAddEntry(string name)
		{
			foreach (PlayerDamageTracker.CreditEntry creditEntry in this._list)
			{
				if (creditEntry.Name == name)
				{
					return creditEntry;
				}
			}
			PlayerDamageTracker.CreditEntry creditEntry2 = new PlayerDamageTracker.CreditEntry(name);
			this._list.Add(creditEntry2);
			return creditEntry2;
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x005CDC30 File Offset: 0x005CBE30
		private static string GetSourceName(PlayerDeathReason source)
		{
			Entity entity;
			if (source.TryGetCausingEntity(out entity))
			{
				if (entity is NPC)
				{
					return ((NPC)entity).GetGivenOrTypeNetName().ToString();
				}
				if (entity is Projectile)
				{
					return ((Projectile)entity).Name;
				}
				if (entity is Player)
				{
					return ((Player)entity).name;
				}
			}
			if (source.SourceOtherIndex != null)
			{
				return "Other (" + source.SourceOtherIndex + ")";
			}
			if (source.CustomReason != null)
			{
				return source.CustomReason;
			}
			return "Unknown";
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x005CDCC8 File Offset: 0x005CBEC8
		public NetworkText GetReport(PlayerDeathReason lethalDamageSource = null)
		{
			if (this._list.Count == 0)
			{
				return NetworkText.Empty;
			}
			this._list.Sort();
			int[] array = (from x in this._list
			select x.Damage).ToArray<int>();
			int[] array2 = NPCDamageTracker.CalculatePercentages(array);
			int length = array.Max().ToString().Length;
			List<string> list = new List<string>(this._list.Count + 1);
			StringBuilder stringBuilder = new StringBuilder();
			if (lethalDamageSource != null)
			{
				stringBuilder.Append("Lethal damage dealt by {0}\n");
				list.Add(PlayerDamageTracker.GetSourceName(lethalDamageSource));
			}
			stringBuilder.Append("Damage breakdown:");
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
				PlayerDamageTracker.CreditEntry creditEntry = this._list[i];
				stringBuilder2.Append('{').Append(list.Count).Append('}');
				list.Add(creditEntry.Name);
				stringBuilder2.Append(" - ").Append(creditEntry.HitCount).Append(" hits");
				stringBuilder.Append('\n').Append(stringBuilder2);
			}
			string text = stringBuilder.ToString();
			object[] substitutions = list.ToArray();
			return NetworkText.FromFormattable(text, substitutions);
		}

		// Token: 0x040062C8 RID: 25288
		private readonly List<PlayerDamageTracker.CreditEntry> _list = new List<PlayerDamageTracker.CreditEntry>();

		// Token: 0x02000598 RID: 1432
		private class CreditEntry : IComparable<PlayerDamageTracker.CreditEntry>
		{
			// Token: 0x1700043B RID: 1083
			// (get) Token: 0x0600328B RID: 12939 RVA: 0x005CDE8B File Offset: 0x005CC08B
			// (set) Token: 0x0600328C RID: 12940 RVA: 0x005CDE93 File Offset: 0x005CC093
			public int Damage { get; set; }

			// Token: 0x1700043C RID: 1084
			// (get) Token: 0x0600328D RID: 12941 RVA: 0x005CDE9C File Offset: 0x005CC09C
			// (set) Token: 0x0600328E RID: 12942 RVA: 0x005CDEA4 File Offset: 0x005CC0A4
			public int HitCount { get; set; }

			// Token: 0x0600328F RID: 12943 RVA: 0x005CDEAD File Offset: 0x005CC0AD
			public CreditEntry(string name)
			{
				this.Name = name;
			}

			// Token: 0x06003290 RID: 12944 RVA: 0x005CDEBC File Offset: 0x005CC0BC
			public int CompareTo(PlayerDamageTracker.CreditEntry other)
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

			// Token: 0x040062C9 RID: 25289
			public readonly string Name;
		}
	}
}
