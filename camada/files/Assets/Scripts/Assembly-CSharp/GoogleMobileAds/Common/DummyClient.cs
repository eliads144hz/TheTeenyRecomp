using System;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common
{
	public class DummyClient : IBannerClient, IInterstitialClient, IRewardBasedVideoAdClient, IAdLoaderClient, INativeExpressAdClient, IMobileAdsClient
	{
		private EventHandler<EventArgs> OnAdLoaded__BackingField;

		private EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad__BackingField;

		private EventHandler<EventArgs> OnAdOpening__BackingField;

		private EventHandler<EventArgs> OnAdStarted__BackingField;

		private EventHandler<EventArgs> OnAdClosed__BackingField;

		private EventHandler<Reward> OnAdRewarded__BackingField;

		private EventHandler<EventArgs> OnAdLeavingApplication__BackingField;

		private EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded__BackingField;

		public string UserId
		{
			get
			{
				return null;
			}
			set
			{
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

		public event EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded
		{
			add
			{
			}
			remove
			{
			}
		}

		public void Initialize(string appId)
		{
		}

		public void CreateBannerView(string adUnitId, AdSize adSize, AdPosition position)
		{
		}

		public void CreateBannerView(string adUnitId, AdSize adSize, int positionX, int positionY)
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

		public void CreateInterstitialAd(string adUnitId)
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

		public void CreateRewardBasedVideoAd()
		{
		}

		public void SetUserId(string userId)
		{
		}

		public void LoadAd(AdRequest request, string adUnitId)
		{
		}

		public void DestroyRewardBasedVideoAd()
		{
		}

		public void ShowRewardBasedVideoAd()
		{
		}

		public void CreateAdLoader(AdLoader.Builder builder)
		{
		}

		public void Load(AdRequest request)
		{
		}

		public void CreateNativeExpressAdView(string adUnitId, AdSize adSize, AdPosition position)
		{
		}

		public void CreateNativeExpressAdView(string adUnitId, AdSize adSize, int positionX, int positionY)
		{
		}

		public void SetAdSize(AdSize adSize)
		{
		}

		public void ShowNativeExpressAdView()
		{
		}

		public void HideNativeExpressAdView()
		{
		}

		public void DestroyNativeExpressAdView()
		{
		}
	}
}
