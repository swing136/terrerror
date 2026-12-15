using System;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200082B RID: 2091
	public class TagEffectState
	{
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x006427E6 File Offset: 0x006409E6
		// (set) Token: 0x0600427D RID: 17021 RVA: 0x006427EE File Offset: 0x006409EE
		public int Type { get; private set; }

		// Token: 0x0600427E RID: 17022 RVA: 0x006427F7 File Offset: 0x006409F7
		public TagEffectState(Player owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600427F RID: 17023 RVA: 0x00642826 File Offset: 0x00640A26
		public bool IsNPCTagged(int npcIndex)
		{
			return this.TimeLeftOnNPC[npcIndex] > 0;
		}

		// Token: 0x06004280 RID: 17024 RVA: 0x00642833 File Offset: 0x00640A33
		public bool CanProcOnNPC(int npcIndex)
		{
			return this.ProcTimeLeftOnNPC[npcIndex] > 0;
		}

		// Token: 0x06004281 RID: 17025 RVA: 0x00642840 File Offset: 0x00640A40
		public void ClearProcOnNPC(int npcIndex)
		{
			this.ProcTimeLeftOnNPC[npcIndex] = 0;
		}

		// Token: 0x06004282 RID: 17026 RVA: 0x0064284B File Offset: 0x00640A4B
		public void RemoveAllProcs()
		{
			Array.Clear(this.ProcTimeLeftOnNPC, 0, this.ProcTimeLeftOnNPC.Length);
		}

		// Token: 0x06004283 RID: 17027 RVA: 0x00642861 File Offset: 0x00640A61
		public void ResetNPCSlotData(int npcIndex)
		{
			this.TimeLeftOnNPC[npcIndex] = 0;
			this.ProcTimeLeftOnNPC[npcIndex] = 0;
		}

		// Token: 0x06004284 RID: 17028 RVA: 0x00642875 File Offset: 0x00640A75
		public void Activate(int tagType)
		{
			this.Type = tagType;
			this._effect = ItemID.Sets.UniqueTagEffects[tagType];
			this._effect.OnSetToPlayer(this._owner);
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x0064289C File Offset: 0x00640A9C
		public void Deactivate()
		{
			this._effect.OnRemovedFromPlayer(this._owner);
			this.Clear();
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x006428B5 File Offset: 0x00640AB5
		public void ApplyTagToNPC(NPC npc)
		{
			this.TimeLeftOnNPC[npc.whoAmI] = (int)((float)this._effect.TagDuration * this._owner.tagEffectDuration);
			this._effect.OnTagAppliedToNPC(this._owner, npc);
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x006428EF File Offset: 0x00640AEF
		public void EnableProcOnNPC(NPC npc)
		{
			this.ProcTimeLeftOnNPC[npc.whoAmI] = (int)((float)this._effect.TagDuration * this._owner.tagEffectDuration);
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x00642918 File Offset: 0x00640B18
		public void Update()
		{
			for (int i = 0; i < this.TimeLeftOnNPC.Length; i++)
			{
				if (this.TimeLeftOnNPC[i] > 0)
				{
					this.TimeLeftOnNPC[i]--;
				}
			}
			for (int j = 0; j < this.ProcTimeLeftOnNPC.Length; j++)
			{
				if (this.ProcTimeLeftOnNPC[j] > 0)
				{
					this.ProcTimeLeftOnNPC[j]--;
				}
			}
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x00642983 File Offset: 0x00640B83
		private void Clear()
		{
			Array.Clear(this.TimeLeftOnNPC, 0, this.TimeLeftOnNPC.Length);
			Array.Clear(this.ProcTimeLeftOnNPC, 0, this.ProcTimeLeftOnNPC.Length);
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x006429B0 File Offset: 0x00640BB0
		public void ModifyHit(Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			if (!this.IsNPCTagged(npcHit.whoAmI))
			{
				return;
			}
			if (!this._effect.CanRunHitEffects(this._owner, optionalProjectile, npcHit))
			{
				return;
			}
			this._effect.ModifyTaggedHit(this._owner, optionalProjectile, npcHit, ref changes);
			if (this.CanProcOnNPC(npcHit.whoAmI))
			{
				this._effect.ModifyProcHit(this._owner, optionalProjectile, npcHit, ref changes);
			}
		}

		// Token: 0x0600428B RID: 17035 RVA: 0x00642A18 File Offset: 0x00640C18
		public void OnHit(Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			if (!this.IsNPCTagged(npcHit.whoAmI))
			{
				return;
			}
			if (!this._effect.CanRunHitEffects(this._owner, optionalProjectile, npcHit))
			{
				return;
			}
			this._effect.OnTaggedHit(this._owner, optionalProjectile, npcHit, calcDamage);
			if (this.CanProcOnNPC(npcHit.whoAmI) && this._effect.OnProcHit(this._owner, optionalProjectile, npcHit, calcDamage))
			{
				this.ClearProcOnNPC(npcHit.whoAmI);
			}
		}

		// Token: 0x04006DF8 RID: 28152
		private readonly Player _owner;

		// Token: 0x04006DFA RID: 28154
		private UniqueTagEffect _effect;

		// Token: 0x04006DFB RID: 28155
		private readonly int[] TimeLeftOnNPC = new int[Main.maxNPCs];

		// Token: 0x04006DFC RID: 28156
		private readonly int[] ProcTimeLeftOnNPC = new int[Main.maxNPCs];
	}
}
