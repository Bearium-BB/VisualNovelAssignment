using UnityEngine;

public interface IDropTarget
{
    void OnDropped(Item item,GameObject gameObject);
}