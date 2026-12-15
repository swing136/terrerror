using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Steamworks;
using Terraria.Social;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x0200079A RID: 1946
	public class GlyphTagHandler : ITagHandler
	{
		// Token: 0x06003C01 RID: 15361 RVA: 0x006094DD File Offset: 0x006076DD
		public static TextSnippet GetGlyph(string keyName)
		{
			return new GlyphTagHandler.GlyphSnippet(keyName);
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x006094E8 File Offset: 0x006076E8
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			int num;
			if (!int.TryParse(text, out num) || num >= 26)
			{
				return new TextSnippet(text);
			}
			return new GlyphTagHandler.GlyphSnippet(num)
			{
				DeleteWhole = true,
				Text = "[g:" + num + "]"
			};
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x00609534 File Offset: 0x00607734
		public static string GenerateTag(int index)
		{
			string text = "[g";
			return string.Concat(new object[]
			{
				text,
				":",
				index,
				"]"
			});
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x00609574 File Offset: 0x00607774
		public static string GenerateTag(string keyname)
		{
			int index;
			if (GlyphTagHandler.GlyphIndexes.TryGetValue(keyname, out index))
			{
				return GlyphTagHandler.GenerateTag(index);
			}
			return keyname;
		}

		// Token: 0x040068DC RID: 26844
		private const int GlyphsPerLine = 25;

		// Token: 0x040068DD RID: 26845
		private const int MaxGlyphs = 26;

		// Token: 0x040068DE RID: 26846
		public static float GlyphsScale = 1f;

		// Token: 0x040068DF RID: 26847
		public static Vector2 GlyphsOffset = Vector2.Zero;

		// Token: 0x040068E0 RID: 26848
		public const int DefaultGlyphStyle = -1;

		// Token: 0x040068E1 RID: 26849
		public static int GlyphStyle = -1;

		// Token: 0x040068E2 RID: 26850
		private static Dictionary<string, int> GlyphIndexes = new Dictionary<string, int>
		{
			{
				Buttons.A.ToString(),
				0
			},
			{
				Buttons.B.ToString(),
				1
			},
			{
				Buttons.Back.ToString(),
				4
			},
			{
				Buttons.DPadDown.ToString(),
				15
			},
			{
				Buttons.DPadLeft.ToString(),
				14
			},
			{
				Buttons.DPadRight.ToString(),
				13
			},
			{
				Buttons.DPadUp.ToString(),
				16
			},
			{
				Buttons.LeftShoulder.ToString(),
				6
			},
			{
				Buttons.LeftStick.ToString(),
				10
			},
			{
				Buttons.LeftThumbstickDown.ToString(),
				20
			},
			{
				Buttons.LeftThumbstickLeft.ToString(),
				17
			},
			{
				Buttons.LeftThumbstickRight.ToString(),
				18
			},
			{
				Buttons.LeftThumbstickUp.ToString(),
				19
			},
			{
				Buttons.LeftTrigger.ToString(),
				8
			},
			{
				Buttons.RightShoulder.ToString(),
				7
			},
			{
				Buttons.RightStick.ToString(),
				11
			},
			{
				Buttons.RightThumbstickDown.ToString(),
				24
			},
			{
				Buttons.RightThumbstickLeft.ToString(),
				21
			},
			{
				Buttons.RightThumbstickRight.ToString(),
				22
			},
			{
				Buttons.RightThumbstickUp.ToString(),
				23
			},
			{
				Buttons.RightTrigger.ToString(),
				9
			},
			{
				Buttons.Start.ToString(),
				5
			},
			{
				Buttons.X.ToString(),
				2
			},
			{
				Buttons.Y.ToString(),
				3
			},
			{
				"RightStickAxis",
				12
			},
			{
				"LR",
				25
			}
		};

		// Token: 0x0200079B RID: 1947
		public class GlyphXboxTagHandler : ITagHandler
		{
			// Token: 0x06003C07 RID: 15367 RVA: 0x0060984C File Offset: 0x00607A4C
			TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
			{
				int num;
				if (!int.TryParse(text, out num) || num >= 26)
				{
					return new TextSnippet(text);
				}
				return new GlyphTagHandler.GlyphSnippet(num)
				{
					ForcedStyle = 0,
					DeleteWhole = true,
					Text = "[gx:" + num + "]"
				};
			}
		}

		// Token: 0x0200079C RID: 1948
		public class GlyphPSTagHandler : ITagHandler
		{
			// Token: 0x06003C09 RID: 15369 RVA: 0x006098A0 File Offset: 0x00607AA0
			TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
			{
				int num;
				if (!int.TryParse(text, out num) || num >= 26)
				{
					return new TextSnippet(text);
				}
				return new GlyphTagHandler.GlyphSnippet(num)
				{
					ForcedStyle = 1,
					DeleteWhole = true,
					Text = "[gp:" + num + "]"
				};
			}
		}

		// Token: 0x0200079D RID: 1949
		public class GlyphSwitchTagHandler : ITagHandler
		{
			// Token: 0x06003C0B RID: 15371 RVA: 0x006098F4 File Offset: 0x00607AF4
			TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
			{
				int num;
				if (!int.TryParse(text, out num) || num >= 26)
				{
					return new TextSnippet(text);
				}
				return new GlyphTagHandler.GlyphSnippet(num)
				{
					ForcedStyle = 2,
					DeleteWhole = true,
					Text = "[gn:" + num + "]"
				};
			}
		}

		// Token: 0x0200079E RID: 1950
		public class GlyphSnippet : TextSnippet
		{
			// Token: 0x06003C0D RID: 15373 RVA: 0x00609946 File Offset: 0x00607B46
			public GlyphSnippet(int index) : base("")
			{
				this._glyphIndex = index;
				this.Color = Color.White;
			}

			// Token: 0x06003C0E RID: 15374 RVA: 0x0060996C File Offset: 0x00607B6C
			public GlyphSnippet(string keyName) : base("")
			{
				GlyphTagHandler.GlyphIndexes.TryGetValue(keyName, out this._glyphIndex);
				this.Color = Color.White;
			}

			// Token: 0x06003C0F RID: 15375 RVA: 0x006099A0 File Offset: 0x00607BA0
			private static int GetAutoRow()
			{
				if (SocialAPI.Mode != SocialMode.Steam)
				{
					return 0;
				}
				SteamInput.RunFrame(true);
				int result = 0;
				InputHandle_t controllerForGamepadIndex = SteamInput.GetControllerForGamepadIndex(0);
				if (controllerForGamepadIndex.m_InputHandle != 0UL)
				{
					switch (SteamInput.GetInputTypeForHandle(controllerForGamepadIndex))
					{
					case 5:
					case 12:
					case 13:
						result = 1;
						break;
					case 8:
					case 9:
					case 10:
						result = 2;
						break;
					}
				}
				return result;
			}

			// Token: 0x06003C10 RID: 15376 RVA: 0x00609A0C File Offset: 0x00607C0C
			public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default(Vector2), Color color = default(Color), float scale = 1f)
			{
				scale *= GlyphTagHandler.GlyphsScale;
				if (!justCheckingString && color != Color.Black)
				{
					int num = this.ForcedStyle;
					if (num == -1)
					{
						num = GlyphTagHandler.GlyphStyle;
					}
					if (num == -1)
					{
						num = GlyphTagHandler.GlyphSnippet.GetAutoRow();
					}
					int frameX = this._glyphIndex;
					int glyphIndex = this._glyphIndex;
					if (glyphIndex == 25)
					{
						frameX = ((Main.GlobalTimeWrappedHourly % 0.6f < 0.3f) ? 17 : 18);
					}
					Texture2D value = TextureAssets.TextGlyph[0].Value;
					spriteBatch.Draw(value, position + GlyphTagHandler.GlyphsOffset, new Rectangle?(value.Frame(25, 3, frameX, num, 0, 0)), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
				}
				size = new Vector2(26f) * scale;
				return true;
			}

			// Token: 0x040068E3 RID: 26851
			public int ForcedStyle = -1;

			// Token: 0x040068E4 RID: 26852
			private int _glyphIndex;
		}
	}
}
