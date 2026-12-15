using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Terraria.Localization
{
	// Token: 0x0200032B RID: 811
	public class LocalizedText
	{
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x005364AC File Offset: 0x005346AC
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

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600254E RID: 9550 RVA: 0x005364EB File Offset: 0x005346EB
		public string UnformattedValue
		{
			get
			{
				return this._value.ToString();
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x005364F8 File Offset: 0x005346F8
		// (set) Token: 0x06002550 RID: 9552 RVA: 0x00536500 File Offset: 0x00534700
		public string EnglishValue { get; private set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x00536509 File Offset: 0x00534709
		public bool HasValue
		{
			get
			{
				return this.EnglishValue != this.Key;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x0053651C File Offset: 0x0053471C
		public bool ConditionsMet
		{
			get
			{
				VariableText variableText = this._value as VariableText;
				return variableText == null || variableText.ConditionsMet(new Func<string, object>(Lang.GetGlobalSubstitution));
			}
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x0053654C File Offset: 0x0053474C
		internal LocalizedText(string key, string text)
		{
			this.Key = key;
			this.SetValue(text);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x00536564 File Offset: 0x00534764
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

		// Token: 0x06002555 RID: 9557 RVA: 0x005365B8 File Offset: 0x005347B8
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

		// Token: 0x06002556 RID: 9558 RVA: 0x005365F4 File Offset: 0x005347F4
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

		// Token: 0x06002557 RID: 9559 RVA: 0x00536628 File Offset: 0x00534828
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

		// Token: 0x06002558 RID: 9560 RVA: 0x00536658 File Offset: 0x00534858
		public string FormatWith(object obj)
		{
			string result;
			if (!this.TryFormatWith(obj, out result))
			{
				return this.Value;
			}
			return result;
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x00536678 File Offset: 0x00534878
		public string FormatWith(Func<string, object> lookup)
		{
			string result;
			if (!this.TryFormatWith(lookup, out result))
			{
				return this.Value;
			}
			return result;
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x00536698 File Offset: 0x00534898
		public bool ConditionsMetWith(object obj)
		{
			VariableText variableText = this._value as VariableText;
			return variableText == null || variableText.ConditionsMet(LocalizedText.GetPropertyLookupFunc(obj));
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x005366C4 File Offset: 0x005348C4
		public bool ConditionsMetWith(Func<string, object> lookup)
		{
			VariableText variableText = this._value as VariableText;
			return variableText == null || variableText.ConditionsMet(lookup);
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x005366E9 File Offset: 0x005348E9
		public NetworkText ToNetworkText()
		{
			return NetworkText.FromKey(this.Key, new object[0]);
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x005366FC File Offset: 0x005348FC
		public NetworkText ToNetworkText(params object[] substitutions)
		{
			return NetworkText.FromKey(this.Key, substitutions);
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x0053670A File Offset: 0x0053490A
		public static explicit operator string(LocalizedText text)
		{
			return text.Value;
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x00536712 File Offset: 0x00534912
		public string Format(object arg0)
		{
			return string.Format(this.Value, arg0);
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x00536720 File Offset: 0x00534920
		public string Format(object arg0, object arg1)
		{
			return string.Format(this.Value, arg0, arg1);
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x0053672F File Offset: 0x0053492F
		public string Format(object arg0, object arg1, object arg2)
		{
			return string.Format(this.Value, arg0, arg1, arg2);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x0053673F File Offset: 0x0053493F
		public string Format(params object[] args)
		{
			return string.Format(this.Value, args);
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x0053674D File Offset: 0x0053494D
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x00536755 File Offset: 0x00534955
		public bool EqualsCommand(string text)
		{
			text = text.ToLower();
			return text == this.Value || text == this.EnglishValue;
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x0053677B File Offset: 0x0053497B
		public bool ParseCommandPrefix(string text, out string remainder)
		{
			return Utils.ParseCommandPrefix(text, this.Value, out remainder) || Utils.ParseCommandPrefix(text, this.EnglishValue, out remainder);
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x0053679C File Offset: 0x0053499C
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

		// Token: 0x04001DE5 RID: 7653
		public static readonly LocalizedText Empty = new LocalizedText("", "");

		// Token: 0x04001DE6 RID: 7654
		public readonly string Key;

		// Token: 0x04001DE7 RID: 7655
		private object _value;

		// Token: 0x04001DE9 RID: 7657
		private static Dictionary<Type, PropertyDescriptorCollection> _propertyLookupCache = new Dictionary<Type, PropertyDescriptorCollection>();
	}
}
