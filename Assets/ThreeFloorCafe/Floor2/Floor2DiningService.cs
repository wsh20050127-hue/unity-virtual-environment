using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR;

// Local service tickets are independent of the third-floor coffee workshop.
[DefaultExecutionOrder(50)]
public sealed class Floor2DiningService : MonoBehaviour
{
    public enum Stage { Waiting, Calling, Ordered, OnTray, Dining, Clear, Collected, Done }

    [Serializable]
    public class Table
    {
        public string number;
        public string drink;
        public Transform place;
        public Transform arm;
        public GameObject cup;
        [NonSerialized] public Stage stage;
        [NonSerialized] public float finishTime;
        [NonSerialized] public Text sign;
    }

    public Table[] tables;
    public Transform counter;
    public Transform tray;
    Transform visitor;
    Camera view;
    Text counterSign, status;
    int selected = -1;
    int cleared;
    bool triggerHeld, gripHeld;
    string notice;
    float noticeUntil;
    static readonly Color Pine = new Color32(23, 69, 59, 255);
    static readonly Color Copper = new Color32(150, 63, 29, 255);

    void Start()
    {
        view = Camera.main;
        foreach (var table in tables)
            table.sign = MakeSign(table.place, new Vector3(0, .95f, 0), 360, 86, .00235f);
        counterSign = MakeSign(counter, new Vector3(0, .85f, 0), 400, 86, .0026f);
        status = MakeSign(transform, Vector3.zero, 940, 116, .001f);
        status.transform.parent.gameObject.SetActive(false);
        ResetShift();
    }

