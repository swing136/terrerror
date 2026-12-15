using System;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000933 RID: 2355
	public class TagEffectStack
	{
		// Token: 0x060048B1 RID: 18609 RVA: 0x00692C92 File Offset: 0x00690E92
		public TagEffectStack(Player owner)
		{
			this._owner = owner;
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x00692CB4 File Offset: 0x00690EB4
		private int IndexOf(int tagType)
		{
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				if (this._effectStates[i].Type == tagType)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060048B3 RID: 18611 RVA: 0x00692CE8 File Offset: 0x00690EE8
		private void LimitActiveEffects(int limit)
		{
			limit = Math.Min(limit, TagEffectStack.MaxEffects);
			while (this._activeEffectCount > limit)
			{
				TagEffectState[] effectStates = this._effectStates;
				int num = this._activeEffectCount - 1;
				this._activeEffectCount = num;
				effectStates[num].Deactivate();
			}
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x00692D2C File Offset: 0x00690F2C
		public void TrySetActiveEffect(int tagType)
		{
			int i = this.IndexOf(tagType);
			if (i < 0)
			{
				this.LimitActiveEffects(this._owner.maxTagEffects - 1);
				i = this._activeEffectCount;
				TagEffectState tagEffectState = this._effectStates[i] ?? new TagEffectState(this._owner);
				this._effectStates[i] = tagEffectState;
				this._activeEffectCount++;
				tagEffectState.Activate(tagType);
			}
			while (i > 0)
			{
				Utils.Swap<TagEffectState>(ref this._effectStates[i], ref this._effectStates[--i]);
			}
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x00692DBC File Offset: 0x00690FBC
		public bool IsNPCTagged(int tagType, int npcIndex)
		{
			int num = this.IndexOf(tagType);
			return num >= 0 && this._effectStates[num].IsNPCTagged(npcIndex);
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x00692DE8 File Offset: 0x00690FE8
		public bool CanProcOnNPC(int tagType, int npcIndex)
		{
			int num = this.IndexOf(tagType);
			return num >= 0 && this._effectStates[num].CanProcOnNPC(npcIndex);
		}

		// Token: 0x060048B7 RID: 18615 RVA: 0x00692E11 File Offset: 0x00691011
		public void TryApplyTagToNPC(int tagType, NPC npc)
		{
			if (!ItemID.Sets.UniqueTagEffects[tagType].CanApplyTagToNPC(npc.type))
			{
				return;
			}
			this.TrySetActiveEffect(tagType);
			this._effectStates[0].ApplyTagToNPC(npc);
		}

		// Token: 0x060048B8 RID: 18616 RVA: 0x00692E40 File Offset: 0x00691040
		public void TryEnableProcOnNPC(int tagType, NPC npc)
		{
			int num = this.IndexOf(tagType);
			if (num >= 0)
			{
				this._effectStates[num].EnableProcOnNPC(npc);
			}
		}

		// Token: 0x060048B9 RID: 18617 RVA: 0x00692E68 File Offset: 0x00691068
		public void RemoveAllProcs(int tagType)
		{
			int num = this.IndexOf(tagType);
			if (num >= 0)
			{
				this._effectStates[num].RemoveAllProcs();
			}
		}

		// Token: 0x060048BA RID: 18618 RVA: 0x00692E90 File Offset: 0x00691090
		public void ModifyHit(Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].ModifyHit(optionalProjectile, npcHit, ref changes);
			}
		}

		// Token: 0x060048BB RID: 18619 RVA: 0x00692EC0 File Offset: 0x006910C0
		public void OnHit(Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].OnHit(optionalProjectile, npcHit, calcDamage);
			}
		}

		// Token: 0x060048BC RID: 18620 RVA: 0x00692EF0 File Offset: 0x006910F0
		public void ResetNPCSlotData(int npcIndex)
		{
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].ResetNPCSlotData(npcIndex);
			}
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x00692F1C File Offset: 0x0069111C
		public void Update()
		{
			this.LimitActiveEffects(this._owner.maxTagEffects);
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].Update();
			}
		}

		// Token: 0x0400721F RID: 29215
		public static readonly int MaxEffects = 5;

		// Token: 0x04007220 RID: 29216
		private TagEffectState[] _effectStates = new TagEffectState[TagEffectStack.MaxEffects];

		// Token: 0x04007221 RID: 29217
		private int _activeEffectCount;

		// Token: 0x04007222 RID: 29218
		private readonly Player _owner;
	}
}
