using System;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000932 RID: 2354
	public class TagEffectState
	{
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060048A1 RID: 18593 RVA: 0x006929EA File Offset: 0x00690BEA
		// (set) Token: 0x060048A2 RID: 18594 RVA: 0x006929F2 File Offset: 0x00690BF2
		public int Type { get; private set; }

		// Token: 0x060048A3 RID: 18595 RVA: 0x006929FB File Offset: 0x00690BFB
		public TagEffectState(Player owner)
		{
			this._owner = owner;
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x00692A2A File Offset: 0x00690C2A
		public bool IsNPCTagged(int npcIndex)
		{
			return this.TimeLeftOnNPC[npcIndex] > 0;
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x00692A37 File Offset: 0x00690C37
		public bool CanProcOnNPC(int npcIndex)
		{
			return this.ProcTimeLeftOnNPC[npcIndex] > 0;
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x00692A44 File Offset: 0x00690C44
		public void ClearProcOnNPC(int npcIndex)
		{
			this.ProcTimeLeftOnNPC[npcIndex] = 0;
		}

		// Token: 0x060048A7 RID: 18599 RVA: 0x00692A4F File Offset: 0x00690C4F
		public void RemoveAllProcs()
		{
			Array.Clear(this.ProcTimeLeftOnNPC, 0, this.ProcTimeLeftOnNPC.Length);
		}

		// Token: 0x060048A8 RID: 18600 RVA: 0x00692A65 File Offset: 0x00690C65
		public void ResetNPCSlotData(int npcIndex)
		{
			this.TimeLeftOnNPC[npcIndex] = 0;
			this.ProcTimeLeftOnNPC[npcIndex] = 0;
		}

		// Token: 0x060048A9 RID: 18601 RVA: 0x00692A79 File Offset: 0x00690C79
		public void Activate(int tagType)
		{
			this.Type = tagType;
			this._effect = ItemID.Sets.UniqueTagEffects[tagType];
			this._effect.OnSetToPlayer(this._owner);
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x00692AA0 File Offset: 0x00690CA0
		public void Deactivate()
		{
			this._effect.OnRemovedFromPlayer(this._owner);
			this.Clear();
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x00692AB9 File Offset: 0x00690CB9
		public void ApplyTagToNPC(NPC npc)
		{
			this.TimeLeftOnNPC[npc.whoAmI] = (int)((float)this._effect.TagDuration * this._owner.tagEffectDuration);
			this._effect.OnTagAppliedToNPC(this._owner, npc);
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x00692AF3 File Offset: 0x00690CF3
		public void EnableProcOnNPC(NPC npc)
		{
			this.ProcTimeLeftOnNPC[npc.whoAmI] = (int)((float)this._effect.TagDuration * this._owner.tagEffectDuration);
		}

		// Token: 0x060048AD RID: 18605 RVA: 0x00692B1C File Offset: 0x00690D1C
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

		// Token: 0x060048AE RID: 18606 RVA: 0x00692B87 File Offset: 0x00690D87
		private void Clear()
		{
			Array.Clear(this.TimeLeftOnNPC, 0, this.TimeLeftOnNPC.Length);
			Array.Clear(this.ProcTimeLeftOnNPC, 0, this.ProcTimeLeftOnNPC.Length);
		}

		// Token: 0x060048AF RID: 18607 RVA: 0x00692BB4 File Offset: 0x00690DB4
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

		// Token: 0x060048B0 RID: 18608 RVA: 0x00692C1C File Offset: 0x00690E1C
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

		// Token: 0x0400721A RID: 29210
		private readonly Player _owner;

		// Token: 0x0400721C RID: 29212
		private UniqueTagEffect _effect;

		// Token: 0x0400721D RID: 29213
		private readonly int[] TimeLeftOnNPC = new int[Main.maxNPCs];

		// Token: 0x0400721E RID: 29214
		private readonly int[] ProcTimeLeftOnNPC = new int[Main.maxNPCs];
	}
}