    // World-space signs remain visible to both eyes without a screen-space overlay.
    static Text MakeSign(Transform parent, Vector3 offset, float width, float height, float scale)
    {
        var canvas = new GameObject("Service sign", typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rect = (RectTransform)canvas.transform;
        rect.SetParent(parent, false);
        rect.localPosition = offset;
        rect.localScale = Vector3.one * scale;
        rect.sizeDelta = new Vector2(width, height);
        canvas.gameObject.AddComponent<Image>().color = Pine;
        var text = new GameObject("Label", typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(rect, false);
        text.rectTransform.sizeDelta = rect.sizeDelta - new Vector2(14, 6);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = width > 500 ? 32 : 30;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color32(255, 242, 211, 255);
        text.raycastTarget = false;
        return text;
    }

    void ResetShift()
    {
        selected = -1;
        cleared = 0;
        tray.gameObject.SetActive(false);
        for (int i = 0; i < tables.Length; i++)
        {
            var table = tables[i];
            table.cup.SetActive(false);
            table.cup.transform.SetParent(table.place, false);
            table.stage = i < 2 ? Stage.Calling : Stage.Waiting;
        }
        Notify("Visit the calling guests to take orders");
    }

    void Notify(string text)
    {
        notice = text;
        noticeUntil = Time.time + 2;
    }

    static bool Pressed(InputFeatureUsage<bool> button)
    {
        foreach (var node in Hands)
            if (InputDevices.GetDeviceAtXRNode(node).TryGetFeatureValue(button, out bool down) && down)
                return true;
        return false;
    }

    static readonly XRNode[] Hands = { XRNode.LeftHand, XRNode.RightHand };

    void Update()
    {
        bool xr = XRSettings.isDeviceActive;
        if (!view) view = Camera.main;
        if (!view) return;
        if (!xr && !visitor)
        {
            var tour = FindAnyObjectByType<CafeThirdPersonTour>();
            if (tour) visitor = tour.transform;
        }
        var actor = xr ? view.transform : visitor;
        bool trigger = xr && Pressed(UnityEngine.XR.CommonUsages.triggerButton);
        bool grip = xr && Pressed(UnityEngine.XR.CommonUsages.gripButton);
        bool use = xr ? trigger && !triggerHeld : Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        bool cycle = xr ? grip && !gripHeld : Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
        triggerHeld = trigger;
        gripHeld = grip;
        Vector3 local = actor ? transform.InverseTransformPoint(actor.position) : Vector3.zero;
        bool inside = actor && local.y > -.25f && local.y < 2.6f && Mathf.Abs(local.x) < 4 && Mathf.Abs(local.z) < 3;
        status.transform.parent.gameObject.SetActive(inside);
        tray.gameObject.SetActive(inside && selected >= 0);
        if (!inside) return;

        int nearby = -1;
        float closest = 1.39f * 1.39f;
        for (int i = 0; i < tables.Length; i++)
        {
            Table table = tables[i];
            if (table.stage == Stage.Dining && Time.time >= table.finishTime)
                table.stage = Stage.Clear;
            // A guest's cup can sit on the far side of the four-seat table.
            float distance = DistanceSquared(actor.position, table.place.parent.position);
            if (distance < closest)
            {
                nearby = i;
                closest = distance;
            }
        }
        bool atCounter = DistanceSquared(actor.position, counter.position) < closest;
        if (cycle && selected >= 0 && tables[selected].stage == Stage.OnTray)
            SelectNext();
        if (use)
        {
            if (atCounter) UseCounter();
            else if (nearby >= 0) UseTable(tables[nearby]);
            else Notify("Move closer to a table or the service counter");
        }
        RefreshSigns(nearby, atCounter, xr);
        tray.gameObject.SetActive(selected >= 0);
        if (selected >= 0)
        {
            tray.position = actor.TransformPoint(xr ? new Vector3(.12f, -.31f, .56f) : new Vector3(0, 1, .43f));
            tray.rotation = Quaternion.Euler(0, actor.eulerAngles.y, 0);
        }
    }

    static float DistanceSquared(Vector3 a, Vector3 b)
    {
        Vector3 d = a - b;
        return d.x * d.x + d.z * d.z;
    }

    void SelectNext()
    {
        for (int offset = 1; offset <= tables.Length; offset++)
        {
            int index = (selected + offset) % tables.Length;
            if (tables[index].stage != Stage.OnTray) continue;
            selected = index;
            return;
        }
        selected = -1;
    }

    void UseCounter()
    {
        if (cleared == tables.Length)
        {
            ResetShift();
            return;
        }
        if (selected >= 0 && tables[selected].stage == Stage.Collected)
        {
            Table dirty = tables[selected];
            dirty.cup.SetActive(false);
            dirty.stage = Stage.Done;
            selected = -1;
            cleared++;
            Notify(cleared == tables.Length ? "Shift complete!  All tables cleared" : "Returned dishes for " + dirty.number);
            return;
        }
        foreach (Table table in tables)
            if (table.stage == Stage.Ordered) table.stage = Stage.OnTray;
        SelectNext();
        if (selected < 0)
        {
            Notify("No drinks pending. Check the tables");
            return;
        }
        int total = 0;
        foreach (Table table in tables)
            if (table.stage == Stage.OnTray) total++;
        int slot = 0;
        foreach (Table table in tables)
            if (table.stage == Stage.OnTray) PlaceOnTray(table, (slot++ - (total - 1) * .5f) * .17f);
        Notify("Ready to deliver  /  " + total + " drinks");
    }

    void PlaceOnTray(Table table, float x)
    {
        table.cup.transform.SetParent(tray, false);
        table.cup.transform.localPosition = new Vector3(x, .018f, 0);
        table.cup.SetActive(true);
    }

    void UseTable(Table table)
    {
        switch (table.stage)
        {
            case Stage.Calling:
                table.stage = Stage.Ordered;
                Notify("Order taken  /  " + table.number + "  " + table.drink);
                return;
            case Stage.OnTray:
                if (tables[selected] != table)
                {
                    Notify("Wrong table  /  Selected drink is for " + tables[selected].number);
                    return;
                }
                table.cup.transform.SetParent(table.place, false);
                table.cup.transform.localPosition = Vector3.zero;
                table.stage = Stage.Dining;
                table.finishTime = Time.time + 6;
                SelectNext();
                var next = Array.Find(tables, t => t.stage == Stage.Waiting);
                if (next != null) next.stage = Stage.Calling;
                Notify("Served " + table.number + (next != null ? "  /  New call at " + next.number : ""));
                return;
            case Stage.Clear:
                if (selected >= 0) { Notify("Empty your tray first"); return; }
                table.stage = Stage.Collected;
                selected = Array.IndexOf(tables, table);
                PlaceOnTray(table, 0);
                Notify("Return the used dishes to the counter");
                return;
            default:
                Notify(table.number + "  /  " + TableStatus(table));
                return;
        }
    }

    static string TableStatus(Table table)
    {
        switch (table.stage)
        {
            case Stage.Calling: return "Take order";
            case Stage.Ordered: return "Pick up at counter";
            case Stage.OnTray: return "Serve " + table.drink;
            case Stage.Dining: return "Enjoying coffee";
            case Stage.Clear: return "Clear table";
            case Stage.Collected: return "Return dishes";
            case Stage.Done: return "Clean";
            default: return "Seated";
        }
    }

    void RefreshSigns(int nearby, bool atCounter, bool xr)
    {
        string action = xr ? "Trigger" : "[E]";
        string change = xr ? "Grip" : "[F]";
        bool dirty = selected >= 0 && tables[selected].stage == Stage.Collected;
        bool complete = cleared == tables.Length;
        string desk = complete ? "Restart shift" : dirty ? "Return dishes" : "Pick up orders";
        counterSign.text = "SERVICE\n" + desk;
        counterSign.transform.parent.rotation = view.transform.rotation;
        int drinks = 0;
        foreach (var table in tables)
        {
            bool calling = table.stage == Stage.Calling;
            bool clear = table.stage == Stage.Clear;
            if (table.stage == Stage.OnTray) drinks++;
            table.arm.localRotation = Quaternion.Euler(calling ? -145 + Mathf.Sin(Time.time * 4) * 10 : -40, 0, -7);
            table.sign.text = table.number + (calling ? "   CALL" : "") + "\n" + TableStatus(table);
            var panel = table.sign.transform.parent;
            panel.rotation = view.transform.rotation;
            panel.GetComponent<Image>().color = calling || clear ? Copper : Pine;
        }
        string task = "Visit a table or the service counter";
        if (atCounter) task = action + "  " + desk;
        else if (nearby >= 0)
        {
            Table table = tables[nearby];
            task = action + "  " + table.number + "  /  " + TableStatus(table);
        }
        string line = "FLOOR 2    " + cleared + "/" + tables.Length + " clean";
        if (complete) line += "     Shift complete";
        if (dirty) line += "     Return dishes";
        else if (selected >= 0)
        {
            line += "     " + tables[selected].number + "  " + tables[selected].drink;
            if (drinks > 1) line += "     " + change + "  Switch";
        }
        status.text = line + "\n" + (Time.time < noticeUntil ? notice : task);
    }

    void LateUpdate()
    {
        if (!view || !status || !status.isActiveAndEnabled) return;
        var panel = status.transform.parent;
        bool xr = XRSettings.isDeviceActive;
        float depth = Mathf.Max(.65f, view.nearClipPlane + .08f);
        float halfHeight = depth * Mathf.Tan(view.fieldOfView * .5f * Mathf.Deg2Rad);
        panel.position = view.transform.TransformPoint(0, -halfHeight * (xr ? .47f : .76f), depth);
        panel.rotation = view.transform.rotation;
        panel.localScale = Vector3.one * halfHeight * Mathf.Min(xr ? .00125f : .002f, view.aspect * .00195f);
    }
}
