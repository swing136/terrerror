using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B31 RID: 2865
	public class SoundPlayer
	{
		// Token: 0x060052FC RID: 21244 RVA: 0x006FEC98 File Offset: 0x006FCE98
		public SlotId Play(SoundStyle style, Vector2 position, SoundPlayOverrides overrides = default(SoundPlayOverrides))
		{
			if (Main.dedServ || style == null || !style.IsTrackable)
			{
				return SlotId.Invalid;
			}
			if (Vector2.DistanceSquared(Main.screenPosition + new Vector2((float)(Main.screenWidth / 2), (float)(Main.screenHeight / 2)), position) > 100000000f)
			{
				return SlotId.Invalid;
			}
			ActiveSound value = new ActiveSound(style, position, overrides);
			return this._trackedSounds.Add(value);
		}

		// Token: 0x060052FD RID: 21245 RVA: 0x006FED04 File Offset: 0x006FCF04
		public SlotId PlayLooped(SoundStyle style, Vector2 position, ActiveSound.LoopedPlayCondition loopingCondition, SoundPlayOverrides overrides = default(SoundPlayOverrides))
		{
			if (Main.dedServ || style == null || !style.IsTrackable)
			{
				return SlotId.Invalid;
			}
			if (Vector2.DistanceSquared(Main.screenPosition + new Vector2((float)(Main.screenWidth / 2), (float)(Main.screenHeight / 2)), position) > 100000000f)
			{
				return SlotId.Invalid;
			}
			ActiveSound value = new ActiveSound(style, position, loopingCondition, overrides);
			return this._trackedSounds.Add(value);
		}

		// Token: 0x060052FE RID: 21246 RVA: 0x006FED72 File Offset: 0x006FCF72
		public void Reload()
		{
			this.StopAll();
		}

		// Token: 0x060052FF RID: 21247 RVA: 0x006FED7C File Offset: 0x006FCF7C
		public SlotId Play(SoundStyle style)
		{
			if (Main.dedServ || style == null || !style.IsTrackable)
			{
				return SlotId.Invalid;
			}
			ActiveSound value = new ActiveSound(style);
			return this._trackedSounds.Add(value);
		}

		// Token: 0x06005300 RID: 21248 RVA: 0x006FEDB4 File Offset: 0x006FCFB4
		public ActiveSound GetActiveSound(SlotId id)
		{
			if (!this._trackedSounds.Has(id))
			{
				return null;
			}
			return this._trackedSounds[id];
		}

		// Token: 0x06005301 RID: 21249 RVA: 0x006FEDD4 File Offset: 0x006FCFD4
		public void PauseAll()
		{
			foreach (SlotVector<ActiveSound>.ItemPair itemPair in ((IEnumerable<SlotVector<ActiveSound>.ItemPair>)this._trackedSounds))
			{
				itemPair.Value.Pause();
			}
		}

		// Token: 0x06005302 RID: 21250 RVA: 0x006FEE24 File Offset: 0x006FD024
		public void ResumeAll()
		{
			foreach (SlotVector<ActiveSound>.ItemPair itemPair in ((IEnumerable<SlotVector<ActiveSound>.ItemPair>)this._trackedSounds))
			{
				itemPair.Value.Resume();
			}
		}

		// Token: 0x06005303 RID: 21251 RVA: 0x006FEE74 File Offset: 0x006FD074
		public void StopAll()
		{
			foreach (SlotVector<ActiveSound>.ItemPair itemPair in ((IEnumerable<SlotVector<ActiveSound>.ItemPair>)this._trackedSounds))
			{
				itemPair.Value.Stop();
			}
			this._trackedSounds.Clear();
		}

		// Token: 0x06005304 RID: 21252 RVA: 0x006FEED0 File Offset: 0x006FD0D0
		public void Update()
		{
			foreach (SlotVector<ActiveSound>.ItemPair itemPair in ((IEnumerable<SlotVector<ActiveSound>.ItemPair>)this._trackedSounds))
			{
				try
				{
					itemPair.Value.Update();
					if (!itemPair.Value.IsPlaying)
					{
						this._trackedSounds.Remove(itemPair.Id);
					}
				}
				catch
				{
					this._trackedSounds.Remove(itemPair.Id);
				}
			}
		}

		// Token: 0x06005305 RID: 21253 RVA: 0x006FEF64 File Offset: 0x006FD164
		public int GetActiveSoundCount(SoundStyle style)
		{
			int num = 0;
			foreach (SlotVector<ActiveSound>.ItemPair itemPair in ((IEnumerable<SlotVector<ActiveSound>.ItemPair>)this._trackedSounds))
			{
				ActiveSound value = itemPair.Value;
				if (value.Style == style && value.IsPlaying)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06005306 RID: 21254 RVA: 0x006FEFC8 File Offset: 0x006FD1C8
		public ActiveSound FindActiveSound(SoundStyle style)
		{
			foreach (SlotVector<ActiveSound>.ItemPair itemPair in ((IEnumerable<SlotVector<ActiveSound>.ItemPair>)this._trackedSounds))
			{
				if (itemPair.Value.Style == style)
				{
					return itemPair.Value;
				}
			}
			return null;
		}

		// Token: 0x0400796F RID: 31087
		private readonly SlotVector<ActiveSound> _trackedSounds = new SlotVector<ActiveSound>(4096);
	}
}
