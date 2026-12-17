using System;
using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

public class ClientScriptUi
{
    public const float TextSize = 14f;
    private const int WindowLimit = 32;
    private const int CircleSegments = 40;

    public static ClientScriptUi Current;
    private static Material material;
    private static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();
    private static GUIStyle textStyle;

    private readonly ClientScript script;
    private readonly Dictionary<string, Rect> windows = new Dictionary<string, Rect>();
    private readonly Dictionary<string, Texture2D> images = new Dictionary<string, Texture2D>();
    private bool drawing;
    private bool inWindow;
    private bool rowOpen;
    private bool sameLine;

    public ClientScriptUi(ClientScript script)
    {
        this.script = script;
    }

    public void Reset()
    {
        windows.Clear();
        foreach (Texture2D texture in images.Values)
        {
            if (texture != null)
            {
                UnityEngine.Object.Destroy(texture);
            }
        }
        images.Clear();
    }

    public void BeginDraw()
    {
        drawing = true;
    }

    public void EndDraw()
    {
        drawing = false;
    }

    private static bool Repaint => Event.current != null && Event.current.type == EventType.Repaint;

    private void NeedDraw()
    {
        if (!drawing && !inWindow)
        {
            throw new ScriptRuntimeException("drawing works only inside on(\"draw\")");
        }
    }

    private void NeedWindow()
    {
        if (!inWindow)
        {
            throw new ScriptRuntimeException("ui elements work only inside ui.window");
        }
    }

    private static bool BeginShapes()
    {
        if (!Repaint)
        {
            return false;
        }
        if (material == null)
        {
            material = new Material(Canvas.GetDefaultCanvasMaterial());
        }
        material.SetPass(0);
        GL.PushMatrix();
        GL.LoadPixelMatrix(0, Screen.width, Screen.height, 0);
        GL.Begin(GL.TRIANGLES);
        return true;
    }

    private static void EndShapes()
    {
        GL.End();
        GL.PopMatrix();
    }

    private static void Triangle(Vector2 a, Vector2 b, Vector2 c, Color color)
    {
        GL.Color(color);
        GL.Vertex3(a.x, a.y, 0);
        GL.Vertex3(b.x, b.y, 0);
        GL.Vertex3(c.x, c.y, 0);
    }

    private static void Fill(List<Vector2> points, Color color)
    {
        for (int i = 1; i + 1 < points.Count; i++)
        {
            Triangle(points[0], points[i], points[i + 1], color);
        }
    }

    private static void Segment(Vector2 a, Vector2 b, float thickness, Color color)
    {
        Vector2 direction = b - a;
        if (direction.sqrMagnitude < 1e-6f)
        {
            return;
        }
        Vector2 normal = new Vector2(-direction.y, direction.x).normalized * (thickness * 0.5f);
        Triangle(a - normal, a + normal, b + normal, color);
        Triangle(a - normal, b + normal, b - normal, color);
    }

    private static void Stroke(List<Vector2> points, bool closed, float thickness, Color color)
    {
        for (int i = 0; i + 1 < points.Count; i++)
        {
            Segment(points[i], points[i + 1], thickness, color);
        }
        if (closed && points.Count > 2)
        {
            Segment(points[points.Count - 1], points[0], thickness, color);
        }
    }

    private static List<Vector2> RoundedRect(float x, float y, float w, float h, float rounding)
    {
        List<Vector2> points = new List<Vector2>();
        rounding = Mathf.Min(rounding, Mathf.Min(Mathf.Abs(w), Mathf.Abs(h)) * 0.5f);
        if (rounding <= 0.5f)
        {
            points.Add(new Vector2(x, y));
            points.Add(new Vector2(x + w, y));
            points.Add(new Vector2(x + w, y + h));
            points.Add(new Vector2(x, y + h));
            return points;
        }
        Vector2[] centers =
        {
            new Vector2(x + w - rounding, y + rounding),
            new Vector2(x + w - rounding, y + h - rounding),
            new Vector2(x + rounding, y + h - rounding),
            new Vector2(x + rounding, y + rounding)
        };
        for (int corner = 0; corner < 4; corner++)
        {
            for (int step = 0; step <= 6; step++)
            {
                float angle = (corner * 90f - 90f + step * 15f) * Mathf.Deg2Rad;
                points.Add(centers[corner] + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * rounding);
            }
        }
        return points;
    }

    public void Rect(float x, float y, float w, float h, Color color, float rounding, float thickness)
    {
        NeedDraw();
        if (!BeginShapes())
        {
            return;
        }
        List<Vector2> points = RoundedRect(x, y, w, h, rounding);
        if (thickness > 0)
        {
            Stroke(points, true, thickness, color);
        }
        else
        {
            Fill(points, color);
        }
        EndShapes();
    }

