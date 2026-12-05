using System;
using System.Xml;
using UnityEngine;

public static class AEDataParser
{
	private static float frameDuration;

	public static AEAnimationDataNew ParseAnimationData(string data)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(data);
		AEAnimationDataNew aEAnimationDataNew = new AEAnimationDataNew();
		XmlNode xmlNode = xmlDocument.SelectSingleNode("after_affect_animation_doc");
		XmlNode node = xmlNode.SelectSingleNode("meta");
		aEAnimationDataNew.frameDuration = GetFloat(node, "frameDuration");
		aEAnimationDataNew.totalFrames = GetInt(node, "totalFrames");
		aEAnimationDataNew.duration = GetFloat(node, "duration");
		frameDuration = aEAnimationDataNew.frameDuration;
		aEAnimationDataNew.composition = ParseComposition(xmlNode.SelectSingleNode("composition"));
		XmlNodeList xmlNodeList = xmlNode.SelectSingleNode("sub_items").SelectNodes("composition");
		foreach (XmlNode item in xmlNodeList)
		{
			aEAnimationDataNew.AddComposition(ParseComposition(item));
		}
		return aEAnimationDataNew;
	}

	public static AECompositionNew ParseComposition(XmlNode composition)
	{
		AECompositionNew aECompositionNew = new AECompositionNew();
		aECompositionNew.id = Convert.ToInt32(composition.Attributes["id"].Value);
		aECompositionNew.width = Convert.ToSingle(composition.Attributes["w"].Value);
		aECompositionNew.height = Convert.ToSingle(composition.Attributes["h"].Value);
		aECompositionNew.totalFrames = GetInt(composition.SelectSingleNode("meta"), "totalFrames");
		aECompositionNew.frameDuration = frameDuration;
		aECompositionNew.duration = frameDuration * (float)aECompositionNew.totalFrames;
		XmlNodeList xmlNodeList = composition.SelectNodes("layer");
		foreach (XmlNode item in xmlNodeList)
		{
			AELayer aELayer = new AELayer();
			string value = item.Attributes["type"].Value;
			if (value.Equals("Composition"))
			{
				aELayer.type = AELayerType.COMPOSITION;
				aELayer.id = Convert.ToInt32(item.Attributes["id"].Value);
			}
			else if (value.Equals("Footage"))
			{
				aELayer.type = AELayerType.FOOTAGE;
				aELayer.source = item.Attributes["source"].Value;
			}
			aELayer.index = int.Parse(item.Attributes["index"].Value);
			if (item.Attributes["parent"].Value != "none")
			{
				aELayer.parent = int.Parse(item.Attributes["parent"].Value);
			}
			else
			{
				aELayer.parent = 0;
			}
			aELayer.width = Convert.ToInt32(item.Attributes["w"].Value);
			aELayer.height = Convert.ToInt32(item.Attributes["h"].Value);
			aELayer.name = item.Attributes["name"].Value;
			aELayer.blending = (AELayerBlendingType)Enum.Parse(typeof(AELayerBlendingType), item.Attributes["blending"].Value);
			aELayer.SetInOutTime(GetFloat(item, "inPoint"), GetFloat(item, "outPoint"), aECompositionNew);
			XmlNodeList xmlNodeList2 = item.SelectNodes("keyframe");
			AEFrame lastFrame = null;
			foreach (XmlNode item2 in xmlNodeList2)
			{
				AEFrame aEFrame = new AEFrame();
				aEFrame.index = int.Parse(item2.Attributes["frame"].Value);
				XmlNodeList xmlNodeList3 = item2.SelectSingleNode("source").SelectNodes("property");
				foreach (XmlNode item3 in xmlNodeList3)
				{
					string value2 = item3.Attributes["name"].Value;
					if (value2 == null)
					{
						continue;
					}
					if (value2 == "Anchor Point")
					{
						aEFrame.pivot = new Vector3(GetFloat(item3, "x"), GetFloat(item3, "y"), GetFloat(item3, "z"));
					}
					else if (value2 == "Position")
					{
						aEFrame.SetPosition(new Vector3(GetFloat(item3, "x"), GetFloat(item3, "y"), GetFloat(item3, "z")));
					}
					else if (value2 == "Scale")
					{
						aEFrame.scale = new Vector3(GetFloat(item3, "x"), GetFloat(item3, "y"), GetFloat(item3, "z")) * 0.01f;
					}
					else if (value2 == "Rotation")
					{
						aEFrame.rotation = GetFloat(item3, "val");
					}
					else if (value2 == "Opacity")
					{
						aEFrame.opacity = GetFloat(item3, "val") * 0.01f;
					}
				}
				aEFrame.isVisible = aEFrame.scale.x != 0f && aEFrame.scale.y != 0f && aEFrame.opacity > 0f;
				aEFrame.CompareToFrame(lastFrame);
				aELayer.AddFrame(aEFrame);
				lastFrame = aEFrame;
			}
			aECompositionNew.AddLayer(aELayer);
		}
		return aECompositionNew;
	}

	public static float GetFloat(XmlNode node, string name)
	{
		return Convert.ToSingle(node.Attributes[name].Value);
	}

	public static int GetInt(XmlNode node, string name)
	{
		return Convert.ToInt32(node.Attributes[name].Value);
	}
}
