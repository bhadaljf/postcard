using System.Collections.Generic;
using UnityEngine;

// Highlights existing artwork; baked-in objects use a feathered region of the room art.
public sealed class HotspotHighlight : MonoBehaviour
{
    private sealed class Original
    {
        public SpriteRenderer renderer;
        public Material material;
        public MaterialPropertyBlock properties;
    }
    private readonly List<Original> originals = new List<Original>();
    private Collider2D current;
    private SpriteRenderer currentVisual;
    private Material glow;
    public bool IsShowing => current != null && originals.Count > 0;

    public void Show(Collider2D target, SpriteRenderer visual = null)
    {
        if (target == null || !target.enabled || !target.gameObject.activeInHierarchy) { Clear(); return; }
        if (visual != null && (!visual.enabled || visual.sprite == null)) visual = null;
        if (current == target && currentVisual == visual && IsShowing) return;
        Clear();
        var shader = Resources.Load<Shader>("ReviewUI/HotspotGlow");
        if (shader == null || !shader.isSupported) return;
        if (glow == null) glow = new Material(shader) { name = "Runtime Hotspot Highlight" };
        current = target; currentVisual = visual;
        if (visual != null) Apply(visual, true);
        else
        {
            // L01 rooms have a Background child; later rooms carry their background sprite directly.
            for (Transform root = target.transform.parent; root != null; root = root.parent)
            {
                Transform background = root.Find("Background");
                if (background == null && root.GetComponent<SpriteRenderer>() == null) continue;
                foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>())
                    if (renderer.enabled && renderer.sprite != null && renderer.bounds.Intersects(target.bounds)) Apply(renderer, false);
                break;
            }
        }
    }

    private void Apply(SpriteRenderer renderer, bool wholeSprite)
    {
        var saved = new MaterialPropertyBlock(); renderer.GetPropertyBlock(saved);
        originals.Add(new Original { renderer = renderer, material = renderer.sharedMaterial, properties = saved });
        var properties = new MaterialPropertyBlock(); renderer.GetPropertyBlock(properties);
        Bounds bounds = current.bounds;
        properties.SetVector("_GlowBounds", new Vector4(bounds.center.x, bounds.center.y, bounds.extents.x, bounds.extents.y));
        properties.SetFloat("_WholeSprite", wholeSprite ? 1 : 0);
        renderer.sharedMaterial = glow; renderer.SetPropertyBlock(properties);
    }

    public void Clear()
    {
        foreach (var original in originals)
        {
            if (original.renderer == null) continue;
            if (original.renderer.sharedMaterial == glow) original.renderer.sharedMaterial = original.material;
            original.renderer.SetPropertyBlock(original.properties);
        }
        originals.Clear(); current = null; currentVisual = null;
    }
    private void LateUpdate() { if (current != null && (!current.enabled || !current.gameObject.activeInHierarchy)) Clear(); }
    private void OnDisable() => Clear();
    private void OnDestroy() { Clear(); if (glow != null) Destroy(glow); }
}
