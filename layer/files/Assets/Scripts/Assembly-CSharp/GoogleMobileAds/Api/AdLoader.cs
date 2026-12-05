using System;
using System.Collections.Generic;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class AdLoader
	{
		public class Builder
		{
			internal string AdUnitId { get; private set; }

			internal HashSet<NativeAdType> AdTypes { get; private set; }

			internal HashSet<string> TemplateIds { get; private set; }

			internal Dictionary<string, Action<CustomNativeTemplateAd, string>> CustomNativeTemplateClickHandlers { get; private set; }

			public Builder(string adUnitId)
			{
			}

			public Builder ForCustomNativeAd(string templateId)
			{
				return null;
			}

			public Builder ForCustomNativeAd(string templateId, Action<CustomNativeTemplateAd, string> callback)
			{
				return null;
			}

			public AdLoader Build()
			{
				return null;
			}
		}

		private IAdLoaderClient adLoaderClient;

		private EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad__BackingField;

		private EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded__BackingField;

		public Dictionary<string, Action<CustomNativeTemplateAd, string>> CustomNativeTemplateClickHandlers { get; private set; }

		public string AdUnitId { get; private set; }

		public HashSet<NativeAdType> AdTypes { get; private set; }

		public HashSet<string> TemplateIds { get; private set; }

		public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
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

		private AdLoader(Builder builder)
		{
		}

		public void LoadAd(AdRequest request)
		{
		}
	}
}
