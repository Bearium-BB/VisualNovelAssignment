using UnityEngine;
using UnityEngine.Events;

public class FuseDropTarget : MonoBehaviour,IDropTarget
{
    [SerializeField] string neededItemName;
    [SerializeField] UnityEvent onCorrectItem;
    
    public bool hasFuse = false;

    public void OnDropped(Item item, GameObject gameObject)
    {
        if (item.itemSO.GetItemName() == neededItemName)
        {
            this.gameObject.SetActive(false);
            Destroy(gameObject.GetComponent<UIWorldDropItemInventory>());
            gameObject.transform.position = transform.position;
            hasFuse = true;
            onCorrectItem.Invoke();
        }
    }
}
