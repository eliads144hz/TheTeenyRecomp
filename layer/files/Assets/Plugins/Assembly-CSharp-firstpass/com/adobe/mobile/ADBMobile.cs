using System.Collections.Generic;
using UnityEngine;

namespace com.adobe.mobile
{
	public class ADBMobile
	{
		public enum ADBPrivacyStatus
		{
			MOBILE_PRIVACY_STATUS_OPT_IN = 1,
			MOBILE_PRIVACY_STATUS_OPT_OUT = 2,
			MOBILE_PRIVACY_STATUS_UNKNOWN = 3
		}

		public enum ADBBeaconProximity
		{
			PROXIMITY_UNKNOWN = 0,
			PROXIMITY_IMMEDIATE = 1,
			PROXIMITY_NEAR = 2,
			PROXIMITY_FAR = 3
		}

		private static AndroidJavaClass analytics;

		private static AndroidJavaClass config;

		private static AndroidJavaClass visitor;

		public static void CollectLifecycleData()
		{
		}

		public static void CollectLifecycleData(Dictionary<string, object> cdata)
		{
		}

		public static bool GetDebugLogging()
		{
			return false;
		}

		public static double GetLifetimeValue()
		{
			return 0.0;
		}

		public static ADBPrivacyStatus GetPrivacyStatus()
		{
			return (ADBPrivacyStatus)0;
		}

		public static string GetUserIdentifier()
		{
			return null;
		}

		public static string GetVersion()
		{
			return null;
		}

		public static void KeepLifecycleSessionAlive()
		{
		}

		public static void OverrideConfigPath(string fileName)
		{
		}

		public static void PauseCollectingLifecycleData()
		{
		}

		public static void SetContext()
		{
		}

		public static void SetDebugLogging(bool enabled)
		{
		}

		public static void SetPrivacyStatus(ADBPrivacyStatus status)
		{
		}

		public static void SetUserIdentifier(string userId)
		{
		}

		public static void EnableLocalNotifications()
		{
		}

		public static void TrackState(string state, Dictionary<string, object> cdata)
		{
		}

		public static void TrackAction(string action, Dictionary<string, object> cdata)
		{
		}

		public static void TrackActionFromBackground(string action, Dictionary<string, object> cdata)
		{
		}

		public static void TrackLocation(float latValue, float lonValue, Dictionary<string, object> cdata)
		{
		}

		public static void TrackBeacon(int major, int minor, string uuid, ADBBeaconProximity proximity, Dictionary<string, object> cdata)
		{
		}

		public static void TrackingClearCurrentBeacon()
		{
		}

		public static void TrackLifetimeValueIncrease(double amount, Dictionary<string, object> cdata)
		{
		}

		public static void TrackTimedActionStart(string action, Dictionary<string, object> cdata)
		{
		}

		public static void TrackTimedActionUpdate(string action, Dictionary<string, object> cdata)
		{
		}

		public static void TrackTimedActionEnd(string action)
		{
		}

		public static bool TrackingTimedActionExists(string action)
		{
			return false;
		}

		public static string GetTrackingIdentifier()
		{
			return null;
		}

		public static void TrackingSendQueuedHits()
		{
		}

		public static void TrackingClearQueue()
		{
		}

		public static int TrackingGetQueueSize()
		{
			return 0;
		}

		public static string GetMarketingCloudID()
		{
			return null;
		}

		public static void VisitorSyncIdentifiers(Dictionary<string, object> identifiers)
		{
		}

		private static bool IsEditor()
		{
			return false;
		}

		private static ADBPrivacyStatus ADBPrivacyStatusFromInt(int statusInt)
		{
			return (ADBPrivacyStatus)0;
		}

		private static ADBBeaconProximity ADBBeaconProximityFromInt(int proximity)
		{
			return ADBBeaconProximity.PROXIMITY_UNKNOWN;
		}

		private static AndroidJavaObject GetHashMapFromDictionary(Dictionary<string, object> dict)
		{
			return null;
		}
	}
}
