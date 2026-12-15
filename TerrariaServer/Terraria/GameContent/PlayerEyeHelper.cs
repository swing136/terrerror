using System;

namespace Terraria.GameContent
{
	// Token: 0x02000532 RID: 1330
	public struct PlayerEyeHelper
	{
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x005B8FDC File Offset: 0x005B71DC
		// (set) Token: 0x0600305B RID: 12379 RVA: 0x005B8FE4 File Offset: 0x005B71E4
		public int EyeFrameToShow { get; private set; }

		// Token: 0x0600305C RID: 12380 RVA: 0x005B8FED File Offset: 0x005B71ED
		public void Update(Player player)
		{
			this.SetStateByPlayerInfo(player);
			this.UpdateEyeFrameToShow(player);
			this._timeInState++;
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x005B900C File Offset: 0x005B720C
		private void UpdateEyeFrameToShow(Player player)
		{
			PlayerEyeHelper.EyeFrame eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeOpen;
			switch (this._state)
			{
			case PlayerEyeHelper.EyeState.NormalBlinking:
			{
				int num = this._timeInState % 240 - 234;
				if (num >= 4)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				else if (num >= 2)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				else if (num >= 0)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeOpen;
				}
				break;
			}
			case PlayerEyeHelper.EyeState.InStorm:
			case PlayerEyeHelper.EyeState.LowMana:
				if (this._timeInState % 120 - 114 >= 0)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				break;
			case PlayerEyeHelper.EyeState.InBed:
			{
				PlayerEyeHelper.EyeFrame eyeFrame = this.DoesPlayerCountAsModeratelyDamaged(player) ? PlayerEyeHelper.EyeFrame.EyeHalfClosed : PlayerEyeHelper.EyeFrame.EyeOpen;
				this._timeInState = player.sleeping.timeSleeping;
				if (this._timeInState < 60)
				{
					eyeFrameToShow = eyeFrame;
				}
				else if (this._timeInState < 120)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				break;
			}
			case PlayerEyeHelper.EyeState.JustTookDamage:
				eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				break;
			case PlayerEyeHelper.EyeState.IsModeratelyDamaged:
			case PlayerEyeHelper.EyeState.IsTipsy:
			case PlayerEyeHelper.EyeState.IsPoisoned:
				if (this._timeInState % 120 - 100 >= 0)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				break;
			case PlayerEyeHelper.EyeState.IsBlind:
				eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				break;
			}
			this.EyeFrameToShow = (int)eyeFrameToShow;
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x005B9100 File Offset: 0x005B7300
		private void SetStateByPlayerInfo(Player player)
		{
			if (player.blackout || player.blind)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsBlind, false);
				return;
			}
			if (this._state == PlayerEyeHelper.EyeState.JustTookDamage && this._timeInState < 20)
			{
				return;
			}
			if (player.sleeping.isSleeping)
			{
				bool resetStateTimerEvenIfAlreadyInState = player.itemAnimation > 0;
				this.SwitchToState(PlayerEyeHelper.EyeState.InBed, resetStateTimerEvenIfAlreadyInState);
				return;
			}
			if (this.DoesPlayerCountAsModeratelyDamaged(player))
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsModeratelyDamaged, false);
				return;
			}
			if (player.tipsy)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsTipsy, false);
				return;
			}
			if (player.poisoned || player.venom || player.starving || player.chlorophyteSpore)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsPoisoned, false);
				return;
			}
			if (player.statMana == 0)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.LowMana, false);
				return;
			}
			bool flag = player.ZoneSandstorm || (player.ZoneSnow && Main.IsItRaining);
			if (player.behindBackWall)
			{
				flag = false;
			}
			if (flag)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.InStorm, false);
				return;
			}
			this.SwitchToState(PlayerEyeHelper.EyeState.NormalBlinking, false);
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x005B91F1 File Offset: 0x005B73F1
		private void SwitchToState(PlayerEyeHelper.EyeState newState, bool resetStateTimerEvenIfAlreadyInState = false)
		{
			if (this._state == newState && !resetStateTimerEvenIfAlreadyInState)
			{
				return;
			}
			this._state = newState;
			this._timeInState = 0;
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x005B920E File Offset: 0x005B740E
		private bool DoesPlayerCountAsModeratelyDamaged(Player player)
		{
			return (float)player.statLife <= (float)player.statLifeMax2 * 0.25f;
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x005B9229 File Offset: 0x005B7429
		public void BlinkBecausePlayerGotHurt()
		{
			this.SwitchToState(PlayerEyeHelper.EyeState.JustTookDamage, true);
		}

		// Token: 0x0400601F RID: 24607
		private PlayerEyeHelper.EyeState _state;

		// Token: 0x04006020 RID: 24608
		private int _timeInState;

		// Token: 0x04006022 RID: 24610
		private const int TimeToActDamaged = 20;

		// Token: 0x02000533 RID: 1331
		private enum EyeFrame
		{
			// Token: 0x04006024 RID: 24612
			EyeOpen,
			// Token: 0x04006025 RID: 24613
			EyeHalfClosed,
			// Token: 0x04006026 RID: 24614
			EyeClosed
		}

		// Token: 0x02000534 RID: 1332
		private enum EyeState
		{
			// Token: 0x04006028 RID: 24616
			NormalBlinking,
			// Token: 0x04006029 RID: 24617
			InStorm,
			// Token: 0x0400602A RID: 24618
			InBed,
			// Token: 0x0400602B RID: 24619
			JustTookDamage,
			// Token: 0x0400602C RID: 24620
			IsModeratelyDamaged,
			// Token: 0x0400602D RID: 24621
			IsBlind,
			// Token: 0x0400602E RID: 24622
			IsTipsy,
			// Token: 0x0400602F RID: 24623
			IsPoisoned,
			// Token: 0x04006030 RID: 24624
			LowMana
		}
	}
}
