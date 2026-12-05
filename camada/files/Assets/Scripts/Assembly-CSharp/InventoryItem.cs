public class InventoryItem
{
	public ItemDefinition item;

	public int count;

	public InventoryItem(ItemDefinition item)
	{
		count = 1;
		this.item = item;
	}

	public InventoryItem(ItemDefinition item, int count)
	{
		this.count = count;
		this.item = item;
	}

	public InventoryItem(InventoryItemData data)
	{
		item = GameManager.instance.itemDatabase.GetItem(data.itemID);
		count = data.count;
	}

	public void Init(InventoryItemData data)
	{
		item = GameManager.instance.itemDatabase.GetItem(data.itemID);
		count = data.count;
	}

	public InventoryItemData GetInventoryItemData()
	{
		return new InventoryItemData(item.uid, count);
	}
}
