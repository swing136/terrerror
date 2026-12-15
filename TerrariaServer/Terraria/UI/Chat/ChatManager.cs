using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.Chat;
using Terraria.GameContent.UI.Chat;
using Terraria.Graphics;
using Terraria.Localization;
using Terraria.Testing.ChatCommands;

namespace Terraria.UI.Chat
{
	// Token: 0x02000252 RID: 594
	public static class ChatManager
	{
		// Token: 0x06001F0E RID: 7950 RVA: 0x00522640 File Offset: 0x00520840
		public static Color WaveColor(Color color)
		{
			float num = (float)Main.mouseTextColor / 255f;
			color = Color.Lerp(color, Color.Black, 1f - num);
			color.A = Main.mouseTextColor;
			return color;
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x0052267C File Offset: 0x0052087C
		public static void ConvertNormalSnippets(List<TextSnippet> snippets)
		{
			for (int i = 0; i < snippets.Count; i++)
			{
				TextSnippet textSnippet = snippets[i];
				if (textSnippet.GetType() == typeof(TextSnippet))
				{
					snippets[i] = new PlainTagHandler.PlainSnippet(textSnippet.Text, textSnippet.Color);
				}
			}
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x005226D4 File Offset: 0x005208D4
		public static void Register<T>(params string[] names) where T : ITagHandler, new()
		{
			T t = Activator.CreateInstance<T>();
			for (int i = 0; i < names.Length; i++)
			{
				ChatManager._handlers[names[i].ToLower()] = t;
			}
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x00522710 File Offset: 0x00520910
		private static ITagHandler GetHandler(string tagName)
		{
			string key = tagName.ToLower();
			if (ChatManager._handlers.ContainsKey(key))
			{
				return ChatManager._handlers[key];
			}
			return null;
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0052273E File Offset: 0x0052093E
		public static bool MayNeedParsing(string text)
		{
			return text.IndexOf('\r') >= 0 || ChatManager.Regexes.Format.IsMatch(text);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x00522758 File Offset: 0x00520958
		public static List<TextSnippet> ParseMessage(string text, Color baseColor)
		{
			text = text.Replace("\r", "");
			MatchCollection matchCollection = ChatManager.Regexes.Format.Matches(text);
			List<TextSnippet> list = new List<TextSnippet>();
			int num = 0;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				if (match.Index > num)
				{
					list.Add(new TextSnippet(text.Substring(num, match.Index - num), baseColor));
				}
				num = match.Index + match.Length;
				string value = match.Groups["tag"].Value;
				string text2 = match.Groups["text"].Value.Replace("\\]", "]");
				string value2 = match.Groups["options"].Value;
				ITagHandler handler = ChatManager.GetHandler(value);
				if (handler != null)
				{
					list.Add(handler.Parse(text2, baseColor, value2));
					list[list.Count - 1].TextOriginal = match.ToString();
				}
				else
				{
					list.Add(new TextSnippet(text2, baseColor));
				}
			}
			if (text.Length > num)
			{
				list.Add(new TextSnippet(text.Substring(num, text.Length - num), baseColor));
			}
			return list;
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x005228C4 File Offset: 0x00520AC4
		public static bool AddChatText(DynamicSpriteFont font, string text, Vector2 baseScale)
		{
			int num = Main.screenWidth - 330;
			if (ChatManager.GetStringSize(font, Main.chatText + text, baseScale, -1f).X > (float)num)
			{
				return false;
			}
			Main.chatText += text;
			return true;
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x00522916 File Offset: 0x00520B16
		public static IEnumerable<PositionedSnippet> LayoutSnippets(DynamicSpriteFont font, IEnumerable<TextSnippet> snippets, Vector2 scale, float maxWidth = -1f)
		{
			int line = 0;
			Vector2 pos = Vector2.Zero;
			float uniqueDrawScale = Math.Min(scale.X, scale.Y);
			int i = 0;
			foreach (TextSnippet snippet in snippets)
			{
				Vector2 size;
				int num;
				if (snippet.UniqueDraw(true, out size, null, default(Vector2), default(Color), uniqueDrawScale))
				{
					if (maxWidth >= 0f && pos.X + size.X > maxWidth)
					{
						pos.X = 0f;
						pos.Y += (float)font.LineSpacing * scale.Y;
						num = line;
						line = num + 1;
					}
					yield return new PositionedSnippet(snippet, i, line, pos, size);
					pos.X += size.X;
				}
				else
				{
					string text = font.CreateWrappedText(snippet.Text, scale.X, maxWidth, pos.X, Language.ActiveCulture.CultureInfo);
					int num2 = 0;
					for (;;)
					{
						int sep = text.IndexOf('\n', num2);
						int num3 = ((sep < 0) ? text.Length : sep) - num2;
						if (num3 > 0)
						{
							string text2 = text.Substring(num2, num3);
							size = font.MeasureString(text2) * scale;
							yield return new PositionedSnippet(snippet.CopyMorph(text2), i, line, pos, size);
							pos.X += size.X;
						}
						if (sep < 0)
						{
							break;
						}
						pos.X = 0f;
						pos.Y += (float)font.LineSpacing * scale.Y;
						num = line;
						line = num + 1;
						num2 = sep + 1;
					}
					text = null;
				}
				num = i;
				i = num + 1;
				size = default(Vector2);
				snippet = null;
			}
			IEnumerator<TextSnippet> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0052293B File Offset: 0x00520B3B
		public static Vector2 GetStringSize(DynamicSpriteFont font, string text, Vector2 baseScale, float maxWidth = -1f)
		{
			return ChatManager.GetStringSize(font, ChatManager.ParseMessage(text, Color.White), baseScale, maxWidth);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x00522950 File Offset: 0x00520B50
		public static Vector2 GetStringSize(DynamicSpriteFont font, IEnumerable<TextSnippet> snippets, Vector2 scale, float maxWidth = -1f)
		{
			return ChatManager.GetStringSize(ChatManager.LayoutSnippets(font, snippets, scale, maxWidth));
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x00522960 File Offset: 0x00520B60
		public static Vector2 GetStringSize(IEnumerable<PositionedSnippet> snippets)
		{
			Vector2 zero = Vector2.Zero;
			foreach (PositionedSnippet positionedSnippet in snippets)
			{
				zero.X = Math.Max(zero.X, positionedSnippet.Position.X + positionedSnippet.Size.X);
				zero.Y = Math.Max(zero.Y, positionedSnippet.Position.Y + positionedSnippet.Size.Y);
			}
			return zero;
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x005229FC File Offset: 0x00520BFC
		public static void DrawColorCodedStringShadow(SpriteBatch spriteBatch, DynamicSpriteFont font, List<PositionedSnippet> snippets, Vector2 position, Color shadowColor, float rotation, Vector2 origin, Vector2 scale, float spread = 2f)
		{
			for (int i = 0; i < ChatManager.ShadowDirections.Length; i++)
			{
				int num;
				ChatManager.DrawColorCodedString(spriteBatch, font, snippets, position + ChatManager.ShadowDirections[i] * spread, rotation, origin, scale, out num, new Color?(shadowColor));
			}
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x00522A4C File Offset: 0x00520C4C
		public static void DrawColorCodedString(SpriteBatch spriteBatch, DynamicSpriteFont font, IEnumerable<TextSnippet> snippets, Vector2 position, Color baseColor, float rotation, Vector2 origin, Vector2 scale, out int hoveredSnippet, float maxWidth = -1f, bool ignoreColors = false)
		{
			ChatManager.DrawColorCodedString(spriteBatch, font, ChatManager.LayoutSnippets(font, snippets, scale, maxWidth), position, rotation, origin, scale, out hoveredSnippet, ignoreColors ? new Color?(baseColor) : null);
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x00522A8C File Offset: 0x00520C8C
		public static void DrawColorCodedString(SpriteBatch spriteBatch, DynamicSpriteFont font, IEnumerable<TextSnippet> snippets, Vector2 position, float rotation, Vector2 origin, Vector2 scale, out int hoveredSnippet, float maxWidth = -1f)
		{
			ChatManager.DrawColorCodedString(spriteBatch, font, ChatManager.LayoutSnippets(font, snippets, scale, maxWidth), position, rotation, origin, scale, out hoveredSnippet, null);
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x00522AC0 File Offset: 0x00520CC0
		public static void DrawColorCodedString(SpriteBatch spriteBatch, DynamicSpriteFont font, IEnumerable<PositionedSnippet> snippets, Vector2 position, float rotation, Vector2 origin, Vector2 scale, out int hoveredSnippet, Color? colorOverride = null)
		{
			hoveredSnippet = -1;
			Vector2 vec = new Vector2((float)Main.mouseX, (float)Main.mouseY);
			float scale2 = Math.Min(scale.X, scale.Y);
			foreach (PositionedSnippet positionedSnippet in snippets)
			{
				Vector2 vector = position + positionedSnippet.Position;
				TextSnippet snippet = positionedSnippet.Snippet;
				Color color = (colorOverride != null) ? colorOverride.Value : snippet.GetVisibleColor();
				Vector2 vector2;
				if (!snippet.UniqueDraw(false, out vector2, spriteBatch, vector, color, scale2))
				{
					DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, font, snippet.Text, vector, color, rotation, origin, scale, SpriteEffects.None, 0f);
				}
				if (positionedSnippet.Snippet.CheckForHover && vec.Between(vector, vector + positionedSnippet.Size))
				{
					hoveredSnippet = positionedSnippet.OrigIndex;
				}
			}
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x00522BC0 File Offset: 0x00520DC0
		public static void DrawColorCodedStringWithShadow(SpriteBatch spriteBatch, DynamicSpriteFont font, TextSnippet[] snippets, Vector2 position, float rotation, Vector2 origin, Vector2 baseScale, out int hoveredSnippet, float maxWidth = -1f, float spread = 2f)
		{
			List<PositionedSnippet> snippets2 = ChatManager.LayoutSnippets(font, snippets, baseScale, maxWidth).ToList<PositionedSnippet>();
			ChatManager.DrawColorCodedStringShadow(spriteBatch, font, snippets2, position, Color.Black, rotation, origin, baseScale, spread);
			ChatManager.DrawColorCodedString(spriteBatch, font, snippets2, position, rotation, origin, baseScale, out hoveredSnippet, null);
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x00522C10 File Offset: 0x00520E10
		public static void DrawColorCodedStringWithShadow(SpriteBatch spriteBatch, DynamicSpriteFont font, TextSnippet[] snippets, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 baseScale, out int hoveredSnippet, float maxWidth = -1f, float spread = 2f)
		{
			List<PositionedSnippet> snippets2 = ChatManager.LayoutSnippets(font, snippets, baseScale, maxWidth).ToList<PositionedSnippet>();
			ChatManager.DrawColorCodedStringShadow(spriteBatch, font, snippets2, position, color.MultiplyRGBA(Color.Black), rotation, origin, baseScale, spread);
			ChatManager.DrawColorCodedString(spriteBatch, font, snippets2, position, rotation, origin, baseScale, out hoveredSnippet, new Color?(color));
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x00522C64 File Offset: 0x00520E64
		public static void DrawColorCodedStringShadow(SpriteBatch spriteBatch, DynamicSpriteFont font, string text, Vector2 position, Color baseColor, float rotation, Vector2 origin, Vector2 baseScale, float maxWidth = -1f, float spread = 2f)
		{
			for (int i = 0; i < ChatManager.ShadowDirections.Length; i++)
			{
				ChatManager.DrawColorCodedString(spriteBatch, font, text, position + ChatManager.ShadowDirections[i] * spread, baseColor, rotation, origin, baseScale, maxWidth, true);
			}
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x00522CB0 File Offset: 0x00520EB0
		public static Vector2 DrawColorCodedString(SpriteBatch spriteBatch, DynamicSpriteFont font, string text, Vector2 position, Color baseColor, float rotation, Vector2 origin, Vector2 baseScale, float maxWidth = -1f, bool ignoreColors = false)
		{
			Vector2 vector = position;
			Vector2 vector2 = vector;
			string[] array = text.Split(new char[]
			{
				'\n'
			});
			float x = font.MeasureString(" ").X;
			Color color = baseColor;
			float num = 1f;
			float num2 = 0f;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				foreach (string text2 in array2[i].Split(new char[]
				{
					':'
				}))
				{
					if (text2.StartsWith("sss"))
					{
						if (text2.StartsWith("sss1"))
						{
							if (!ignoreColors)
							{
								color = Color.Red;
							}
						}
						else if (text2.StartsWith("sss2"))
						{
							if (!ignoreColors)
							{
								color = Color.Blue;
							}
						}
						else if (text2.StartsWith("sssr") && !ignoreColors)
						{
							color = Color.White;
						}
					}
					else
					{
						string[] array4 = text2.Split(new char[]
						{
							' '
						});
						for (int k = 0; k < array4.Length; k++)
						{
							if (k != 0)
							{
								vector.X += x * baseScale.X * num;
							}
							if (maxWidth > 0f)
							{
								float num3 = font.MeasureString(array4[k]).X * baseScale.X * num;
								if (vector.X - position.X + num3 > maxWidth)
								{
									vector.X = position.X;
									vector.Y += (float)font.LineSpacing * num2 * baseScale.Y;
									vector2.Y = Math.Max(vector2.Y, vector.Y);
									num2 = 0f;
								}
							}
							if (num2 < num)
							{
								num2 = num;
							}
							DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, font, array4[k], vector, color, rotation, origin, baseScale * num, SpriteEffects.None, 0f);
							vector.X += font.MeasureString(array4[k]).X * baseScale.X * num;
							vector2.X = Math.Max(vector2.X, vector.X);
						}
					}
				}
				vector.X = position.X;
				vector.Y += (float)font.LineSpacing * num2 * baseScale.Y;
				vector2.Y = Math.Max(vector2.Y, vector.Y);
				num2 = 0f;
			}
			return vector2;
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x00522F38 File Offset: 0x00521138
		public static void DrawColorCodedStringWithShadow(SpriteBatch spriteBatch, DynamicSpriteFont font, string text, Vector2 position, Color baseColor, float rotation, Vector2 origin, Vector2 scale, float maxWidth = -1f, float spread = 2f)
		{
			Color color = baseColor.MultiplyRGBA(Color.Black);
			if (maxWidth < 0f && !ChatManager.MayNeedParsing(text))
			{
				foreach (Vector2 value in ChatManager.ShadowDirections)
				{
					DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, font, text, position + value * spread, color, rotation, origin, scale, SpriteEffects.None, 0f);
				}
				DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, font, text, position, baseColor, rotation, origin, scale, SpriteEffects.None, 0f);
				return;
			}
			List<TextSnippet> snippets = ChatManager.ParseMessage(text, baseColor);
			ChatManager.ConvertNormalSnippets(snippets);
			List<PositionedSnippet> snippets2 = ChatManager.LayoutSnippets(font, snippets, scale, maxWidth).ToList<PositionedSnippet>();
			ChatManager.DrawColorCodedStringShadow(spriteBatch, font, snippets2, position, color, rotation, origin, scale, spread);
			int num;
			ChatManager.DrawColorCodedString(spriteBatch, font, snippets2, position, rotation, origin, scale, out num, null);
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x00523014 File Offset: 0x00521214
		public static void DrawStringWithShadowFast(TileBatch tileBatch, DynamicSpriteFont font, string text, Vector2 position, Color baseColor, Vector2 origin, float scale, uint layer = 0U, float spread = 2f)
		{
			Color shadowColor = baseColor.MultiplyRGBA(Color.Black);
			font.DrawCustomFast(delegate(Texture2D tex, Vector2 pos, Rectangle rect, Vector2 _)
			{
				tileBatch.SetLayer(layer, 0);
				foreach (Vector2 value in ChatManager.ShadowDirections)
				{
					tileBatch.Draw(tex, pos + value * spread, rect, shadowColor, Vector2.Zero, scale, SpriteEffects.None);
				}
				tileBatch.SetLayer(layer + 1U, 0);
				tileBatch.Draw(tex, pos, rect, baseColor, Vector2.Zero, scale, SpriteEffects.None);
			}, text, position - origin * scale, new Vector2(scale));
		}

		// Token: 0x04001A5F RID: 6751
		public static readonly DebugCommandProcessor DebugCommands = new DebugCommandProcessor();

		// Token: 0x04001A60 RID: 6752
		public static readonly ChatCommandProcessor Commands = new ChatCommandProcessor();

		// Token: 0x04001A61 RID: 6753
		private static ConcurrentDictionary<string, ITagHandler> _handlers = new ConcurrentDictionary<string, ITagHandler>();

		// Token: 0x04001A62 RID: 6754
		public static readonly Vector2[] ShadowDirections = new Vector2[]
		{
			-Vector2.UnitX,
			Vector2.UnitX,
			-Vector2.UnitY,
			Vector2.UnitY
		};

		// Token: 0x02000253 RID: 595
		public static class Regexes
		{
			// Token: 0x04001A63 RID: 6755
			public static readonly Regex Format = new Regex("(?<!\\\\)\\[(?<tag>[a-zA-Z]{1,10})(\\/(?<options>[^:]+))?:(?<text>.+?)(?<!\\\\)\\]", RegexOptions.Compiled | RegexOptions.Singleline);
		}
	}
}
