using UnityEngine;

[ExecuteAlways]
public class FlowingWater : MonoBehaviour
{
    [SerializeField] private string requiredStateId = "WaterRestored";
    [SerializeField] private Sprite sourceSprite;
    [SerializeField] private int cropX = 808;
    [SerializeField] private int cropYFromTop = 270;
    [SerializeField] private int cropWidth = 56;
    [SerializeField] private int cropHeight = 230;

    private SpriteRenderer visual;
    private Sprite[] frames;
    private Vector3 basePosition;
    private Vector3 baseScale;
    private bool subscribed;

    private void OnEnable()
    {
        visual = GetComponentInChildren<SpriteRenderer>(true);
        if (visual == null)
        {
            return;
        }

        visual.sortingOrder = 90;
        BuildFrames();
        basePosition = visual.transform.localPosition;
        baseScale = visual.transform.localScale;

        if (!Application.isPlaying)
        {
            if (frames != null && frames.Length > 0)
            {
                visual.sprite = frames[0];
            }

            visual.enabled = true;
            return;
        }

        visual.enabled = false;
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnStateChanged += HandleState;
            subscribed = true;
        }

        Refresh();
    }

    private void OnDisable()
    {
        if (subscribed && GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnStateChanged -= HandleState;
        }

        subscribed = false;
    }

    private void Update()
    {
        if (!Application.isPlaying || visual == null || !visual.enabled || frames == null || frames.Length == 0)
        {
            return;
        }

        int frame = (int)(Time.time * 10f) % frames.Length;
        if (frames[frame] != null)
        {
            visual.sprite = frames[frame];
        }

        float wave = Mathf.Sin(Time.time * 9f);
        visual.transform.localPosition = basePosition + new Vector3(0f, wave * 0.03f, 0f);
        visual.transform.localScale = new Vector3(
            baseScale.x * (1f + wave * 0.08f),
            baseScale.y,
            1f);
    }

    private void HandleState(string stateId, bool value)
    {
        if (stateId == requiredStateId)
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        if (visual == null)
        {
            return;
        }

        bool show = GameStateManager.Instance != null
            && !string.IsNullOrEmpty(requiredStateId)
            && GameStateManager.Instance.GetState(requiredStateId);
        visual.enabled = show && frames != null && frames.Length > 0;
    }

    private void BuildFrames()
    {
        if (frames != null && frames.Length > 0 && frames[0] != null)
        {
            return;
        }

        if (visual == null || sourceSprite == null || sourceSprite.texture == null || !sourceSprite.texture.isReadable)
        {
            if (visual != null && sourceSprite != null)
            {
                visual.sprite = sourceSprite;
                frames = new[] { sourceSprite };
            }

            return;
        }

        Texture2D texture = sourceSprite.texture;
        int slice = Mathf.Max(24, cropHeight - 36);
        frames = new Sprite[4];
        for (int i = 0; i < frames.Length; i++)
        {
            int top = Mathf.Clamp(cropYFromTop + i * 12, 0, texture.height - slice);
            float bottom = texture.height - (top + slice);
            frames[i] = Sprite.Create(
                texture,
                new Rect(cropX, bottom, cropWidth, slice),
                new Vector2(0.5f, 0.5f),
                sourceSprite.pixelsPerUnit,
                0,
                SpriteMeshType.FullRect);
        }

        visual.sprite = frames[0];
    }
}
