using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Terraria.Localization
{
	// Token: 0x020003A3 RID: 931
	internal class VariableText
	{
		// Token: 0x06002997 RID: 10647 RVA: 0x0056BB55 File Offset: 0x00569D55
		private VariableText(string original, string format, VariableText.Condition[] conditions, string[] variables)
		{
			this._original = original;
			this._format = format;
			this._conditions = conditions;
			this._variables = variables;
			this._formatArgBuffer = new object[variables.Length];
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x0056BB94 File Offset: 0x00569D94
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

		// Token: 0x06002999 RID: 10649 RVA: 0x0056BC08 File Offset: 0x00569E08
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

		// Token: 0x0600299A RID: 10650 RVA: 0x0056BCA0 File Offset: 0x00569EA0
		public bool ConditionsMet(Func<string, object> lookup)
		{
			return this.CheckConditionsAndLoadArgs(lookup);
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x0056BCAC File Offset: 0x00569EAC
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

		// Token: 0x0600299C RID: 10652 RVA: 0x0056BCF9 File Offset: 0x00569EF9
		public override string ToString()
		{
			return this._original;
		}

		// Token: 0x040020E1 RID: 8417
		private readonly string _original;

		// Token: 0x040020E2 RID: 8418
		private readonly string _format;

		// Token: 0x040020E3 RID: 8419
		private readonly VariableText.Condition[] _conditions;

		// Token: 0x040020E4 RID: 8420
		private readonly string[] _variables;

		// Token: 0x040020E5 RID: 8421
		private readonly object[] _formatArgBuffer;

		// Token: 0x040020E6 RID: 8422
		private readonly StringBuilder _formatBuffer = new StringBuilder();

		// Token: 0x040020E7 RID: 8423
		private static readonly Regex _substitutionRegex = new Regex("{(\\?!?)?([a-zA-Z][\\w\\.]*)}", RegexOptions.Compiled);

		// Token: 0x020003A4 RID: 932
		private struct Condition
		{
			// Token: 0x040020E8 RID: 8424
			public bool RequiredValue;

			// Token: 0x040020E9 RID: 8425
			public string Name;
		}
	}
}
