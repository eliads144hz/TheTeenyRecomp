using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android
{
	public class AdLoaderClient : AndroidJavaProxy, IAdLoaderClient
	{
		private AndroidJavaObject adLoader;

		private EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad__BackingField;

		private EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded__BackingField;

		private Dictionary<string, Action<CustomNativeTemplateAd, string>> CustomNativeTemplateCallbacks { get; set; }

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

		public AdLoaderClient(AdLoader unityAdLoader)
			: base((string)null)
		{
		}

		public void LoadAd(AdRequest request)
		{
		}

		public void onCustomTemplateAdLoaded(AndroidJavaObject ad)
		{
		}

		private void onAdFailedToLoad(string errorReason)
		{
		}

		public void onCustomClick(AndroidJavaObject ad, string assetName)
		{
		}
	}
}
