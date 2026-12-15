using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000103 RID: 259
	public abstract class AWorldGenerationOption
	{
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06001814 RID: 6164 RVA: 0x004F19E8 File Offset: 0x004EFBE8
		// (remove) Token: 0x06001815 RID: 6165 RVA: 0x004F1A1C File Offset: 0x004EFC1C
		protected static event Action<AWorldGenerationOption> OnOptionStateChanged;

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x004F1A4F File Offset: 0x004EFC4F
		// (set) Token: 0x06001817 RID: 6167 RVA: 0x004F1A57 File Offset: 0x004EFC57
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				if (this._enabled == value)
				{
					return;
				}
				this._enabled = value;
				this.OnEnabledStateChanged();
				AWorldGenerationOption.OnOptionStateChanged(this);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06001818 RID: 6168
		protected abstract string KeyName { get; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06001819 RID: 6169
		public abstract string ServerConfigName { get; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x004F1A7B File Offset: 0x004EFC7B
		// (set) Token: 0x0600181B RID: 6171 RVA: 0x004F1A83 File Offset: 0x004EFC83
		public string[] SpecialSeedNames { get; protected set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x004F1A8C File Offset: 0x004EFC8C
		// (set) Token: 0x0600181D RID: 6173 RVA: 0x004F1A94 File Offset: 0x004EFC94
		public int[] SpecialSeedValues { get; protected set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x004F1A9D File Offset: 0x004EFC9D
		// (set) Token: 0x0600181F RID: 6175 RVA: 0x004F1AA5 File Offset: 0x004EFCA5
		public LocalizedText Description { get; private set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x004F1AAE File Offset: 0x004EFCAE
		// (set) Token: 0x06001821 RID: 6177 RVA: 0x004F1AB6 File Offset: 0x004EFCB6
		public LocalizedText Title { get; private set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001822 RID: 6178 RVA: 0x004F1ABF File Offset: 0x004EFCBF
		// (set) Token: 0x06001823 RID: 6179 RVA: 0x004F1AC7 File Offset: 0x004EFCC7
		private protected Asset<Texture2D> Texture { protected get; private set; }

		// Token: 0x06001824 RID: 6180 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void OnEnabledStateChanged()
		{
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x004F1AD0 File Offset: 0x004EFCD0
		public void Load()
		{
			if (this.Texture != null)
			{
				return;
			}
			this.Description = Language.GetText("UI." + this.KeyName);
			this.Title = Language.GetText("UI." + this.KeyName + "_Title");
			if (Main.dedServ)
			{
				return;
			}
			this.Texture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/" + this.KeyName, 1);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x004F1B4A File Offset: 0x004EFD4A
		public virtual UIElement ProvideUIElement()
		{
			return new UIImage(this.Texture)
			{
				Left = StyleDimension.FromPixels(-1f)
			};
		}

		// Token: 0x0400148F RID: 5263
		private bool _enabled;

		// Token: 0x04001490 RID: 5264
		public bool AutoGenEnabled;
	}
}