    public void Line(float x1, float y1, float x2, float y2, Color color, float thickness)
    {
        NeedDraw();
        if (!BeginShapes())
        {
            return;
        }
        Segment(new Vector2(x1, y1), new Vector2(x2, y2), Mathf.Max(thickness, 0.5f), color);
        EndShapes();
    }

    public void Circle(float x, float y, float radius, Color color, float thickness)
    {
        NeedDraw();
        if (!BeginShapes())
        {
            return;
        }
        List<Vector2> points = new List<Vector2>(CircleSegments);
        for (int i = 0; i < CircleSegments; i++)
        {
            float angle = i * Mathf.PI * 2f / CircleSegments;
            points.Add(new Vector2(x + Mathf.Cos(angle) * radius, y + Mathf.Sin(angle) * radius));
        }
        if (thickness > 0)
        {
            Stroke(points, true, thickness, color);
        }
        else
        {
            Fill(points, color);
        }
        EndShapes();
    }

    public void Poly(List<Vector2> points, Color color, float thickness, bool closed)
    {
        NeedDraw();
        if (points.Count < 2 || !BeginShapes())
        {
            return;
        }
        if (thickness > 0 || points.Count < 3)
        {
            Stroke(points, closed, Mathf.Max(thickness, 1f), color);
        }
        else
        {
            Fill(points, color);
        }
        EndShapes();
    }

