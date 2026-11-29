using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIWorldDropItemInventory : MonoBehaviour,IDragable
{
    [SerializeField] LayerMask dropMask = 0;
    [SerializeField] bool snapBackAfterDrop = true;
    Item item;
    [SerializeField] ItemSO itemSO;

    [SerializeField] GraphicRaycaster uiRaycaster;
    [SerializeField] EventSystem eventSystem;

    Camera cam;
    Vector3 startPos;

    //Grabbing main camera

    void Start()
    {
        cam = Camera.main;

        if (uiRaycaster == null)
        {
            uiRaycaster = FindFirstObjectByType<GraphicRaycaster>();
        }

        if (eventSystem == null)
        {
            eventSystem = EventSystem.current;

        }

        if (item == null && itemSO != null)
        {
            SetItem(new Item(itemSO));
        }
    }

    public void OnDragStart(Vector3 worldPoint)
    {
        startPos = transform.position;
    }

    public void OnDrag(Vector3 worldPoint)
    {
        transform.position = worldPoint;
    }

    // Handling the end of the drag event and checking for drop targets
    public void OnDragEnd()
    {
        // Check UI drop targets first
        PointerEventData pointerData = new PointerEventData(eventSystem)
        {
            position = Mouse.current.position.ReadValue()
        };

        List<RaycastResult> results = new List<RaycastResult>();

        uiRaycaster.Raycast(pointerData, results);

        foreach (RaycastResult result in results)
        {
            IDropTarget target = result.gameObject
                .GetComponentInParent<IDropTarget>();

            if (target != null)
            {
                target.OnDropped(item, gameObject);
                return;
            }
        }

        // Check 2D physics drop targets
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        RaycastHit2D hit2D = Physics2D.GetRayIntersection(ray, 1000f, dropMask);

        if (hit2D.collider != null)
        {
            HandleDrop(hit2D.collider.gameObject, hit2D.point);
            return;
        }

        // No valid drop target found
        if (snapBackAfterDrop)
            transform.position = startPos;
    }

    // Handling the drop event and notifying the target
    void HandleDrop(GameObject target, Vector3 worldPoint)
    {
        // Notify the target if it implements IDropTarget
        target.GetComponentInParent<IDropTarget>()?.OnDropped(item,gameObject);
    }

    public void SetItem(Item newItem)
    {
        item = newItem;
    }
}
