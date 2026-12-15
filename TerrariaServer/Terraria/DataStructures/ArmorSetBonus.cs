using System;
using System.Collections.Generic;
using Terraria.Localization;

namespace Terraria.DataStructures
{
	// Token: 0x02000A67 RID: 2663
	public class ArmorSetBonus
	{
		// Token: 0x06004EC6 RID: 20166 RVA: 0x006D2473 File Offset: 0x006D0673
		public int GetPart(ArmorSetBonus.PartType part)
		{
			switch (part)
			{
			case ArmorSetBonus.PartType.Head:
				return this.Head;
			case ArmorSetBonus.PartType.Body:
				return this.Body;
			case ArmorSetBonus.PartType.Legs:
				return this.Legs;
			default:
				return 0;
			}
		}

		// Token: 0x06004EC7 RID: 20167 RVA: 0x006D24A4 File Offset: 0x006D06A4
		public ArmorSetBonus.QueryResult QueryCount(ArmorSetBonus.QueryContext context)
		{
			ArmorSetBonus.QueryResult result = default(ArmorSetBonus.QueryResult);
			this.TryCounting(context.HeadItem, this.Head, ref result.ItemsFound, ref result.ItemsNeeded);
			this.TryCounting(context.BodyItem, this.Body, ref result.ItemsFound, ref result.ItemsNeeded);
			this.TryCounting(context.LegItem, this.Legs, ref result.ItemsFound, ref result.ItemsNeeded);
			return result;
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x006D251A File Offset: 0x006D071A
		private void TryCounting(int testedItem, int neededItem, ref int foundItemCount, ref int neededItemCount)
		{
			if (neededItem == 0)
			{
				return;
			}
			neededItemCount++;
			if (testedItem == neededItem)
			{
				foundItemCount++;
			}
		}

		// Token: 0x06004EC9 RID: 20169 RVA: 0x006D2534 File Offset: 0x006D0734
		public string GetTooltipForSinglePiece(int itemType)
		{
			LocalizedText description = this.Description;
			if (this.PrimaryPart != ArmorSetBonus.PartType.None && this.GetPart(this.PrimaryPart) != itemType)
			{
				description = ArmorSetBonus.ItemSetBonusDecidedBy[(int)this.PrimaryPart];
			}
			return ArmorSetBonus.ItemSetBonusGeneral.FormatWith(new ArmorSetBonus.SetBonusDisplayStringSubstitutes
			{
				Description = description
			});
		}

		// Token: 0x06004ECA RID: 20170 RVA: 0x006D2584 File Offset: 0x006D0784
		public string GetTooltipForWornArmor(ArmorSetBonus.QueryContext context, ArmorSetBonus.QueryResult result)
		{
			LocalizedText description = this.Description;
			if (this.PrimaryPart != ArmorSetBonus.PartType.None && context.GetPart(this.PrimaryPart) != this.GetPart(this.PrimaryPart))
			{
				description = ArmorSetBonus.ItemSetBonusDecidedBy[(int)this.PrimaryPart];
			}
			return ArmorSetBonus.ItemSetBonusEquipped.FormatWith(new ArmorSetBonus.SetBonusDisplayStringSubstitutes
			{
				Description = description,
				Numerator = result.ItemsFound,
				Denominator = result.ItemsNeeded
			});
		}

		// Token: 0x06004ECB RID: 20171 RVA: 0x006D25F6 File Offset: 0x006D07F6
		public static ArmorSetBonus.Builder Create(ArmorSetBonus.ArmorSetEffect effect, string textKey, ArmorSetBonus.PartType primaryPart = ArmorSetBonus.PartType.None)
		{
			return new ArmorSetBonus.Builder(effect, textKey, primaryPart);
		}

		// Token: 0x0400763B RID: 30267
		public ArmorSetBonus.ArmorSetEffect Effect;

		// Token: 0x0400763C RID: 30268
		public LocalizedText Description;

		// Token: 0x0400763D RID: 30269
		public int Head;

		// Token: 0x0400763E RID: 30270
		public int Body;

		// Token: 0x0400763F RID: 30271
		public int Legs;

		// Token: 0x04007640 RID: 30272
		public ArmorSetBonus.PartType PrimaryPart;

		// Token: 0x04007641 RID: 30273
		private static LocalizedText ItemSetBonusEquipped = Language.GetText("UI.ItemSetBonusEquipped");

		// Token: 0x04007642 RID: 30274
		private static LocalizedText ItemSetBonusGeneral = Language.GetText("UI.ItemSetBonusGeneral");

		// Token: 0x04007643 RID: 30275
		private static LocalizedText[] ItemSetBonusDecidedBy = new LocalizedText[]
		{
			null,
			Language.GetText("UI.ItemSetBonusDecidedByHead"),
			Language.GetText("UI.ItemSetBonusDecidedByBody"),
			Language.GetText("UI.ItemSetBonusDecidedByLegs")
		};

		// Token: 0x02000A68 RID: 2664
		// (Invoke) Token: 0x06004ECF RID: 20175
		public delegate void ArmorSetEffect(Player player);

		// Token: 0x02000A69 RID: 2665
		public enum PartType
		{
			// Token: 0x04007645 RID: 30277
			None,
			// Token: 0x04007646 RID: 30278
			Head,
			// Token: 0x04007647 RID: 30279
			Body,
			// Token: 0x04007648 RID: 30280
			Legs
		}

		// Token: 0x02000A6A RID: 2666
		public struct QueryContext
		{
			// Token: 0x06004ED2 RID: 20178 RVA: 0x006D265D File Offset: 0x006D085D
			public QueryContext(Player player)
			{
				this.HeadItem = ArmorSetBonus.QueryContext.TryGetType(player.GetEffectiveArmor(0));
				this.BodyItem = ArmorSetBonus.QueryContext.TryGetType(player.GetEffectiveArmor(1));
				this.LegItem = ArmorSetBonus.QueryContext.TryGetType(player.GetEffectiveArmor(2));
			}

			// Token: 0x06004ED3 RID: 20179 RVA: 0x006D2695 File Offset: 0x006D0895
			private static int TryGetType(Item item)
			{
				if (item != null)
				{
					return item.type;
				}
				return 0;
			}

			// Token: 0x06004ED4 RID: 20180 RVA: 0x006D26A2 File Offset: 0x006D08A2
			public int GetPart(ArmorSetBonus.PartType part)
			{
				switch (part)
				{
				case ArmorSetBonus.PartType.Head:
					return this.HeadItem;
				case ArmorSetBonus.PartType.Body:
					return this.BodyItem;
				case ArmorSetBonus.PartType.Legs:
					return this.LegItem;
				default:
					return 0;
				}
			}

			// Token: 0x04007649 RID: 30281
			public int HeadItem;

			// Token: 0x0400764A RID: 30282
			public int BodyItem;

			// Token: 0x0400764B RID: 30283
			public int LegItem;
		}

		// Token: 0x02000A6B RID: 2667
		public struct QueryResult
		{
			// Token: 0x170005AE RID: 1454
			// (get) Token: 0x06004ED5 RID: 20181 RVA: 0x006D26D0 File Offset: 0x006D08D0
			public bool Complete
			{
				get
				{
					return this.ItemsNeeded == this.ItemsFound;
				}
			}

			// Token: 0x0400764C RID: 30284
			public int ItemsNeeded;

			// Token: 0x0400764D RID: 30285
			public int ItemsFound;
		}

		// Token: 0x02000A6C RID: 2668
		private class SetBonusDisplayStringSubstitutes
		{
			// Token: 0x170005AF RID: 1455
			// (get) Token: 0x06004ED6 RID: 20182 RVA: 0x006D26E0 File Offset: 0x006D08E0
			// (set) Token: 0x06004ED7 RID: 20183 RVA: 0x006D26E8 File Offset: 0x006D08E8
			public int Numerator { get; set; }

			// Token: 0x170005B0 RID: 1456
			// (get) Token: 0x06004ED8 RID: 20184 RVA: 0x006D26F1 File Offset: 0x006D08F1
			// (set) Token: 0x06004ED9 RID: 20185 RVA: 0x006D26F9 File Offset: 0x006D08F9
			public int Denominator { get; set; }

			// Token: 0x170005B1 RID: 1457
			// (get) Token: 0x06004EDA RID: 20186 RVA: 0x006D2702 File Offset: 0x006D0902
			// (set) Token: 0x06004EDB RID: 20187 RVA: 0x006D270A File Offset: 0x006D090A
			public LocalizedText Description { get; set; }
		}

		// Token: 0x02000A6D RID: 2669
		public class Builder
		{
			// Token: 0x06004EDD RID: 20189 RVA: 0x006D2713 File Offset: 0x006D0913
			public Builder(ArmorSetBonus.ArmorSetEffect effect, string textKey, ArmorSetBonus.PartType primaryPart)
			{
				this.Effect = effect;
				this.TextKey = textKey;
				this.PrimaryPart = primaryPart;
			}

			// Token: 0x06004EDE RID: 20190 RVA: 0x006D273C File Offset: 0x006D093C
			public ArmorSetBonus.Builder Set(int head, int body, int legs)
			{
				this._sets.Add(new ArmorSetBonus.Builder.Parts
				{
					Head = head,
					Body = body,
					Legs = legs
				});
				return this;
			}

			// Token: 0x06004EDF RID: 20191 RVA: 0x006D2778 File Offset: 0x006D0978
			public ArmorSetBonus.Builder Set(int[] headOptions, int[] bodyOptions, int[] legsOptions)
			{
				if (headOptions == null)
				{
					headOptions = new int[1];
				}
				if (bodyOptions == null)
				{
					bodyOptions = new int[1];
				}
				if (legsOptions == null)
				{
					legsOptions = new int[1];
				}
				foreach (int head in headOptions)
				{
					foreach (int body in bodyOptions)
					{
						foreach (int legs in legsOptions)
						{
							this.Set(head, body, legs);
						}
					}
				}
				return this;
			}

			// Token: 0x06004EE0 RID: 20192 RVA: 0x006D2800 File Offset: 0x006D0A00
			public void Add()
			{
				foreach (ArmorSetBonus.Builder.Parts parts in this._sets)
				{
					ArmorSetBonuses.All.Add(new ArmorSetBonus
					{
						Effect = this.Effect,
						Description = Language.GetText(this.TextKey),
						Head = parts.Head,
						Body = parts.Body,
						Legs = parts.Legs,
						PrimaryPart = this.PrimaryPart
					});
				}
			}

			// Token: 0x04007651 RID: 30289
			private ArmorSetBonus.ArmorSetEffect Effect;

			// Token: 0x04007652 RID: 30290
			private string TextKey;

			// Token: 0x04007653 RID: 30291
			private ArmorSetBonus.PartType PrimaryPart;

			// Token: 0x04007654 RID: 30292
			private List<ArmorSetBonus.Builder.Parts> _sets = new List<ArmorSetBonus.Builder.Parts>();

			// Token: 0x02000A6E RID: 2670
			private struct Parts
			{
				// Token: 0x04007655 RID: 30293
				public int Head;

				// Token: 0x04007656 RID: 30294
				public int Body;

				// Token: 0x04007657 RID: 30295
				public int Legs;
			}
		}
	}
}
