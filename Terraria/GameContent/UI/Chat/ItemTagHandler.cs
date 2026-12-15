using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020007A2 RID: 1954
	public class ItemTagHandler : ITagHandler
	{
		// Token: 0x06003C18 RID: 15384 RVA: 0x00609BA8 File Offset: 0x00607DA8
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			Item item = new Item();
			int type;
			if (int.TryParse(text, out type))
			{
				item.SetDefaults(type, null);
			}
			if (item.type <= 0)
			{
				return new TextSnippet(text);
			}
			item.stack = 1;
			if (options != null)
			{
				string[] array = options.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Length != 0)
					{
						char c = array[i][0];
						int value2;
						if (c != 'p')
						{
							int value;
							if ((c == 's' || c == 'x') && int.TryParse(array[i].Substring(1), out value))
							{
								item.stack = Utils.Clamp<int>(value, 1, item.maxStack);
							}
						}
						else if (int.TryParse(array[i].Substring(1), out value2))
						{
							item.Prefix((int)((byte)Utils.Clamp<int>(value2, 0, PrefixID.Count)));
						}
					}
				}
			}
			return new ItemTagHandler.ItemSnippet(item);
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x00609C88 File Offset: 0x00607E88
		public static string GenerateTag(Item I)
		{
			string text = "[i";
			bool flag = false;
			if (I.prefix != 0)
			{
				text = text + (flag ? ",p" : "/p") + I.prefix;
				flag = true;
			}
			if (I.stack != 1)
			{
				text = text + (flag ? ",s" : "/s") + I.stack;
			}
			return string.Concat(new object[]
			{
				text,
				":",
				I.type,
				"]"
			});
		}

		// Token: 0x020007A3 RID: 1955
		private class ItemSnippet : TextSnippet
		{
			// Token: 0x06003C1B RID: 15387 RVA: 0x00609D24 File Offset: 0x00607F24
			public ItemSnippet(Item item) : base("")
			{
				this._item = item;
				this.Color = ItemRarity.GetColor(item.rare);
				string str = "";
				if (item.stack > 1)
				{
					str = " (" + item.stack + ")";
				}
				this.Text = "[" + item.AffixName() + str + "]";
				this.CheckForHover = true;
				this.DeleteWhole = true;
			}

			// Token: 0x06003C1C RID: 15388 RVA: 0x00609DA8 File Offset: 0x00607FA8
			public override void OnHover()
			{
				Main.HoverItem = this._item.Clone();
				Main.instance.MouseText(this._item.Name, this._item.rare, 0, -1, -1, -1, -1, 0);
			}

			// Token: 0x06003C1D RID: 15389 RVA: 0x00609DEC File Offset: 0x00607FEC
			public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default(Vector2), Color color = default(Color), float scale = 1f)
			{
				if (Main.netMode != 2 && !Main.dedServ)
				{
					Main.instance.LoadItem(this._item.type);
				}
				scale *= 0.75f;
				if (!justCheckingString && color != Color.Black)
				{
					float inventoryScale = Main.inventoryScale;
					Main.inventoryScale = scale;
					ItemSlot.Draw(spriteBatch, ref this._item, 14, position - new Vector2(10f) * Main.inventoryScale, Color.White);
					Main.inventoryScale = inventoryScale;
				}
				size = new Vector2(32f) * scale;
				return true;
			}

			// Token: 0x040068E6 RID: 26854
			private Item _item;
		}
	}
}
