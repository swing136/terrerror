using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x02000295 RID: 661
	internal sealed class ClassTypeConfig
	{
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x0052A41D File Offset: 0x0052861D
		public bool IsFrozen
		{
			get
			{
				return this._frozen != null;
			}
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x0052A428 File Offset: 0x00528628
		public ClassTypeConfig(Type type)
		{
			this.Type = type;
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x0052A437 File Offset: 0x00528637
		public ClassTypeInfo Freeze()
		{
			if (this._frozen == null)
			{
				this._frozen = new ClassTypeInfo(this.Type, this, ref this._frozen);
			}
			return this._frozen;
		}

		// Token: 0x04001C0A RID: 7178
		public readonly Type Type;

		// Token: 0x04001C0B RID: 7179
		public bool CloneByReference;

		// Token: 0x04001C0C RID: 7180
		public bool PrivateFieldsUnique;

		// Token: 0x04001C0D RID: 7181
		private ClassTypeInfo _frozen;
	}
}
