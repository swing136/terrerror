using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000165 RID: 357
	public abstract class AWorldGenerationOption
	{
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06001C76 RID: 7286 RVA: 0x00526344 File Offset: 0x00524544
		// (remove) Token: 0x06001C77 RID: 7287 RVA: 0x00526378 File Offset: 0x00524578
		protected static event Action<AWorldGenerationOption> OnOptionStateChanged;

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x005263AB File Offset: 0x005245AB
		// (set) Token: 0x06001C79 RID: 7289 RVA: 0x005263B3 File Offset: 0x005245B3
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

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06001C7A RID: 7290
		protected abstract string KeyName { get; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06001C7B RID: 7291
		public abstract string ServerConfigName { get; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06001C7C RID: 7292 RVA: 0x005263D7 File Offset: 0x005245D7
		// (set) Token: 0x06001C7D RID: 7293 RVA: 0x005263DF File Offset: 0x005245DF
		public string[] SpecialSeedNames { get; protected set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001C7E RID: 7294 RVA: 0x005263E8 File Offset: 0x005245E8
		// (set) Token: 0x06001C7F RID: 7295 RVA: 0x005263F0 File Offset: 0x005245F0
		public int[] SpecialSeedValues { get; protected set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001C80 RID: 7296 RVA: 0x005263F9 File Offset: 0x005245F9
		// (set) Token: 0x06001C81 RID: 7297 RVA: 0x00526401 File Offset: 0x00524601
		public LocalizedText Description { get; private set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x0052640A File Offset: 0x0052460A
		// (set) Token: 0x06001C83 RID: 7299 RVA: 0x00526412 File Offset: 0x00524612
		public LocalizedText Title { get; private set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x0052641B File Offset: 0x0052461B
		// (set) Token: 0x06001C85 RID: 7301 RVA: 0x00526423 File Offset: 0x00524623
		private protected Asset<Texture2D> Texture { protected get; private set; }

		// Token: 0x06001C86 RID: 7302 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void OnEnabledStateChanged()
		{
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x0052642C File Offset: 0x0052462C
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

		// Token: 0x06001C88 RID: 7304 RVA: 0x005264A6 File Offset: 0x005246A6
		public virtual UIElement ProvideUIElement()
		{
			return new UIImage(this.Texture)
			{
				Left = StyleDimension.FromPixels(-1f)
			};
		}

		// Token: 0x04001774 RID: 6004
		private bool _enabled;

		// Token: 0x04001775 RID: 6005
		public bool AutoGenEnabled;
	}
}
