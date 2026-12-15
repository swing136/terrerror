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
	// Token: 0x02000592 RID: 1426
	public class ChromaHotkeyPainter
	{
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x0600323B RID: 12859 RVA: 0x005CDAF4 File Offset: 0x005CBCF4
		public bool PotionAlert
		{
			get
			{
				return this._quickHealAlert != 0;
			}
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x005CDB00 File Offset: 0x005CBD00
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

		// Token: 0x0600323D RID: 12861 RVA: 0x0000B7AA File Offset: 0x000099AA
		[Old("Reactive keys are no longer used so this catch-all method isn't used")]
		public void PressKey(Keys key)
		{
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x005CDDC4 File Offset: 0x005CBFC4
		private ChromaHotkeyPainter.ReactiveRGBKey FindReactiveKey(Keys keyTarget)
		{
			return this._reactiveKeys.FirstOrDefault((ChromaHotkeyPainter.ReactiveRGBKey x) => x.XNAKey == keyTarget);
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x005CDDF8 File Offset: 0x005CBFF8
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

		// Token: 0x06003240 RID: 12864 RVA: 0x005CDEBC File Offset: 0x005CC0BC
		private void SetGroupColorBase(List<ChromaHotkeyPainter.PaintKey> keys, Color color)
		{
			foreach (ChromaHotkeyPainter.PaintKey paintKey in keys)
			{
				paintKey.SetSolid(color);
			}
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x005CDF08 File Offset: 0x005CC108
		private void SetGroupClear(List<ChromaHotkeyPainter.PaintKey> keys)
		{
			foreach (ChromaHotkeyPainter.PaintKey paintKey in keys)
			{
				paintKey.SetClear();
			}
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x005CDF54 File Offset: 0x005CC154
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

		// Token: 0x06003243 RID: 12867 RVA: 0x005CDFFC File Offset: 0x005CC1FC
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

		// Token: 0x06003244 RID: 12868 RVA: 0x005CE110 File Offset: 0x005CC310
		private void Step_ClearAll()
		{
			foreach (KeyValuePair<string, ChromaHotkeyPainter.PaintKey> keyValuePair in this._keys)
			{
				keyValuePair.Value.SetClear();
			}
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x005CE168 File Offset: 0x005CC368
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

		// Token: 0x06003246 RID: 12870 RVA: 0x005CE200 File Offset: 0x005CC400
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

		// Token: 0x06003247 RID: 12871 RVA: 0x005CE264 File Offset: 0x005CC464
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

		// Token: 0x06003248 RID: 12872 RVA: 0x005CE310 File Offset: 0x005CC510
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

		// Token: 0x06003249 RID: 12873 RVA: 0x005CE384 File Offset: 0x005CC584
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

		// Token: 0x0600324A RID: 12874 RVA: 0x005CE3E0 File Offset: 0x005CC5E0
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

		// Token: 0x0600324B RID: 12875 RVA: 0x005CE550 File Offset: 0x005CC750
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

		// Token: 0x0600324C RID: 12876 RVA: 0x005CE5A8 File Offset: 0x005CC7A8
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

		// Token: 0x040061C2 RID: 25026
		private readonly Dictionary<string, ChromaHotkeyPainter.PaintKey> _keys = new Dictionary<string, ChromaHotkeyPainter.PaintKey>();

		// Token: 0x040061C3 RID: 25027
		private readonly List<ChromaHotkeyPainter.ReactiveRGBKey> _reactiveKeys = new List<ChromaHotkeyPainter.ReactiveRGBKey>();

		// Token: 0x040061C4 RID: 25028
		private List<Keys> _xnaKeysInUse = new List<Keys>();

		// Token: 0x040061C5 RID: 25029
		private Player _player;

		// Token: 0x040061C6 RID: 25030
		private int _quickHealAlert;

		// Token: 0x040061C7 RID: 25031
		private List<ChromaHotkeyPainter.PaintKey> _wasdKeys = new List<ChromaHotkeyPainter.PaintKey>();

		// Token: 0x040061C8 RID: 25032
		private ChromaHotkeyPainter.PaintKey _healKey;

		// Token: 0x040061C9 RID: 25033
		private ChromaHotkeyPainter.PaintKey _mountKey;

		// Token: 0x040061CA RID: 25034
		private ChromaHotkeyPainter.PaintKey _jumpKey;

		// Token: 0x040061CB RID: 25035
		private ChromaHotkeyPainter.PaintKey _grappleKey;

		// Token: 0x040061CC RID: 25036
		private ChromaHotkeyPainter.PaintKey _throwKey;

		// Token: 0x040061CD RID: 25037
		private ChromaHotkeyPainter.PaintKey _manaKey;

		// Token: 0x040061CE RID: 25038
		private ChromaHotkeyPainter.PaintKey _buffKey;

		// Token: 0x040061CF RID: 25039
		private ChromaHotkeyPainter.PaintKey _smartCursorKey;

		// Token: 0x040061D0 RID: 25040
		private ChromaHotkeyPainter.PaintKey _smartSelectKey;

		// Token: 0x02000593 RID: 1427
		private class ReactiveRGBKey
		{
			// Token: 0x1700043B RID: 1083
			// (get) Token: 0x0600324E RID: 12878 RVA: 0x005CE669 File Offset: 0x005CC869
			public bool Expired
			{
				get
				{
					return this._expireTime < Main.gameTimeCache.TotalGameTime;
				}
			}

			// Token: 0x0600324F RID: 12879 RVA: 0x005CE680 File Offset: 0x005CC880
			public ReactiveRGBKey(Keys key, Color color, TimeSpan duration, string whatIsThisKeyFor)
			{
				this._color = color;
				this.XNAKey = key;
				this.WhatIsThisKeyFor = whatIsThisKeyFor;
				this._duration = duration;
				this._startTime = Main.gameTimeCache.TotalGameTime;
			}

			// Token: 0x06003250 RID: 12880 RVA: 0x005CE6B8 File Offset: 0x005CC8B8
			public void Update()
			{
				float amount = (float)Utils.GetLerpValue(this._startTime.TotalSeconds, this._expireTime.TotalSeconds, Main.gameTimeCache.TotalGameTime.TotalSeconds, true);
				this._rgbKey.SetSolid(Color.Lerp(this._color, Color.Black, amount));
			}

			// Token: 0x06003251 RID: 12881 RVA: 0x005CE711 File Offset: 0x005CC911
			public void Clear()
			{
				this._rgbKey.Clear();
			}

			// Token: 0x06003252 RID: 12882 RVA: 0x005CE71E File Offset: 0x005CC91E
			public void Unbind()
			{
				Main.Chroma.UnbindKey(this.XNAKey);
			}

			// Token: 0x06003253 RID: 12883 RVA: 0x005CE730 File Offset: 0x005CC930
			public void Bind()
			{
				this._rgbKey = Main.Chroma.BindKey(this.XNAKey, this.WhatIsThisKeyFor);
			}

			// Token: 0x06003254 RID: 12884 RVA: 0x005CE74E File Offset: 0x005CC94E
			public void Refresh()
			{
				this._startTime = Main.gameTimeCache.TotalGameTime;
				this._expireTime = this._startTime;
				this._expireTime.Add(this._duration);
			}

			// Token: 0x040061D1 RID: 25041
			public readonly Keys XNAKey;

			// Token: 0x040061D2 RID: 25042
			public readonly string WhatIsThisKeyFor;

			// Token: 0x040061D3 RID: 25043
			private readonly Color _color;

			// Token: 0x040061D4 RID: 25044
			private readonly TimeSpan _duration;

			// Token: 0x040061D5 RID: 25045
			private TimeSpan _startTime;

			// Token: 0x040061D6 RID: 25046
			private TimeSpan _expireTime;

			// Token: 0x040061D7 RID: 25047
			private RgbKey _rgbKey;
		}

		// Token: 0x02000594 RID: 1428
		private class PaintKey
		{
			// Token: 0x06003255 RID: 12885 RVA: 0x005CE780 File Offset: 0x005CC980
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

			// Token: 0x06003256 RID: 12886 RVA: 0x005CE800 File Offset: 0x005CCA00
			public void Unbind()
			{
				foreach (RgbKey rgbKey in this._rgbKeys)
				{
					Main.Chroma.UnbindKey(rgbKey.Key);
				}
			}

			// Token: 0x06003257 RID: 12887 RVA: 0x005CE85C File Offset: 0x005CCA5C
			public void Bind()
			{
				foreach (Keys keys in this._xnaKeys)
				{
					this._rgbKeys.Add(Main.Chroma.BindKey(keys, this._triggerName));
				}
				this._rgbKeys = this._rgbKeys.Distinct<RgbKey>().ToList<RgbKey>();
			}

			// Token: 0x06003258 RID: 12888 RVA: 0x005CE8DC File Offset: 0x005CCADC
			public void SetSolid(Color color)
			{
				foreach (RgbKey rgbKey in this._rgbKeys)
				{
					rgbKey.SetSolid(color);
				}
			}

			// Token: 0x06003259 RID: 12889 RVA: 0x005CE930 File Offset: 0x005CCB30
			public void SetClear()
			{
				foreach (RgbKey rgbKey in this._rgbKeys)
				{
					rgbKey.Clear();
				}
			}

			// Token: 0x0600325A RID: 12890 RVA: 0x005CE980 File Offset: 0x005CCB80
			public bool UsesKey(Keys key)
			{
				return this._xnaKeys.Contains(key);
			}

			// Token: 0x0600325B RID: 12891 RVA: 0x005CE990 File Offset: 0x005CCB90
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

			// Token: 0x0600325C RID: 12892 RVA: 0x005CE9F4 File Offset: 0x005CCBF4
			public List<Keys> GetXNAKeysInUse()
			{
				return new List<Keys>(this._xnaKeys);
			}

			// Token: 0x040061D8 RID: 25048
			private string _triggerName;

			// Token: 0x040061D9 RID: 25049
			private List<Keys> _xnaKeys;

			// Token: 0x040061DA RID: 25050
			private List<RgbKey> _rgbKeys;
		}

		// Token: 0x02000595 RID: 1429
		private static class PainterColors
		{
			// Token: 0x040061DB RID: 25051
			private const float HOTKEY_COLOR_MULTIPLIER = 1f;

			// Token: 0x040061DC RID: 25052
			public static readonly Color MovementKeys = Color.Gray * 1f;

			// Token: 0x040061DD RID: 25053
			public static readonly Color QuickMount = Color.RoyalBlue * 1f;

			// Token: 0x040061DE RID: 25054
			public static readonly Color QuickGrapple = Color.Lerp(Color.RoyalBlue, Color.Blue, 0.5f) * 1f;

			// Token: 0x040061DF RID: 25055
			public static readonly Color QuickHealReady = Color.Pink * 1f;

			// Token: 0x040061E0 RID: 25056
			public static readonly Color QuickHealReadyUrgent = Color.DeepPink * 1f;

			// Token: 0x040061E1 RID: 25057
			public static readonly Color QuickHealCooldown = Color.HotPink * 0.5f * 1f;

			// Token: 0x040061E2 RID: 25058
			public static readonly Color QuickMana = new Color(40, 0, 230) * 1f;

			// Token: 0x040061E3 RID: 25059
			public static readonly Color Throw = Color.Red * 0.2f * 1f;

			// Token: 0x040061E4 RID: 25060
			public static readonly Color SmartCursor = Color.Gold;

			// Token: 0x040061E5 RID: 25061
			public static readonly Color SmartSelect = Color.Goldenrod;

			// Token: 0x040061E6 RID: 25062
			public static readonly Color DangerKeyBlocked = Color.Red * 1f;
		}
	}
}