    private static GUIStyle Style(float size, string font)
    {
        if (textStyle == null)
        {
            textStyle = new GUIStyle(GUI.skin.label) { wordWrap = false, richText = false, padding = new RectOffset(0, 0, 0, 0), margin = new RectOffset(0, 0, 0, 0) };
        }
        textStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(size, 6f, 96f));
        textStyle.font = FontFor(font);
        return textStyle;
    }

    private static Font FontFor(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }
        if (!fonts.TryGetValue(name, out Font font))
        {
            try
            {
                font = Font.CreateDynamicFontFromOSFont(System.IO.Path.GetFileNameWithoutExtension(name), 16);
            }
            catch (Exception)
            {
                font = null;
            }
            fonts[name] = font;
        }
        return font;
    }

    public Vector2 Measure(string text, float size, string font)
    {
        NeedDraw();
        return Style(size, font).CalcSize(new GUIContent(text));
    }

    public void Text(string text, float x, float y, float size, Color color, string align, string font, bool shadow)
    {
        NeedDraw();
        if (!Repaint)
        {
            return;
        }
        GUIStyle style = Style(size, font);
        GUIContent content = new GUIContent(text);
        Vector2 extent = style.CalcSize(content);
        if (align == "center")
        {
            x -= extent.x * 0.5f;
        }
        else if (align == "right")
        {
            x -= extent.x;
        }
        Color previous = style.normal.textColor;
        if (shadow)
        {
            style.normal.textColor = new Color(0, 0, 0, color.a * 0.75f);
            style.Draw(new UnityEngine.Rect(x + 1, y + 1, extent.x, extent.y), content, false, false, false, false);
        }
        style.normal.textColor = color;
        style.Draw(new UnityEngine.Rect(x, y, extent.x, extent.y), content, false, false, false, false);
        style.normal.textColor = previous;
    }

    private Texture2D Texture(string name)
    {
        if (images.TryGetValue(name, out Texture2D texture))
        {
            return texture;
        }
        byte[] body = null;
        if (!script.Files.TryGetValue(name, out body))
        {
            if (ClientScripts.File(name, out body) != "ready")
            {
                return null;
            }
        }
        texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (body == null || !texture.LoadImage(body))
        {
            UnityEngine.Object.Destroy(texture);
            texture = null;
        }
        images[name] = texture;
        return texture;
    }

    public void Image(string name, float x, float y, float w, float h, Color tint)
    {
        NeedDraw();
        Texture2D texture = Texture(name);
        if (texture == null || !Repaint)
        {
            return;
        }
        GUI.DrawTexture(new UnityEngine.Rect(x, y, w < 0 ? texture.width : w, h < 0 ? texture.height : h), texture, ScaleMode.StretchToFill, true, 0, tint, 0, 0);
    }

    public bool Window(string title, DynValue function, float? x, float? y, float width, float height, bool fixedPlace, bool showTitle, bool autosize)
    {
        NeedDraw();
        if (!windows.TryGetValue(title, out Rect place))
        {
            if (windows.Count >= WindowLimit)
            {
                throw new ScriptRuntimeException("a script can have up to " + WindowLimit + " windows");
            }
            place = new Rect(x ?? 40f + windows.Count * 24f, y ?? 40f + windows.Count * 24f, width > 0 ? width : 260f, height > 0 ? height : 0f);
        }
        if (fixedPlace)
        {
            place.x = x ?? place.x;
            place.y = y ?? place.y;
        }
        if (autosize)
        {
            place.width = 0;
            place.height = 0;
        }
        int id = (script.Name + "\n" + title).GetHashCode();
        place = GUILayout.Window(id, place, _ =>
        {
            inWindow = true;
            rowOpen = false;
            sameLine = false;
            GUILayout.BeginVertical();
            try
            {
                script.Protected(() => script.Invoke(function));
            }
            finally
            {
                if (rowOpen)
                {
                    GUILayout.EndHorizontal();
                    rowOpen = false;
                }
                GUILayout.EndVertical();
                inWindow = false;
            }
            if (!fixedPlace)
            {
                GUI.DragWindow();
            }
        }, showTitle ? title : string.Empty);
        windows[title] = place;
        return true;
    }

    private void Element()
    {
        NeedWindow();
        if (rowOpen && !sameLine)
        {
            GUILayout.EndHorizontal();
            rowOpen = false;
        }
        if (!rowOpen)
        {
            GUILayout.BeginHorizontal();
            rowOpen = true;
        }
        sameLine = false;
    }

    public void Label(string text, Color color, bool wrap)
    {
        Element();
        GUIStyle style = new GUIStyle(GUI.skin.label) { wordWrap = wrap };
        if (color.a > 0)
        {
            style.normal.textColor = color;
        }
        GUILayout.Label(text, style, GUILayout.ExpandWidth(wrap));
    }

    public bool Button(string label, float width, float height)
    {
        Element();
        List<GUILayoutOption> options = new List<GUILayoutOption> { GUILayout.ExpandWidth(false) };
        if (width > 0)
        {
            options.Add(GUILayout.Width(width));
        }
        if (height > 0)
        {
            options.Add(GUILayout.Height(height));
        }
        return GUILayout.Button(label, options.ToArray());
    }

    public bool Checkbox(string label, bool value)
    {
        Element();
        return GUILayout.Toggle(value, " " + label, GUILayout.ExpandWidth(false));
    }

    public double Slider(string label, double value, double low, double high, bool whole)
    {
        Element();
        float now = GUILayout.HorizontalSlider((float)value, (float)low, (float)high, GUILayout.MinWidth(120f), GUILayout.ExpandWidth(true));
        double result = whole ? Math.Round(now) : now;
        GUILayout.Label((whole ? result.ToString("0") : result.ToString("0.000")) + " " + label, GUILayout.ExpandWidth(false));
        return result;
    }

    public string Input(string label, string text)
    {
        Element();
        string now = GUILayout.TextField(text, 256, GUILayout.MinWidth(120f), GUILayout.ExpandWidth(true));
        GUILayout.Label(label, GUILayout.ExpandWidth(false));
        return now;
    }

    public void Progress(float fraction, string overlay)
    {
        Element();
        UnityEngine.Rect area = GUILayoutUtility.GetRect(120f, 18f, GUILayout.ExpandWidth(true));
        if (!Repaint)
        {
            return;
        }
        GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0, new Color(0.16f, 0.29f, 0.48f, 0.54f), 0, 0);
        GUI.DrawTexture(new UnityEngine.Rect(area.x, area.y, area.width * fraction, area.height), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0, new Color(0.9f, 0.7f, 0f, 1f), 0, 0);
        GUIStyle centered = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        GUI.Label(area, overlay ?? Mathf.RoundToInt(fraction * 100f) + "%", centered);
    }

    public void LayoutImage(string name, float width, float height)
    {
        Element();
        Texture2D texture = Texture(name);
        float w = width < 0 ? (texture != null ? texture.width : 16f) : width;
        float h = height < 0 ? (texture != null ? texture.height : 16f) : height;
        UnityEngine.Rect area = GUILayoutUtility.GetRect(w, h, GUILayout.ExpandWidth(false));
        if (texture != null && Repaint)
        {
            GUI.DrawTexture(area, texture);
        }
    }

    public void Separator()
    {
        NeedWindow();
        if (rowOpen)
        {
            GUILayout.EndHorizontal();
            rowOpen = false;
        }
        UnityEngine.Rect line = GUILayoutUtility.GetRect(1f, 7f, GUILayout.ExpandWidth(true));
        if (Repaint)
        {
            GUI.DrawTexture(new UnityEngine.Rect(line.x, line.y + 3f, line.width, 1f), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0, new Color(0.43f, 0.43f, 0.5f, 0.5f), 0, 0);
        }
    }

    public void SameLine()
    {
        NeedWindow();
        sameLine = true;
    }

    public void Spacing()
    {
        NeedWindow();
        if (rowOpen)
        {
            GUILayout.EndHorizontal();
            rowOpen = false;
        }
        GUILayout.Space(6f);
    }
}
