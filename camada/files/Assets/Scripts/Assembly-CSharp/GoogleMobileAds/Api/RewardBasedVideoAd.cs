using System;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class RewardBasedVideoAd
	{
		private IRewardBasedVideoAdClient client;

		private static readonly RewardBasedVideoAd instance;

		private EventHandler<EventArgs> OnAdLoaded__BackingField;

		private EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad__BackingField;

		private EventHandler<EventArgs> OnAdOpening__BackingField;

		private EventHandler<EventArgs> OnAdStarted__BackingField;

		private EventHandler<EventArgs> OnAdClosed__BackingField;

		private EventHandler<Reward> OnAdRewarded__BackingField;

		private EventHandler<EventArgs> OnAdLeavingApplication__BackingField;

		public static RewardBasedVideoAd Instance
		{
			get
			{
				return null;
			}
		}

		public event EventHandler<EventArgs> OnAdLoaded
		{
			add
			{
			}
			remove
			{
			}
		}

		public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
		{
			add
			{
			}
			remove
			{
			}
		}

		public event EventHandler<EventArgs> OnAdOpening
		{
			add
			{
			}
			remove
			{
			}
		}

		public event EventHandler<EventArgs> OnAdStarted
		{
			add
			{
			}
			remove
			{
			}
		}

		public event EventHandler<EventArgs> OnAdClosed
		{
			add
			{
			}
			remove
			{
			}
		}

		public event EventHandler<Reward> OnAdRewarded
		{
			add
			{
			}
			remove
			{
			}
		}

		public event EventHandler<EventArgs> OnAdLeavingApplication
		{
			add
			{
			}
			remove
			{
			}
		}

		private RewardBasedVideoAd()
		{
		}

		public void LoadAd(AdRequest request, string adUnitId)
		{
		}

		public bool IsLoaded()
		{
			return false;
		}

		public void Show()
		{
		}
	}
}
