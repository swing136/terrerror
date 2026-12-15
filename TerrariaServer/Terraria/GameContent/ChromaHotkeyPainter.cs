using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ReLogic.Peripherals.RGB;
using Terraria.GameInput;
using Terraria.Utilities;

namespace Terraria.GameContent
{
	// Token: 0x0200057A RID: 1402
	public class ChromaHotkeyPainter
	{
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060031E5 RID: 12773 RVA: 0x005CA7DE File Offset: 0x005C89DE
		public bool PotionAlert
		{
			get
			{
				return this._quickHealAlert != 0;
			}
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x005CA7EC File Offset: 0x005C89EC
		public void CollectBoundKeys()
		{
			foreach (KeyValuePair<string, ChromaHotkeyPainter.PaintKey> keyValuePair in this._keys)
			{
				keyValuePair.Value.Unbind();
			}
			this._keys.Clear();
			foreach (KeyValuePair<string, List<string>> keyValuePair2 in PlayerInput.CurrentProfile.InputModes[InputMode.Keyboard].KeyStatus)
			{
				this._keys.Add(keyValuePair2.Key, new ChromaHotkeyPainter.PaintKey(keyValuePair2.Key, keyValuePair2.Value));
			}
			foreach (KeyValuePair<string, ChromaHotkeyPainter.PaintKey> keyValuePair3 in this._keys)
			{
				keyValuePair3.Value.Bind();
			}
			this._wasdKeys = new List<ChromaHotkeyPainter.PaintKey>
			{
				this._keys["Up"],
				this._keys["Down"],
				this._keys["Left"],
				this._keys["Right"]
			};
			this._healKey = this._keys["QuickHeal"];
			this._mountKey = this._keys["QuickMount"];
			this._jumpKey = this._keys["Jump"];
			this._grappleKey = this._keys["Grapple"];
			this._throwKey = this._keys["Throw"];
			this._manaKey = this._keys["QuickMana"];
			this._buffKey = this._keys["QuickBuff"];
			this._smartCursorKey = this._keys["SmartCursor"];
			this._smartSelectKey = this._keys["SmartSelect"];
			this._reactiveKeys.Clear();
			this._xnaKeysInUse.Clear();
			foreach (KeyValuePair<string, ChromaHotkeyPainter.PaintKey> keyValuePair4 in this._keys)
			{
				this._xnaKeysInUse.AddRange(keyValuePair4.Value.GetXNAKeysInUse());
			}
			this._xnaKeysInUse = this._xnaKeysInUse.Distinct<Keys>().ToList<Keys>();
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x0001997E File Offset: 0x00017B7E
		[Old("Reactive keys are no longer used so this catch-all method isn't used")]
		public void PressKey(Keys key)
		{
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x005CAAB0 File Offset: 0x005C8CB0
		private ChromaHotkeyPainter.ReactiveRGBKey FindReactiveKey(Keys keyTarget)
		{
			return this._reactiveKeys.FirstOrDefault((ChromaHotkeyPainter.ReactiveRGBKey x) => x.XNAKey == keyTarget);
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x005CAAE4 File Offset: 0x005C8CE4
		public void Update()
		{
			this._player = Main.LocalPlayer;
			if (!FocusHelper.AllowChroma)
			{
				this.Step_ClearAll();
				return;
			}
			if (this.PotionAlert)
			{
				foreach (KeyValuePair<string, ChromaHotkeyPainter.PaintKey> keyValuePair in this._keys)
				{
					if (keyValuePair.Key != "QuickHeal")
					{
						keyValuePair.Value.SetClear();
					}
				}
				this.Step_QuickHeal();
			}
			else
			{
				this.Step_Movement();
				this.Step_QuickHeal();
			}
			if (Main.InGameUI.CurrentState == Main.ManageControlsMenu)
			{
				this.Step_ClearAll();
				this.Step_KeybindsMenu();
			}
			this.Step_UpdateReactiveKeys();
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x005CABA8 File Offset: 0x005C8DA8
		private void SetGroupColorBase(List<ChromaHotkeyPainter.PaintKey> keys, Color color)
		{
			foreach (ChromaHotkeyPainter.PaintKey paintKey in keys)
			{
				paintKey.SetSolid(color);
			}
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x005CABF4 File Offset: 0x005C8DF4
		private void SetGroupClear(List<ChromaHotkeyPainter.PaintKey> keys)
		{
			foreach (ChromaHotkeyPainter.PaintKey paintKey in keys)
			{
				paintKey.SetClear();
			}
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x005CAC40 File Offset: 0x005C8E40
		private void Step_KeybindsMenu()
		{
			this.SetGroupColorBase(this._wasdKeys, ChromaHotkeyPainter.PainterColors.MovementKeys);
			this._jumpKey.SetSolid(ChromaHotkeyPainter.PainterColors.MovementKeys);
			this._grappleKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickGrapple);
			this._mountKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickMount);
			this._quickHealAlert = 0;
			this._healKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickHealReady);
			this._manaKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickMana);
			this._throwKey.SetSolid(ChromaHotkeyPainter.PainterColors.Throw);
			this._smartCursorKey.SetSolid(ChromaHotkeyPainter.PainterColors.SmartCursor);
			this._smartSelectKey.SetSolid(ChromaHotkeyPainter.PainterColors.SmartSelect);
		}

		// Token: 0x060031ED RID: 12781 RVA: 0x005CACE8 File Offset: 0x005C8EE8
		private void Step_UpdateReactiveKeys()
		{
			using (List<ChromaHotkeyPainter.ReactiveRGBKey>.Enumerator enumerator = this._reactiveKeys.FindAll((ChromaHotkeyPainter.ReactiveRGBKey x) => x.Expired).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ChromaHotkeyPainter.ReactiveRGBKey key = enumerator.Current;
					key.Clear();
					if (!this._keys.Any((KeyValuePair<string, ChromaHotkeyPainter.PaintKey> x) => x.Value.UsesKey(key.XNAKey)))
					{
						key.Unbind();
					}
				}
			}
			this._reactiveKeys.RemoveAll((ChromaHotkeyPainter.ReactiveRGBKey x) => x.Expired);
			foreach (ChromaHotkeyPainter.ReactiveRGBKey reactiveRGBKey in this._reactiveKeys)
			{
				reactiveRGBKey.Update();
			}
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x005CADFC File Offset: 0x005C8FFC
		private void Step_ClearAll()
		{
			foreach (KeyValuePair<string, ChromaHotkeyPainter.PaintKey> keyValuePair in this._keys)
			{
				keyValuePair.Value.SetClear();
			}
		}

		// Token: 0x060031EF RID: 12783 RVA: 0x005CAE54 File Offset: 0x005C9054
		private void Step_SmartKeys()
		{
			ChromaHotkeyPainter.PaintKey smartCursorKey = this._smartCursorKey;
			ChromaHotkeyPainter.PaintKey smartSelectKey = this._smartSelectKey;
			if (this._player.dead || this._player.CCed || this._player.tongued || this._player.noItems)
			{
				smartCursorKey.SetClear();
				smartSelectKey.SetClear();
				return;
			}
			if (Main.SmartCursorWanted)
			{
				smartCursorKey.SetSolid(ChromaHotkeyPainter.PainterColors.SmartCursor);
			}
			else
			{
				smartCursorKey.SetClear();
			}
			if (this._player.controlTorch)
			{
				smartSelectKey.SetSolid(ChromaHotkeyPainter.PainterColors.SmartSelect);
				return;
			}
			smartSelectKey.SetClear();
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x005CAEEC File Offset: 0x005C90EC
		private void Step_Movement()
		{
			List<ChromaHotkeyPainter.PaintKey> wasdKeys = this._wasdKeys;
			bool flag = this._player.CCed || this._player.tongued;
			if (this._player.dead)
			{
				this.SetGroupClear(wasdKeys);
				return;
			}
			if (flag)
			{
				this.SetGroupColorBase(wasdKeys, ChromaHotkeyPainter.PainterColors.DangerKeyBlocked);
				return;
			}
			this.SetGroupColorBase(wasdKeys, ChromaHotkeyPainter.PainterColors.MovementKeys);
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x005CAF50 File Offset: 0x005C9150
		private void Step_Mount()
		{
			ChromaHotkeyPainter.PaintKey mountKey = this._mountKey;
			if (this._player.QuickMount_GetItemToUse() == null || this._player.dead)
			{
				mountKey.SetClear();
				return;
			}
			if (this._player.CCed || this._player.tongued || this._player.gravDir == -1f || this._player.noItems)
			{
				mountKey.SetSolid(ChromaHotkeyPainter.PainterColors.DangerKeyBlocked);
				if (this._player.gravDir == -1f)
				{
					mountKey.SetSolid(ChromaHotkeyPainter.PainterColors.DangerKeyBlocked * 0.6f);
				}
				return;
			}
			mountKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickMount);
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x005CAFFC File Offset: 0x005C91FC
		private void Step_Grapple()
		{
			ChromaHotkeyPainter.PaintKey grappleKey = this._grappleKey;
			if (this._player.QuickGrapple_GetItemToUse() == null || this._player.dead)
			{
				grappleKey.SetClear();
				return;
			}
			if (this._player.CCed || this._player.tongued || this._player.noItems)
			{
				grappleKey.SetSolid(ChromaHotkeyPainter.PainterColors.DangerKeyBlocked);
				return;
			}
			grappleKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickGrapple);
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x005CB070 File Offset: 0x005C9270
		private void Step_Jump()
		{
			ChromaHotkeyPainter.PaintKey jumpKey = this._jumpKey;
			if (this._player.dead)
			{
				jumpKey.SetClear();
				return;
			}
			if (this._player.CCed || this._player.tongued)
			{
				jumpKey.SetSolid(ChromaHotkeyPainter.PainterColors.DangerKeyBlocked);
				return;
			}
			jumpKey.SetSolid(ChromaHotkeyPainter.PainterColors.MovementKeys);
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x005CB0CC File Offset: 0x005C92CC
		private void Step_QuickHeal()
		{
			ChromaHotkeyPainter.PaintKey healKey = this._healKey;
			if (this._player.QuickHeal_GetItemToUse() == null || this._player.dead)
			{
				healKey.SetClear();
				this._quickHealAlert = 0;
				return;
			}
			if (this._player.potionDelay > 0)
			{
				float lerpValue = Utils.GetLerpValue((float)this._player.potionDelayTime, 0f, (float)this._player.potionDelay, true);
				Color solid = Color.Lerp(ChromaHotkeyPainter.PainterColors.DangerKeyBlocked, ChromaHotkeyPainter.PainterColors.QuickHealCooldown, lerpValue) * lerpValue * lerpValue * lerpValue;
				healKey.SetSolid(solid);
				this._quickHealAlert = 0;
				return;
			}
			if (this._player.statLife == this._player.statLifeMax2)
			{
				healKey.SetClear();
				this._quickHealAlert = 0;
				return;
			}
			if ((float)this._player.statLife <= (float)this._player.statLifeMax2 / 4f)
			{
				if (this._quickHealAlert != 1)
				{
					this._quickHealAlert = 1;
					healKey.SetAlert(Color.Black, ChromaHotkeyPainter.PainterColors.QuickHealReadyUrgent, -1f, 2f);
				}
				return;
			}
			if ((float)this._player.statLife <= (float)this._player.statLifeMax2 / 2f)
			{
				if (this._quickHealAlert != 2)
				{
					this._quickHealAlert = 2;
					healKey.SetAlert(Color.Black, ChromaHotkeyPainter.PainterColors.QuickHealReadyUrgent, -1f, 2f);
				}
				return;
			}
			healKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickHealReady);
			this._quickHealAlert = 0;
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x005CB23C File Offset: 0x005C943C
		private void Step_QuickMana()
		{
			ChromaHotkeyPainter.PaintKey manaKey = this._manaKey;
			if (this._player.QuickMana_GetItemToUse() == null || this._player.dead || this._player.statMana == this._player.statManaMax2)
			{
				manaKey.SetClear();
				return;
			}
			manaKey.SetSolid(ChromaHotkeyPainter.PainterColors.QuickMana);
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x005CB294 File Offset: 0x005C9494
		private void Step_Throw()
		{
			ChromaHotkeyPainter.PaintKey throwKey = this._throwKey;
			Item heldItem = this._player.HeldItem;
			if (this._player.dead || this._player.HeldItem.favorited || this._player.noThrow > 0)
			{
				throwKey.SetClear();
				return;
			}
			if (this._player.CCed || this._player.tongued || this._player.noItems)
			{
				throwKey.SetClear();
				return;
			}
			throwKey.SetSolid(ChromaHotkeyPainter.PainterColors.Throw);
		}

		// Token: 0x04006126 RID: 24870
		private readonly Dictionary<string, ChromaHotkeyPainter.PaintKey> _keys = new Dictionary<string, ChromaHotkeyPainter.PaintKey>();

		// Token: 0x04006127 RID: 24871
		private readonly List<ChromaHotkeyPainter.ReactiveRGBKey> _reactiveKeys = new List<ChromaHotkeyPainter.ReactiveRGBKey>();

		// Token: 0x04006128 RID: 24872
		private List<Keys> _xnaKeysInUse = new List<Keys>();

		// Token: 0x04006129 RID: 24873
		private Player _player;

		// Token: 0x0400612A RID: 24874
		private int _quickHealAlert;

		// Token: 0x0400612B RID: 24875
		private List<ChromaHotkeyPainter.PaintKey> _wasdKeys = new List<ChromaHotkeyPainter.PaintKey>();

		// Token: 0x0400612C RID: 24876
		private ChromaHotkeyPainter.PaintKey _healKey;

		// Token: 0x0400612D RID: 24877
		private ChromaHotkeyPainter.PaintKey _mountKey;

		// Token: 0x0400612E RID: 24878
		private ChromaHotkeyPainter.PaintKey _jumpKey;

		// Token: 0x0400612F RID: 24879
		private ChromaHotkeyPainter.PaintKey _grappleKey;

		// Token: 0x04006130 RID: 24880
		private ChromaHotkeyPainter.PaintKey _throwKey;

		// Token: 0x04006131 RID: 24881
		private ChromaHotkeyPainter.PaintKey _manaKey;

		// Token: 0x04006132 RID: 24882
		private ChromaHotkeyPainter.PaintKey _buffKey;

		// Token: 0x04006133 RID: 24883
		private ChromaHotkeyPainter.PaintKey _smartCursorKey;

		// Token: 0x04006134 RID: 24884
		private ChromaHotkeyPainter.PaintKey _smartSelectKey;

		// Token: 0x0200057B RID: 1403
		private class ReactiveRGBKey
		{
			// Token: 0x1700042A RID: 1066
			// (get) Token: 0x060031F8 RID: 12792 RVA: 0x005CB355 File Offset: 0x005C9555
			public bool Expired
			{
				get
				{
					return this._expireTime < Main.gameTimeCache.TotalGameTime;
				}
			}

			// Token: 0x060031F9 RID: 12793 RVA: 0x005CB36C File Offset: 0x005C956C
			public ReactiveRGBKey(Keys key, Color color, TimeSpan duration, string whatIsThisKeyFor)
			{
				this._color = color;
				this.XNAKey = key;
				this.WhatIsThisKeyFor = whatIsThisKeyFor;
				this._duration = duration;
				this._startTime = Main.gameTimeCache.TotalGameTime;
			}

			// Token: 0x060031FA RID: 12794 RVA: 0x005CB3A4 File Offset: 0x005C95A4
			public void Update()
			{
				float amount = (float)Utils.GetLerpValue(this._startTime.TotalSeconds, this._expireTime.TotalSeconds, Main.gameTimeCache.TotalGameTime.TotalSeconds, true);
				this._rgbKey.SetSolid(Color.Lerp(this._color, Color.Black, amount));
			}

			// Token: 0x060031FB RID: 12795 RVA: 0x005CB3FD File Offset: 0x005C95FD
			public void Clear()
			{
				this._rgbKey.Clear();
			}

			// Token: 0x060031FC RID: 12796 RVA: 0x005CB40A File Offset: 0x005C960A
			public void Unbind()
			{
				Main.Chroma.UnbindKey(this.XNAKey);
			}

			// Token: 0x060031FD RID: 12797 RVA: 0x005CB41C File Offset: 0x005C961C
			public void Bind()
			{
				this._rgbKey = Main.Chroma.BindKey(this.XNAKey, this.WhatIsThisKeyFor);
			}

			// Token: 0x060031FE RID: 12798 RVA: 0x005CB43A File Offset: 0x005C963A
			public void Refresh()
			{
				this._startTime = Main.gameTimeCache.TotalGameTime;
				this._expireTime = this._startTime;
				this._expireTime.Add(this._duration);
			}

			// Token: 0x04006135 RID: 24885
			public readonly Keys XNAKey;

			// Token: 0x04006136 RID: 24886
			public readonly string WhatIsThisKeyFor;

			// Token: 0x04006137 RID: 24887
			private readonly Color _color;

			// Token: 0x04006138 RID: 24888
			private readonly TimeSpan _duration;

			// Token: 0x04006139 RID: 24889
			private TimeSpan _startTime;

			// Token: 0x0400613A RID: 24890
			private TimeSpan _expireTime;

			// Token: 0x0400613B RID: 24891
			private RgbKey _rgbKey;
		}

		// Token: 0x0200057C RID: 1404
		private class PaintKey
		{
			// Token: 0x060031FF RID: 12799 RVA: 0x005CB46C File Offset: 0x005C966C
			public PaintKey(string triggerName, List<string> keys)
			{
				this._triggerName = triggerName;
				this._xnaKeys = new List<Keys>();
				using (List<string>.Enumerator enumerator = keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Keys item;
						if (Enum.TryParse<Keys>(enumerator.Current, true, out item))
						{
							this._xnaKeys.Add(item);
						}
					}
				}
				this._rgbKeys = new List<RgbKey>();
			}

			// Token: 0x06003200 RID: 12800 RVA: 0x005CB4EC File Offset: 0x005C96EC
			public void Unbind()
			{
				foreach (RgbKey rgbKey in this._rgbKeys)
				{
					Main.Chroma.UnbindKey(rgbKey.Key);
				}
			}

			// Token: 0x06003201 RID: 12801 RVA: 0x005CB548 File Offset: 0x005C9748
			public void Bind()
			{
				foreach (Keys keys in this._xnaKeys)
				{
					this._rgbKeys.Add(Main.Chroma.BindKey(keys, this._triggerName));
				}
				this._rgbKeys = this._rgbKeys.Distinct<RgbKey>().ToList<RgbKey>();
			}

			// Token: 0x06003202 RID: 12802 RVA: 0x005CB5C8 File Offset: 0x005C97C8
			public void SetSolid(Color color)
			{
				foreach (RgbKey rgbKey in this._rgbKeys)
				{
					rgbKey.SetSolid(color);
				}
			}

			// Token: 0x06003203 RID: 12803 RVA: 0x005CB61C File Offset: 0x005C981C
			public void SetClear()
			{
				foreach (RgbKey rgbKey in this._rgbKeys)
				{
					rgbKey.Clear();
				}
			}

			// Token: 0x06003204 RID: 12804 RVA: 0x005CB66C File Offset: 0x005C986C
			public bool UsesKey(Keys key)
			{
				return this._xnaKeys.Contains(key);
			}

			// Token: 0x06003205 RID: 12805 RVA: 0x005CB67C File Offset: 0x005C987C
			public void SetAlert(Color colorBase, Color colorFlash, float time, float flashesPerSecond)
			{
				if (time == -1f)
				{
					time = 10000f;
				}
				foreach (RgbKey rgbKey in this._rgbKeys)
				{
					rgbKey.SetFlashing(colorBase, colorFlash, time, flashesPerSecond);
				}
			}

			// Token: 0x06003206 RID: 12806 RVA: 0x005CB6E0 File Offset: 0x005C98E0
			public List<Keys> GetXNAKeysInUse()
			{
				return new List<Keys>(this._xnaKeys);
			}

			// Token: 0x0400613C RID: 24892
			private string _triggerName;

			// Token: 0x0400613D RID: 24893
			private List<Keys> _xnaKeys;

			// Token: 0x0400613E RID: 24894
			private List<RgbKey> _rgbKeys;
		}

		// Token: 0x0200057D RID: 1405
		private static class PainterColors
		{
			// Token: 0x0400613F RID: 24895
			private const float HOTKEY_COLOR_MULTIPLIER = 1f;

			// Token: 0x04006140 RID: 24896
			public static readonly Color MovementKeys = Color.Gray * 1f;

			// Token: 0x04006141 RID: 24897
			public static readonly Color QuickMount = Color.RoyalBlue * 1f;

			// Token: 0x04006142 RID: 24898
			public static readonly Color QuickGrapple = Color.Lerp(Color.RoyalBlue, Color.Blue, 0.5f) * 1f;

			// Token: 0x04006143 RID: 24899
			public static readonly Color QuickHealReady = Color.Pink * 1f;

			// Token: 0x04006144 RID: 24900
			public static readonly Color QuickHealReadyUrgent = Color.DeepPink * 1f;

			// Token: 0x04006145 RID: 24901
			public static readonly Color QuickHealCooldown = Color.HotPink * 0.5f * 1f;

			// Token: 0x04006146 RID: 24902
			public static readonly Color QuickMana = new Color(40, 0, 230) * 1f;

			// Token: 0x04006147 RID: 24903
			public static readonly Color Throw = Color.Red * 0.2f * 1f;

			// Token: 0x04006148 RID: 24904
			public static readonly Color SmartCursor = Color.Gold;

			// Token: 0x04006149 RID: 24905
			public static readonly Color SmartSelect = Color.Goldenrod;

			// Token: 0x0400614A RID: 24906
			public static readonly Color DangerKeyBlocked = Color.Red * 1f;
		}
	}
}
