using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android
{
	public class BannerClient : AndroidJavaProxy, IBannerClient
	{
		private AndroidJavaObject bannerView;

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

		public BannerClient()
			: base((string)null)
		{
		}

		public void CreateBannerView(string adUnitId, AdSize adSize, AdPosition position)
		{
		}

		public void CreateBannerView(string adUnitId, AdSize adSize, int x, int y)
		{
		}

		public void LoadAd(AdRequest request)
		{
		}

		public void ShowBannerView()
		{
		}

		public void HideBannerView()
		{
		}

		public void DestroyBannerView()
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
