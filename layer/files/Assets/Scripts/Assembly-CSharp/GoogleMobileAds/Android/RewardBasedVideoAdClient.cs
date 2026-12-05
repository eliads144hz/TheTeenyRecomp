using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android
{
	public class RewardBasedVideoAdClient : AndroidJavaProxy, IRewardBasedVideoAdClient
	{
		private AndroidJavaObject androidRewardBasedVideo;

		private EventHandler<EventArgs> OnAdLoaded__BackingField;

		private EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad__BackingField;

		private EventHandler<EventArgs> OnAdOpening__BackingField;

		private EventHandler<EventArgs> OnAdStarted__BackingField;

		private EventHandler<EventArgs> OnAdClosed__BackingField;

		private EventHandler<Reward> OnAdRewarded__BackingField;

		private EventHandler<EventArgs> OnAdLeavingApplication__BackingField;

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

		public RewardBasedVideoAdClient()
			: base((string)null)
		{
		}

		public void CreateRewardBasedVideoAd()
		{
		}

		public void LoadAd(AdRequest request, string adUnitId)
		{
		}

		public bool IsLoaded()
		{
			return false;
		}

		public void ShowRewardBasedVideoAd()
		{
		}

		public void DestroyRewardBasedVideoAd()
		{
		}

		private void onAdLoaded()
		{
		}

		private void onAdFailedToLoad(string errorReason)
		{
		}

		private void onAdOpened()
		{
		}

		private void onAdStarted()
		{
		}

		private void onAdClosed()
		{
		}

		private void onAdRewarded(string type, float amount)
		{
		}

		private void onAdLeftApplication()
		{
		}
	}
}
