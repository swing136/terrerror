using System;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200082C RID: 2092
	public class TagEffectStack
	{
		// Token: 0x0600428C RID: 17036 RVA: 0x00642A8E File Offset: 0x00640C8E
		public TagEffectStack(Player owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x00642AB0 File Offset: 0x00640CB0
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

		// Token: 0x0600428E RID: 17038 RVA: 0x00642AE4 File Offset: 0x00640CE4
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

		// Token: 0x0600428F RID: 17039 RVA: 0x00642B28 File Offset: 0x00640D28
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

		// Token: 0x06004290 RID: 17040 RVA: 0x00642BB8 File Offset: 0x00640DB8
		public bool IsNPCTagged(int tagType, int npcIndex)
		{
			int num = this.IndexOf(tagType);
			return num >= 0 && this._effectStates[num].IsNPCTagged(npcIndex);
		}

		// Token: 0x06004291 RID: 17041 RVA: 0x00642BE4 File Offset: 0x00640DE4
		public bool CanProcOnNPC(int tagType, int npcIndex)
		{
			int num = this.IndexOf(tagType);
			return num >= 0 && this._effectStates[num].CanProcOnNPC(npcIndex);
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x00642C0D File Offset: 0x00640E0D
		public void TryApplyTagToNPC(int tagType, NPC npc)
		{
			if (!ItemID.Sets.UniqueTagEffects[tagType].CanApplyTagToNPC(npc.type))
			{
				return;
			}
			this.TrySetActiveEffect(tagType);
			this._effectStates[0].ApplyTagToNPC(npc);
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x00642C3C File Offset: 0x00640E3C
		public void TryEnableProcOnNPC(int tagType, NPC npc)
		{
			int num = this.IndexOf(tagType);
			if (num >= 0)
			{
				this._effectStates[num].EnableProcOnNPC(npc);
			}
		}

		// Token: 0x06004294 RID: 17044 RVA: 0x00642C64 File Offset: 0x00640E64
		public void RemoveAllProcs(int tagType)
		{
			int num = this.IndexOf(tagType);
			if (num >= 0)
			{
				this._effectStates[num].RemoveAllProcs();
			}
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x00642C8C File Offset: 0x00640E8C
		public void ModifyHit(Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].ModifyHit(optionalProjectile, npcHit, ref changes);
			}
		}

		// Token: 0x06004296 RID: 17046 RVA: 0x00642CBC File Offset: 0x00640EBC
		public void OnHit(Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].OnHit(optionalProjectile, npcHit, calcDamage);
			}
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x00642CEC File Offset: 0x00640EEC
		public void ResetNPCSlotData(int npcIndex)
		{
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].ResetNPCSlotData(npcIndex);
			}
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x00642D18 File Offset: 0x00640F18
		public void Update()
		{
			this.LimitActiveEffects(this._owner.maxTagEffects);
			for (int i = 0; i < this._activeEffectCount; i++)
			{
				this._effectStates[i].Update();
			}
		}

		// Token: 0x04006DFD RID: 28157
		public static readonly int MaxEffects = 5;

		// Token: 0x04006DFE RID: 28158
		private TagEffectState[] _effectStates = new TagEffectState[TagEffectStack.MaxEffects];

		// Token: 0x04006DFF RID: 28159
		private int _activeEffectCount;

		// Token: 0x04006E00 RID: 28160
		private readonly Player _owner;
	}
}
