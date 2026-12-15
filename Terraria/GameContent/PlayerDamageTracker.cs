using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x020004F5 RID: 1269
	public class PlayerDamageTracker
	{
		// Token: 0x06002EE8 RID: 12008 RVA: 0x005B2BEA File Offset: 0x005B0DEA
		public void Reset()
		{
			this._list.Clear();
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x005B2BF8 File Offset: 0x005B0DF8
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

		// Token: 0x06002EEA RID: 12010 RVA: 0x005B2C3C File Offset: 0x005B0E3C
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

		// Token: 0x06002EEB RID: 12011 RVA: 0x005B2CB0 File Offset: 0x005B0EB0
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

		// Token: 0x06002EEC RID: 12012 RVA: 0x005B2D48 File Offset: 0x005B0F48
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

		// Token: 0x04005FB5 RID: 24501
		private readonly List<PlayerDamageTracker.CreditEntry> _list = new List<PlayerDamageTracker.CreditEntry>();

		// Token: 0x020004F6 RID: 1270
		private class CreditEntry : IComparable<PlayerDamageTracker.CreditEntry>
		{
			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x06002EEE RID: 12014 RVA: 0x005B2F0B File Offset: 0x005B110B
			// (set) Token: 0x06002EEF RID: 12015 RVA: 0x005B2F13 File Offset: 0x005B1113
			public int Damage { get; set; }

			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x06002EF0 RID: 12016 RVA: 0x005B2F1C File Offset: 0x005B111C
			// (set) Token: 0x06002EF1 RID: 12017 RVA: 0x005B2F24 File Offset: 0x005B1124
			public int HitCount { get; set; }

			// Token: 0x06002EF2 RID: 12018 RVA: 0x005B2F2D File Offset: 0x005B112D
			public CreditEntry(string name)
			{
				this.Name = name;
			}

			// Token: 0x06002EF3 RID: 12019 RVA: 0x005B2F3C File Offset: 0x005B113C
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

			// Token: 0x04005FB6 RID: 24502
			public readonly string Name;
		}
	}
}
