using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000099 RID: 153
	[Serializable]
	public sealed class ProcessorParameter
	{
		// Token: 0x06000316 RID: 790 RVA: 0x00013A28 File Offset: 0x00012E28
		internal ProcessorParameter(string propertyName, Type propertyType)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			if (propertyType == null)
			{
				throw new ArgumentNullException("propertyType");
			}
			this.propertyName = propertyName;
			this.propertyType = propertyType.AssemblyQualifiedName;
			if (propertyType.IsEnum)
			{
				this.possibleEnumValues = new List<string>(Enum.GetNames(propertyType)).AsReadOnly();
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00013A94 File Offset: 0x00012E94
		public string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00013AA8 File Offset: 0x00012EA8
		// (set) Token: 0x06000319 RID: 793 RVA: 0x00013ABC File Offset: 0x00012EBC
		public string DisplayName
		{
			get
			{
				return this.displayName;
			}
			internal set
			{
				this.displayName = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00013AD0 File Offset: 0x00012ED0
		public string PropertyType
		{
			get
			{
				return this.propertyType;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00013AE4 File Offset: 0x00012EE4
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00013AF8 File Offset: 0x00012EF8
		public object DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
			internal set
			{
				this.defaultValue = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00013B0C File Offset: 0x00012F0C
		// (set) Token: 0x0600031E RID: 798 RVA: 0x00013B20 File Offset: 0x00012F20
		public string Description
		{
			get
			{
				return this.description;
			}
			internal set
			{
				this.description = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00013B34 File Offset: 0x00012F34
		public ReadOnlyCollection<string> PossibleEnumValues
		{
			get
			{
				return this.possibleEnumValues;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00013B48 File Offset: 0x00012F48
		public bool IsEnum
		{
			get
			{
				return this.possibleEnumValues != null;
			}
		}

		// Token: 0x040001F0 RID: 496
		private string propertyName;

		// Token: 0x040001F1 RID: 497
		private string displayName;

		// Token: 0x040001F2 RID: 498
		private string propertyType;

		// Token: 0x040001F3 RID: 499
		private object defaultValue;

		// Token: 0x040001F4 RID: 500
		private string description;

		// Token: 0x040001F5 RID: 501
		private ReadOnlyCollection<string> possibleEnumValues;
	}
}
