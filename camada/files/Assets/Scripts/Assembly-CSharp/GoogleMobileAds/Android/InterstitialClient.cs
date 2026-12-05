using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android
{
	public class InterstitialClient : AndroidJavaProxy, IInterstitialClient
	{
		private AndroidJavaObject interstitial;

		private EventHandler<EventArgs> OnAdLoaded__BackingField;

		private EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad__BackingField;

		private EventHandler<EventArgs> OnAdOpening__BackingField;

		private EventHandler<EventArgs> OnAdClosed__BackingField;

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

		public event EventHandler<EventArgs> OnAdClosed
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

		public InterstitialClient()
			: base((string)null)
		{
		}

		public void CreateInterstitialAd(string adUnitId)
		{
		}

		public void LoadAd(AdRequest request)
		{
		}

		public bool IsLoaded()
		{
			return false;
		}

		public void ShowInterstitial()
		{
		}

		public void DestroyInterstitial()
		{
		}

		public void onAdLoaded()
		{
		}

		public void onAdFailedToLoad(string errorReason)
		{
		}

		public void onAdOpened()
		{
		}

		public void onAdClosed()
		{
		}

		public void onAdLeftApplication()
		{
		}
	}
}
