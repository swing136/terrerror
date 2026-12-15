using System;
using System.IO;

namespace Terraria.Localization
{
	// Token: 0x0200032D RID: 813
	public class NetworkText
	{
		// Token: 0x0600256A RID: 9578 RVA: 0x0053684C File Offset: 0x00534A4C
		private NetworkText(string text, NetworkText.Mode mode)
		{
			this._text = text;
			this._mode = mode;
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x00536864 File Offset: 0x00534A64
		private static NetworkText[] ConvertSubstitutionsToNetworkText(object[] substitutions)
		{
			NetworkText[] array = new NetworkText[substitutions.Length];
			for (int i = 0; i < substitutions.Length; i++)
			{
				NetworkText networkText = substitutions[i] as NetworkText;
				if (networkText == null)
				{
					networkText = NetworkText.FromLiteral(substitutions[i].ToString());
				}
				array[i] = networkText;
			}
			return array;
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x005368A7 File Offset: 0x00534AA7
		public static NetworkText FromFormattable(string text, params object[] substitutions)
		{
			return new NetworkText(text, NetworkText.Mode.Formattable)
			{
				_substitutions = NetworkText.ConvertSubstitutionsToNetworkText(substitutions)
			};
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x005368BC File Offset: 0x00534ABC
		public static NetworkText FromLiteral(string text)
		{
			return new NetworkText(text, NetworkText.Mode.Literal);
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x005368C5 File Offset: 0x00534AC5
		public static NetworkText FromKey(string key, params object[] substitutions)
		{
			return new NetworkText(key, NetworkText.Mode.LocalizationKey)
			{
				_substitutions = NetworkText.ConvertSubstitutionsToNetworkText(substitutions)
			};
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x005368DA File Offset: 0x00534ADA
		public void Serialize(BinaryWriter writer)
		{
			writer.Write((byte)this._mode);
			writer.Write(this._text);
			this.SerializeSubstitutionList(writer);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x005368FC File Offset: 0x00534AFC
		private void SerializeSubstitutionList(BinaryWriter writer)
		{
			if (this._mode == NetworkText.Mode.Literal)
			{
				return;
			}
			writer.Write((byte)this._substitutions.Length);
			for (int i = 0; i < (this._substitutions.Length & 255); i++)
			{
				this._substitutions[i].Serialize(writer);
			}
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x00536948 File Offset: 0x00534B48
		public static NetworkText Deserialize(BinaryReader reader)
		{
			NetworkText.Mode mode = (NetworkText.Mode)reader.ReadByte();
			NetworkText networkText = new NetworkText(reader.ReadString(), mode);
			networkText.DeserializeSubstitutionList(reader);
			return networkText;
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x00536970 File Offset: 0x00534B70
		public static NetworkText DeserializeLiteral(BinaryReader reader)
		{
			NetworkText.Mode mode = (NetworkText.Mode)reader.ReadByte();
			NetworkText networkText = new NetworkText(reader.ReadString(), mode);
			networkText.DeserializeSubstitutionList(reader);
			if (mode != NetworkText.Mode.Literal)
			{
				networkText.SetToEmptyLiteral();
			}
			return networkText;
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x005369A4 File Offset: 0x00534BA4
		private void DeserializeSubstitutionList(BinaryReader reader)
		{
			if (this._mode == NetworkText.Mode.Literal)
			{
				return;
			}
			this._substitutions = new NetworkText[(int)reader.ReadByte()];
			for (int i = 0; i < this._substitutions.Length; i++)
			{
				this._substitutions[i] = NetworkText.Deserialize(reader);
			}
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x005369EC File Offset: 0x00534BEC
		private void SetToEmptyLiteral()
		{
			this._mode = NetworkText.Mode.Literal;
			this._text = string.Empty;
			this._substitutions = null;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x00536A07 File Offset: 0x00534C07
		public bool IsFromKey(string key)
		{
			return this._mode == NetworkText.Mode.LocalizationKey && this._text == key;
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x00536A24 File Offset: 0x00534C24
		public override string ToString()
		{
			try
			{
				switch (this._mode)
				{
				case NetworkText.Mode.Literal:
					return this._text;
				case NetworkText.Mode.Formattable:
				{
					string text = this._text;
					object[] substitutions = this._substitutions;
					return string.Format(text, substitutions);
				}
				case NetworkText.Mode.LocalizationKey:
				{
					if (this._text == "Crossplay.UPNPMessage" && Main.HidePassword && this._substitutions != null)
					{
						for (int i = 0; i < this._substitutions.Length; i++)
						{
							if (this._substitutions[i]._mode == NetworkText.Mode.Literal)
							{
								string text2 = string.Empty;
								for (int j = 0; j < this._substitutions[i]._text.Length; j++)
								{
									text2 += "*";
								}
								this._substitutions[i]._text = text2;
							}
						}
					}
					string text3 = this._text;
					object[] substitutions = this._substitutions;
					return Language.GetTextValue(text3, substitutions);
				}
				default:
					return this._text;
				}
			}
			catch (Exception arg)
			{
				"NetworkText.ToString() threw an exception.\n" + this.ToDebugInfoString("") + "\n" + "Exception: " + arg;
				this.SetToEmptyLiteral();
			}
			return this._text;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x00536B6C File Offset: 0x00534D6C
		private string ToDebugInfoString(string linePrefix = "")
		{
			string text = string.Format("{0}Mode: {1}\n{0}Text: {2}\n", linePrefix, this._mode, this._text);
			if (this._mode == NetworkText.Mode.LocalizationKey)
			{
				text += string.Format("{0}Localized Text: {1}\n", linePrefix, Language.GetTextValue(this._text));
			}
			if (this._mode != NetworkText.Mode.Literal)
			{
				for (int i = 0; i < this._substitutions.Length; i++)
				{
					text += string.Format("{0}Substitution {1}:\n", linePrefix, i);
					text += this._substitutions[i].ToDebugInfoString(linePrefix + "\t");
				}
			}
			return text;
		}

		// Token: 0x04001DEC RID: 7660
		public static readonly NetworkText Empty = NetworkText.FromLiteral("");

		// Token: 0x04001DED RID: 7661
		private NetworkText[] _substitutions;

		// Token: 0x04001DEE RID: 7662
		private string _text;

		// Token: 0x04001DEF RID: 7663
		private NetworkText.Mode _mode;

		// Token: 0x0200032E RID: 814
		private enum Mode : byte
		{
			// Token: 0x04001DF1 RID: 7665
			Literal,
			// Token: 0x04001DF2 RID: 7666
			Formattable,
			// Token: 0x04001DF3 RID: 7667
			LocalizationKey
		}
	}
}
