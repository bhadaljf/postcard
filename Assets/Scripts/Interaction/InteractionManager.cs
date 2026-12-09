using System;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance { get; private set; }

    public event Action<string> OnInteractionFeedback;

    private Camera mainCamera;
    private HotspotHighlight highlight;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        mainCamera = Camera.main;
        highlight = gameObject.AddComponent<HotspotHighlight>();
    }

    private void Start()
    {
        Debug.Log("交互已就绪：左键调查，右键拍摄，左键点门洞换房间。");
    }

    private void OnDisable()
    {
        ClearHover();
    }

    private void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }
        }

        if (WaterRepairPuzzle.Instance != null && WaterRepairPuzzle.Instance.IsOpen)
        {
            ClearHover();
            return;
        }

        if (ClipUnlockBoard.Instance != null && ClipUnlockBoard.Instance.IsOpen)
        {
            ClearHover();
            return;
        }

        if (L01ReviewUI.BlocksWorld ||
            (UnityEngine.EventSystems.EventSystem.current != null &&
             UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()))
        {
            ClearHover();
            return;
        }

        Vector2 worldPoint = ScreenToWorld(Input.mousePosition);
        Collider2D hit = ChooseHit(Physics2D.OverlapPointAll(worldPoint));
        InteractionObject interaction = hit != null ? hit.GetComponentInParent<InteractionObject>() : null;
        NavigationHotspot hotspot = hit != null ? hit.GetComponentInParent<NavigationHotspot>() : null;
        WaterTank tank = hit != null ? hit.GetComponentInParent<WaterTank>() : null;
        SpriteRenderer doorRenderer = hotspot != null ? hotspot.GetComponent<SpriteRenderer>() : null;
        if (doorRenderer != null && !doorRenderer.enabled)
        {
            doorRenderer = null;
        }

        SpriteRenderer hoverVisual = hotspot != null ? doorRenderer : FindVisual(interaction);
        highlight.Show(hit, hoverVisual);

        if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1))
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) && tank != null)
        {
            Report(tank.Use());
            return;
        }

        if (Input.GetMouseButtonDown(0) && hotspot != null)
        {
            if (RoomManager.Instance == null)
            {
                Report("房间管理器不存在，无法切换房间。");
                return;
            }

            RoomManager.Instance.ShowRoom(hotspot.TargetRoomId);
            return;
        }

        if (interaction == null)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Report(interaction.CanPickUp ? interaction.Pickup() : interaction.Inspect());
        }
        else if (Input.GetMouseButtonDown(1))
        {
            if (!L01ReviewUI.RequestCapture(interaction)) Report(interaction.Capture());
        }
    }

    public void Report(string message)
    {
        Debug.Log(message);
        OnInteractionFeedback?.Invoke(L01ReviewUI.PlayerMessage(message));
    }

    private void ClearHover() => highlight?.Clear();

    private static SpriteRenderer FindVisual(InteractionObject target)
    {
        if (target == null)
        {
            return null;
        }

        Transform visual = target.transform.Find("Visual");
        if (visual != null)
        {
            SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
            if (renderer != null && renderer.enabled && renderer.sprite != null)
            {
                return renderer;
            }
        }

        SpriteRenderer childRenderer = target.GetComponentInChildren<SpriteRenderer>();
        if (childRenderer != null && childRenderer.enabled && childRenderer.sprite != null)
        {
            return childRenderer;
        }

        return null;
    }

    private static Collider2D ChooseHit(Collider2D[] hits)
    {
        Collider2D best = null;
        float bestArea = float.MaxValue;

        if (hits == null)
        {
            return null;
        }

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D candidate = hits[i];
            if (candidate == null || !candidate.enabled)
            {
                continue;
            }

            bool interactive = candidate.GetComponentInParent<InteractionObject>() != null
                || candidate.GetComponentInParent<NavigationHotspot>() != null
                || candidate.GetComponentInParent<WaterTank>() != null;
            if (!interactive)
            {
                continue;
            }

            Vector3 size = candidate.bounds.size;
            float area = size.x * size.y;
            if (area < bestArea)
            {
                bestArea = area;
                best = candidate;
            }
        }

        return best;
    }

    private Vector2 ScreenToWorld(Vector3 screenPosition)
    {
        float depth = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth));
        return world;
    }
}
