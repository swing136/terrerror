using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Terraria.Localization
{
	// Token: 0x020003AF RID: 943
	public class LocalizedText
	{
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x060029F4 RID: 10740 RVA: 0x0056D0A8 File Offset: 0x0056B2A8
		public string Value
		{
			get
			{
				VariableText variableText = this._value as VariableText;
				string result;
				if (variableText != null && variableText.TryFormat(new Func<string, object>(Lang.GetGlobalSubstitution), out result))
				{
					return result;
				}
				return this._value.ToString();
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060029F5 RID: 10741 RVA: 0x0056D0E7 File Offset: 0x0056B2E7
		public string UnformattedValue
		{
			get
			{
				return this._value.ToString();
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060029F6 RID: 10742 RVA: 0x0056D0F4 File Offset: 0x0056B2F4
		// (set) Token: 0x060029F7 RID: 10743 RVA: 0x0056D0FC File Offset: 0x0056B2FC
		public string EnglishValue { get; private set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x0056D105 File Offset: 0x0056B305
		public bool HasValue
		{
			get
			{
				return this.EnglishValue != this.Key;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060029F9 RID: 10745 RVA: 0x0056D118 File Offset: 0x0056B318
		public bool ConditionsMet
		{
			get
			{
				VariableText variableText = this._value as VariableText;
				return variableText == null || variableText.ConditionsMet(new Func<string, object>(Lang.GetGlobalSubstitution));
			}
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x0056D148 File Offset: 0x0056B348
		internal LocalizedText(string key, string text)
		{
			this.Key = key;
			this.SetValue(text);
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x0056D160 File Offset: 0x0056B360
		internal void SetValue(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._value = value;
			if (LanguageManager.Instance != null && LanguageManager.Instance.ActiveCulture == GameCulture.DefaultCulture)
			{
				this.EnglishValue = value;
			}
			VariableText value2;
			if (VariableText.TryCreate(value, out value2))
			{
				this._value = value2;
			}
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x0056D1B4 File Offset: 0x0056B3B4
		public bool GetValueIfConditionsMet(out string formatted)
		{
			VariableText variableText = this._value as VariableText;
			if (variableText != null)
			{
				return variableText.TryFormat(new Func<string, object>(Lang.GetGlobalSubstitution), out formatted);
			}
			formatted = this.Value;
			return true;
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x0056D1F0 File Offset: 0x0056B3F0
		public bool TryFormatWith(object obj, out string formatted)
		{
			VariableText variableText = this._value as VariableText;
			if (variableText != null)
			{
				return variableText.TryFormat(LocalizedText.GetPropertyLookupFunc(obj), out formatted);
			}
			formatted = this.Value;
			return true;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x0056D224 File Offset: 0x0056B424
		public bool TryFormatWith(Func<string, object> lookup, out string formatted)
		{
			VariableText variableText = this._value as VariableText;
			if (variableText != null)
			{
				return variableText.TryFormat(lookup, out formatted);
			}
			formatted = this.Value;
			return true;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x0056D254 File Offset: 0x0056B454
		public string FormatWith(object obj)
		{
			string result;
			if (!this.TryFormatWith(obj, out result))
			{
				return this.Value;
			}
			return result;
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x0056D274 File Offset: 0x0056B474
		public string FormatWith(Func<string, object> lookup)
		{
			string result;
			if (!this.TryFormatWith(lookup, out result))
			{
				return this.Value;
			}
			return result;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x0056D294 File Offset: 0x0056B494
		public bool ConditionsMetWith(object obj)
		{
			VariableText variableText = this._value as VariableText;
			return variableText == null || variableText.ConditionsMet(LocalizedText.GetPropertyLookupFunc(obj));
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x0056D2C0 File Offset: 0x0056B4C0
		public bool ConditionsMetWith(Func<string, object> lookup)
		{
			VariableText variableText = this._value as VariableText;
			return variableText == null || variableText.ConditionsMet(lookup);
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x0056D2E5 File Offset: 0x0056B4E5
		public NetworkText ToNetworkText()
		{
			return NetworkText.FromKey(this.Key, new object[0]);
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x0056D2F8 File Offset: 0x0056B4F8
		public NetworkText ToNetworkText(params object[] substitutions)
		{
			return NetworkText.FromKey(this.Key, substitutions);
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x0056D306 File Offset: 0x0056B506
		public static explicit operator string(LocalizedText text)
		{
			return text.Value;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x0056D30E File Offset: 0x0056B50E
		public string Format(object arg0)
		{
			return string.Format(this.Value, arg0);
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x0056D31C File Offset: 0x0056B51C
		public string Format(object arg0, object arg1)
		{
			return string.Format(this.Value, arg0, arg1);
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x0056D32B File Offset: 0x0056B52B
		public string Format(object arg0, object arg1, object arg2)
		{
			return string.Format(this.Value, arg0, arg1, arg2);
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x0056D33B File Offset: 0x0056B53B
		public string Format(params object[] args)
		{
			return string.Format(this.Value, args);
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x0056D349 File Offset: 0x0056B549
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x0056D351 File Offset: 0x0056B551
		public bool EqualsCommand(string text)
		{
			text = text.ToLower();
			return text == this.Value || text == this.EnglishValue;
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x0056D377 File Offset: 0x0056B577
		public bool ParseCommandPrefix(string text, out string remainder)
		{
			return Utils.ParseCommandPrefix(text, this.Value, out remainder) || Utils.ParseCommandPrefix(text, this.EnglishValue, out remainder);
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x0056D398 File Offset: 0x0056B598
		private static Func<string, object> GetPropertyLookupFunc(object inst)
		{
			Type type = inst.GetType();
			PropertyDescriptorCollection properties;
			if (!LocalizedText._propertyLookupCache.TryGetValue(type, out properties))
			{
				LocalizedText._propertyLookupCache[type] = (properties = TypeDescriptor.GetProperties(type));
			}
			return delegate(string name)
			{
				PropertyDescriptor propertyDescriptor = properties[name];
				if (propertyDescriptor != null)
				{
					return propertyDescriptor.GetValue(inst);
				}
				return Lang.GetGlobalSubstitution(name);
			};
		}

		// Token: 0x04002110 RID: 8464
		public static readonly LocalizedText Empty = new LocalizedText("", "");

		// Token: 0x04002111 RID: 8465
		public readonly string Key;

		// Token: 0x04002112 RID: 8466
		private object _value;

		// Token: 0x04002114 RID: 8468
		private static Dictionary<Type, PropertyDescriptorCollection> _propertyLookupCache = new Dictionary<Type, PropertyDescriptorCollection>();
	}
}
