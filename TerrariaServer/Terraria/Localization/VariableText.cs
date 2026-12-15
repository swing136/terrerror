using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Terraria.Localization
{
	// Token: 0x0200032F RID: 815
	internal class VariableText
	{
		// Token: 0x06002579 RID: 9593 RVA: 0x00536C20 File Offset: 0x00534E20
		private VariableText(string original, string format, VariableText.Condition[] conditions, string[] variables)
		{
			this._original = original;
			this._format = format;
			this._conditions = conditions;
			this._variables = variables;
			this._formatArgBuffer = new object[variables.Length];
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x00536C60 File Offset: 0x00534E60
		public static bool TryCreate(string s, out VariableText text)
		{
			if (!VariableText._substitutionRegex.IsMatch(s))
			{
				text = null;
				return false;
			}
			List<string> variables = new List<string>();
			List<VariableText.Condition> conditions = new List<VariableText.Condition>();
			string format = VariableText._substitutionRegex.Replace(s, delegate(Match match)
			{
				string text2 = match.Groups[2].ToString();
				string a = match.Groups[1].ToString();
				if (a != "")
				{
					conditions.Add(new VariableText.Condition
					{
						Name = text2,
						RequiredValue = (a == "?")
					});
					return "";
				}
				int num = variables.IndexOf(text2);
				if (num < 0)
				{
					num = variables.Count;
					variables.Add(text2);
				}
				return "{" + num + "}";
			});
			text = new VariableText(s, format, conditions.ToArray(), variables.ToArray());
			return true;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x00536CD4 File Offset: 0x00534ED4
		private bool CheckConditionsAndLoadArgs(Func<string, object> lookup)
		{
			foreach (VariableText.Condition condition in this._conditions)
			{
				if (((lookup(condition.Name) as bool?) ?? false) != condition.RequiredValue)
				{
					return false;
				}
			}
			for (int j = 0; j < this._variables.Length; j++)
			{
				object obj = lookup(this._variables[j]);
				if (obj == null)
				{
					return false;
				}
				this._formatArgBuffer[j] = obj;
			}
			return true;
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x00536D6C File Offset: 0x00534F6C
		public bool ConditionsMet(Func<string, object> lookup)
		{
			return this.CheckConditionsAndLoadArgs(lookup);
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x00536D78 File Offset: 0x00534F78
		public bool TryFormat(Func<string, object> lookup, out string formatted)
		{
			if (!this.CheckConditionsAndLoadArgs(lookup))
			{
				formatted = null;
				return false;
			}
			this._formatBuffer.AppendFormat(this._format, this._formatArgBuffer);
			formatted = this._formatBuffer.ToString();
			this._formatBuffer.Clear();
			return true;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x00536DC5 File Offset: 0x00534FC5
		public override string ToString()
		{
			return this._original;
		}

		// Token: 0x04001DF4 RID: 7668
		private readonly string _original;

		// Token: 0x04001DF5 RID: 7669
		private readonly string _format;

		// Token: 0x04001DF6 RID: 7670
		private readonly VariableText.Condition[] _conditions;

		// Token: 0x04001DF7 RID: 7671
		private readonly string[] _variables;

		// Token: 0x04001DF8 RID: 7672
		private readonly object[] _formatArgBuffer;

		// Token: 0x04001DF9 RID: 7673
		private readonly StringBuilder _formatBuffer = new StringBuilder();

		// Token: 0x04001DFA RID: 7674
		private static readonly Regex _substitutionRegex = new Regex("{(\\?!?)?([a-zA-Z][\\w\\.]*)}", RegexOptions.Compiled);

		// Token: 0x02000330 RID: 816
		private struct Condition
		{
			// Token: 0x04001DFB RID: 7675
			public bool RequiredValue;

			// Token: 0x04001DFC RID: 7676
			public string Name;
		}
	}
}
