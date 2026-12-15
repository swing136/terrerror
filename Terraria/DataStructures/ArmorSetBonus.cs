using System;
using System.Collections.Generic;
using Terraria.Localization;

namespace Terraria.DataStructures
{
	// Token: 0x02000A6E RID: 2670
	public class ArmorSetBonus
	{
		// Token: 0x06004EFE RID: 20222 RVA: 0x006D4BFB File Offset: 0x006D2DFB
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

		// Token: 0x06004EFF RID: 20223 RVA: 0x006D4C2C File Offset: 0x006D2E2C
		public ArmorSetBonus.QueryResult QueryCount(ArmorSetBonus.QueryContext context)
		{
			ArmorSetBonus.QueryResult result = default(ArmorSetBonus.QueryResult);
			this.TryCounting(context.HeadItem, this.Head, ref result.ItemsFound, ref result.ItemsNeeded);
			this.TryCounting(context.BodyItem, this.Body, ref result.ItemsFound, ref result.ItemsNeeded);
			this.TryCounting(context.LegItem, this.Legs, ref result.ItemsFound, ref result.ItemsNeeded);
			return result;
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x006D4CA2 File Offset: 0x006D2EA2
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

		// Token: 0x06004F01 RID: 20225 RVA: 0x006D4CBC File Offset: 0x006D2EBC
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

		// Token: 0x06004F02 RID: 20226 RVA: 0x006D4D0C File Offset: 0x006D2F0C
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

		// Token: 0x06004F03 RID: 20227 RVA: 0x006D4D7E File Offset: 0x006D2F7E
		public static ArmorSetBonus.Builder Create(ArmorSetBonus.ArmorSetEffect effect, string textKey, ArmorSetBonus.PartType primaryPart = ArmorSetBonus.PartType.None)
		{
			return new ArmorSetBonus.Builder(effect, textKey, primaryPart);
		}

		// Token: 0x04007656 RID: 30294
		public ArmorSetBonus.ArmorSetEffect Effect;

		// Token: 0x04007657 RID: 30295
		public LocalizedText Description;

		// Token: 0x04007658 RID: 30296
		public int Head;

		// Token: 0x04007659 RID: 30297
		public int Body;

		// Token: 0x0400765A RID: 30298
		public int Legs;

		// Token: 0x0400765B RID: 30299
		public ArmorSetBonus.PartType PrimaryPart;

		// Token: 0x0400765C RID: 30300
		private static LocalizedText ItemSetBonusEquipped = Language.GetText("UI.ItemSetBonusEquipped");

		// Token: 0x0400765D RID: 30301
		private static LocalizedText ItemSetBonusGeneral = Language.GetText("UI.ItemSetBonusGeneral");

		// Token: 0x0400765E RID: 30302
		private static LocalizedText[] ItemSetBonusDecidedBy = new LocalizedText[]
		{
			null,
			Language.GetText("UI.ItemSetBonusDecidedByHead"),
			Language.GetText("UI.ItemSetBonusDecidedByBody"),
			Language.GetText("UI.ItemSetBonusDecidedByLegs")
		};

		// Token: 0x02000A6F RID: 2671
		// (Invoke) Token: 0x06004F07 RID: 20231
		public delegate void ArmorSetEffect(Player player);

		// Token: 0x02000A70 RID: 2672
		public enum PartType
		{
			// Token: 0x04007660 RID: 30304
			None,
			// Token: 0x04007661 RID: 30305
			Head,
			// Token: 0x04007662 RID: 30306
			Body,
			// Token: 0x04007663 RID: 30307
			Legs
		}

		// Token: 0x02000A71 RID: 2673
		public struct QueryContext
		{
			// Token: 0x06004F0A RID: 20234 RVA: 0x006D4DE5 File Offset: 0x006D2FE5
			public QueryContext(Player player)
			{
				this.HeadItem = ArmorSetBonus.QueryContext.TryGetType(player.GetEffectiveArmor(0));
				this.BodyItem = ArmorSetBonus.QueryContext.TryGetType(player.GetEffectiveArmor(1));
				this.LegItem = ArmorSetBonus.QueryContext.TryGetType(player.GetEffectiveArmor(2));
			}

			// Token: 0x06004F0B RID: 20235 RVA: 0x006D4E1D File Offset: 0x006D301D
			private static int TryGetType(Item item)
			{
				if (item != null)
				{
					return item.type;
				}
				return 0;
			}

			// Token: 0x06004F0C RID: 20236 RVA: 0x006D4E2A File Offset: 0x006D302A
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

			// Token: 0x04007664 RID: 30308
			public int HeadItem;

			// Token: 0x04007665 RID: 30309
			public int BodyItem;

			// Token: 0x04007666 RID: 30310
			public int LegItem;
		}

		// Token: 0x02000A72 RID: 2674
		public struct QueryResult
		{
			// Token: 0x170005B3 RID: 1459
			// (get) Token: 0x06004F0D RID: 20237 RVA: 0x006D4E58 File Offset: 0x006D3058
			public bool Complete
			{
				get
				{
					return this.ItemsNeeded == this.ItemsFound;
				}
			}

			// Token: 0x04007667 RID: 30311
			public int ItemsNeeded;

			// Token: 0x04007668 RID: 30312
			public int ItemsFound;
		}

		// Token: 0x02000A73 RID: 2675
		private class SetBonusDisplayStringSubstitutes
		{
			// Token: 0x170005B4 RID: 1460
			// (get) Token: 0x06004F0E RID: 20238 RVA: 0x006D4E68 File Offset: 0x006D3068
			// (set) Token: 0x06004F0F RID: 20239 RVA: 0x006D4E70 File Offset: 0x006D3070
			public int Numerator { get; set; }

			// Token: 0x170005B5 RID: 1461
			// (get) Token: 0x06004F10 RID: 20240 RVA: 0x006D4E79 File Offset: 0x006D3079
			// (set) Token: 0x06004F11 RID: 20241 RVA: 0x006D4E81 File Offset: 0x006D3081
			public int Denominator { get; set; }

			// Token: 0x170005B6 RID: 1462
			// (get) Token: 0x06004F12 RID: 20242 RVA: 0x006D4E8A File Offset: 0x006D308A
			// (set) Token: 0x06004F13 RID: 20243 RVA: 0x006D4E92 File Offset: 0x006D3092
			public LocalizedText Description { get; set; }
		}

		// Token: 0x02000A74 RID: 2676
		public class Builder
		{
			// Token: 0x06004F15 RID: 20245 RVA: 0x006D4E9B File Offset: 0x006D309B
			public Builder(ArmorSetBonus.ArmorSetEffect effect, string textKey, ArmorSetBonus.PartType primaryPart)
			{
				this.Effect = effect;
				this.TextKey = textKey;
				this.PrimaryPart = primaryPart;
			}

			// Token: 0x06004F16 RID: 20246 RVA: 0x006D4EC4 File Offset: 0x006D30C4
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

			// Token: 0x06004F17 RID: 20247 RVA: 0x006D4F00 File Offset: 0x006D3100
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

			// Token: 0x06004F18 RID: 20248 RVA: 0x006D4F88 File Offset: 0x006D3188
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

			// Token: 0x0400766C RID: 30316
			private ArmorSetBonus.ArmorSetEffect Effect;

			// Token: 0x0400766D RID: 30317
			private string TextKey;

			// Token: 0x0400766E RID: 30318
			private ArmorSetBonus.PartType PrimaryPart;

			// Token: 0x0400766F RID: 30319
			private List<ArmorSetBonus.Builder.Parts> _sets = new List<ArmorSetBonus.Builder.Parts>();

			// Token: 0x02000A75 RID: 2677
			private struct Parts
			{
				// Token: 0x04007670 RID: 30320
				public int Head;

				// Token: 0x04007671 RID: 30321
				public int Body;

				// Token: 0x04007672 RID: 30322
				public int Legs;
			}
		}
	}
}
