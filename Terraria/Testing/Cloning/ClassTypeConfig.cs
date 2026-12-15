using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002E8 RID: 744
	internal sealed class ClassTypeConfig
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x00551B69 File Offset: 0x0054FD69
		public bool IsFrozen
		{
			get
			{
				return this._frozen != null;
			}
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x00551B74 File Offset: 0x0054FD74
		public ClassTypeConfig(Type type)
		{
			this.Type = type;
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x00551B83 File Offset: 0x0054FD83
		public ClassTypeInfo Freeze()
		{
			if (this._frozen == null)
			{
				this._frozen = new ClassTypeInfo(this.Type, this, ref this._frozen);
			}
			return this._frozen;
		}

		// Token: 0x04001E7D RID: 7805
		public readonly Type Type;

		// Token: 0x04001E7E RID: 7806
		public bool CloneByReference;

		// Token: 0x04001E7F RID: 7807
		public bool PrivateFieldsUnique;

		// Token: 0x04001E80 RID: 7808
		private ClassTypeInfo _frozen;
	}
}
