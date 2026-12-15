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
	// Token: 0x020006BC RID: 1724
	public class GlyphTagHandler : ITagHandler
	{
		// Token: 0x06003C54 RID: 15444 RVA: 0x00620539 File Offset: 0x0061E739
		public static TextSnippet GetGlyph(string keyName)
		{
			return new GlyphTagHandler.GlyphSnippet(keyName);
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x00620544 File Offset: 0x0061E744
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

		// Token: 0x06003C56 RID: 15446 RVA: 0x00620590 File Offset: 0x0061E790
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

		// Token: 0x06003C57 RID: 15447 RVA: 0x006205D0 File Offset: 0x0061E7D0
		public static string GenerateTag(string keyname)
		{
			int index;
			if (GlyphTagHandler.GlyphIndexes.TryGetValue(keyname, out index))
			{
				return GlyphTagHandler.GenerateTag(index);
			}
			return keyname;
		}

		// Token: 0x04006AD7 RID: 27351
		private const int GlyphsPerLine = 25;

		// Token: 0x04006AD8 RID: 27352
		private const int MaxGlyphs = 26;

		// Token: 0x04006AD9 RID: 27353
		public static float GlyphsScale = 1f;

		// Token: 0x04006ADA RID: 27354
		public static Vector2 GlyphsOffset = Vector2.Zero;

		// Token: 0x04006ADB RID: 27355
		public const int DefaultGlyphStyle = -1;

		// Token: 0x04006ADC RID: 27356
		public static int GlyphStyle = -1;

		// Token: 0x04006ADD RID: 27357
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

		// Token: 0x020006BD RID: 1725
		public class GlyphXboxTagHandler : ITagHandler
		{
			// Token: 0x06003C5A RID: 15450 RVA: 0x006208A8 File Offset: 0x0061EAA8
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

		// Token: 0x020006BE RID: 1726
		public class GlyphPSTagHandler : ITagHandler
		{
			// Token: 0x06003C5C RID: 15452 RVA: 0x006208FC File Offset: 0x0061EAFC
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

		// Token: 0x020006BF RID: 1727
		public class GlyphSwitchTagHandler : ITagHandler
		{
			// Token: 0x06003C5E RID: 15454 RVA: 0x00620950 File Offset: 0x0061EB50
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

		// Token: 0x020006C0 RID: 1728
		public class GlyphSnippet : TextSnippet
		{
			// Token: 0x06003C60 RID: 15456 RVA: 0x006209A2 File Offset: 0x0061EBA2
			public GlyphSnippet(int index) : base("")
			{
				this._glyphIndex = index;
				this.Color = Color.White;
			}

			// Token: 0x06003C61 RID: 15457 RVA: 0x006209C8 File Offset: 0x0061EBC8
			public GlyphSnippet(string keyName) : base("")
			{
				GlyphTagHandler.GlyphIndexes.TryGetValue(keyName, out this._glyphIndex);
				this.Color = Color.White;
			}

			// Token: 0x06003C62 RID: 15458 RVA: 0x006209FC File Offset: 0x0061EBFC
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

			// Token: 0x06003C63 RID: 15459 RVA: 0x00620A68 File Offset: 0x0061EC68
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

			// Token: 0x04006ADE RID: 27358
			public int ForcedStyle = -1;

			// Token: 0x04006ADF RID: 27359
			private int _glyphIndex;
		}
	}
}
