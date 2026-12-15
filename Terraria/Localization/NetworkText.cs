using System;
using System.IO;

namespace Terraria.Localization
{
	// Token: 0x020003B1 RID: 945
	public class NetworkText
	{
		// Token: 0x06002A11 RID: 10769 RVA: 0x0056D448 File Offset: 0x0056B648
		private NetworkText(string text, NetworkText.Mode mode)
		{
			this._text = text;
			this._mode = mode;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x0056D460 File Offset: 0x0056B660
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

		// Token: 0x06002A13 RID: 10771 RVA: 0x0056D4A3 File Offset: 0x0056B6A3
		public static NetworkText FromFormattable(string text, params object[] substitutions)
		{
			return new NetworkText(text, NetworkText.Mode.Formattable)
			{
				_substitutions = NetworkText.ConvertSubstitutionsToNetworkText(substitutions)
			};
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x0056D4B8 File Offset: 0x0056B6B8
		public static NetworkText FromLiteral(string text)
		{
			return new NetworkText(text, NetworkText.Mode.Literal);
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x0056D4C1 File Offset: 0x0056B6C1
		public static NetworkText FromKey(string key, params object[] substitutions)
		{
			return new NetworkText(key, NetworkText.Mode.LocalizationKey)
			{
				_substitutions = NetworkText.ConvertSubstitutionsToNetworkText(substitutions)
			};
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x0056D4D6 File Offset: 0x0056B6D6
		public void Serialize(BinaryWriter writer)
		{
			writer.Write((byte)this._mode);
			writer.Write(this._text);
			this.SerializeSubstitutionList(writer);
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x0056D4F8 File Offset: 0x0056B6F8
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

		// Token: 0x06002A18 RID: 10776 RVA: 0x0056D544 File Offset: 0x0056B744
		public static NetworkText Deserialize(BinaryReader reader)
		{
			NetworkText.Mode mode = (NetworkText.Mode)reader.ReadByte();
			NetworkText networkText = new NetworkText(reader.ReadString(), mode);
			networkText.DeserializeSubstitutionList(reader);
			return networkText;
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x0056D56C File Offset: 0x0056B76C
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

		// Token: 0x06002A1A RID: 10778 RVA: 0x0056D5A0 File Offset: 0x0056B7A0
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

		// Token: 0x06002A1B RID: 10779 RVA: 0x0056D5E8 File Offset: 0x0056B7E8
		private void SetToEmptyLiteral()
		{
			this._mode = NetworkText.Mode.Literal;
			this._text = string.Empty;
			this._substitutions = null;
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x0056D603 File Offset: 0x0056B803
		public bool IsFromKey(string key)
		{
			return this._mode == NetworkText.Mode.LocalizationKey && this._text == key;
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x0056D620 File Offset: 0x0056B820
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

		// Token: 0x06002A1E RID: 10782 RVA: 0x0056D768 File Offset: 0x0056B968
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

		// Token: 0x04002117 RID: 8471
		public static readonly NetworkText Empty = NetworkText.FromLiteral("");

		// Token: 0x04002118 RID: 8472
		private NetworkText[] _substitutions;

		// Token: 0x04002119 RID: 8473
		private string _text;

		// Token: 0x0400211A RID: 8474
		private NetworkText.Mode _mode;

		// Token: 0x020003B2 RID: 946
		private enum Mode : byte
		{
			// Token: 0x0400211C RID: 8476
			Literal,
			// Token: 0x0400211D RID: 8477
			Formattable,
			// Token: 0x0400211E RID: 8478
			LocalizationKey
		}
	}
}
