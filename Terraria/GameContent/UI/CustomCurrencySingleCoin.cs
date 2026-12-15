using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI
{
	// Token: 0x02000786 RID: 1926
	public class CustomCurrencySingleCoin : CustomCurrencySystem
	{
		// Token: 0x06003B90 RID: 15248 RVA: 0x00604A0C File Offset: 0x00602C0C
		public CustomCurrencySingleCoin(int coinItemID, long currencyCap)
		{
			base.Include(coinItemID, 1);
			base.SetCurrencyCap(currencyCap);
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x00604A58 File Offset: 0x00602C58
		public override bool TryPurchasing(long price, List<Item[]> inv, List<Point> slotCoins, List<Point> slotsEmpty, List<Point> slotEmptyBank, List<Point> slotEmptyBank2, List<Point> slotEmptyBank3, List<Point> slotEmptyBank4)
		{
			List<Tuple<Point, Item>> cache = base.ItemCacheCreate(inv);
			long num = price;
			for (int i = 0; i < slotCoins.Count; i++)
			{
				Point point = slotCoins[i];
				long num2 = num;
				if ((long)inv[point.X][point.Y].stack < num2)
				{
					num2 = (long)inv[point.X][point.Y].stack;
				}
				num -= num2;
				inv[point.X][point.Y].stack -= (int)num2;
				if (inv[point.X][point.Y].stack == 0)
				{
					switch (point.X)
					{
					case 0:
						slotsEmpty.Add(point);
						break;
					case 1:
						slotEmptyBank.Add(point);
						break;
					case 2:
						slotEmptyBank2.Add(point);
						break;
					case 3:
						slotEmptyBank3.Add(point);
						break;
					case 4:
						slotEmptyBank4.Add(point);
						break;
					}
					slotCoins.Remove(point);
					i--;
				}
				if (num == 0L)
				{
					break;
				}
			}
			if (num != 0L)
			{
				base.ItemCacheRestore(cache, inv);
				return false;
			}
			return true;
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x00604B7C File Offset: 0x00602D7C
		public override void DrawSavingsMoney(SpriteBatch sb, string text, float shopx, float shopy, long totalCoins, bool horizontal = false)
		{
			int num = this._valuePerUnit.Keys.ElementAt(0);
			Main.instance.LoadItem(num);
			Texture2D value = TextureAssets.Item[num].Value;
			CoinSlot.CoinDrawState coinDrawState = default(CoinSlot.CoinDrawState);
			coinDrawState.coinAnimFrame = 0;
			coinDrawState.coinYOffset = 0f;
			coinDrawState.stackTextScale = 1f;
			CoinSlot.UpdateCustom(num, (int)totalCoins, out coinDrawState);
			if (horizontal)
			{
				Vector2 vector = new Vector2(shopx + ChatManager.GetStringSize(FontAssets.MouseText.Value, text, Vector2.One, -1f).X + 45f, shopy + 50f - coinDrawState.coinYOffset);
				sb.Draw(value, vector, null, Color.White, 0f, value.Size() / 2f, this.CurrencyDrawScale, SpriteEffects.None, 0f);
				Utils.DrawBorderStringFourWay(sb, FontAssets.ItemStack.Value, totalCoins.ToString(), vector.X - 11f, vector.Y, Color.White, Color.Black, new Vector2(0.3f), 0.75f * coinDrawState.stackTextScale);
				return;
			}
			int num2 = (totalCoins > 99L) ? -6 : 0;
			sb.Draw(value, new Vector2(shopx + 11f, shopy + 75f - coinDrawState.coinYOffset), null, Color.White, 0f, value.Size() / 2f, this.CurrencyDrawScale, SpriteEffects.None, 0f);
			Utils.DrawBorderStringFourWay(sb, FontAssets.ItemStack.Value, totalCoins.ToString(), shopx + (float)num2, shopy + 75f, Color.White, Color.Black, new Vector2(0.3f), 0.75f * coinDrawState.stackTextScale);
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x00604D58 File Offset: 0x00602F58
		public override void GetPriceText(string[] lines, ref int currentLine, long price)
		{
			Color color = this.CurrencyTextColor * ((float)Main.mouseTextColor / 255f);
			int num = currentLine;
			currentLine = num + 1;
			lines[num] = string.Format("[c/{0:X2}{1:X2}{2:X2}:{3} {4} {5}]", new object[]
			{
				color.R,
				color.G,
				color.B,
				Lang.tip[50].Value,
				price,
				Language.GetTextValue(this.CurrencyTextKey)
			});
		}

		// Token: 0x040067F8 RID: 26616
		public float CurrencyDrawScale = 0.8f;

		// Token: 0x040067F9 RID: 26617
		public string CurrencyTextKey = "Currency.DefenderMedals_PriceText";

		// Token: 0x040067FA RID: 26618
		public Color CurrencyTextColor = new Color(240, 100, 120);
	}
}
