using System;
using System.Collections.Generic;
using UnityEngine;

namespace Vtcong.EventManager
{
    /// <summary>
    /// Bus sự kiện toàn cục.
    ///
    ///     EventManager.Instance.AddListener&lt;SomethingHappenedEvent&gt;(OnSomethingHappened);
    ///     EventManager.Instance.RemoveListener&lt;SomethingHappenedEvent&gt;(OnSomethingHappened);
    ///     EventManager.Instance.Raise(new SomethingHappenedEvent());
    /// </summary>
    public class EventManager
    {
        public delegate void EventDelegate<T>(T e) where T : GameEvent;

        private sealed class Listener
        {
            public Delegate Source;
            public Action<GameEvent> Invoke;
        }

        private static EventManager instance;

        public static EventManager Instance => instance ??= new EventManager();

        // tắt Domain Reload thì static không tự reset: listener của lần Play trước sẽ trỏ vào object đã huỷ
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => instance = null;

        private readonly Dictionary<Type, List<Listener>> listeners = new Dictionary<Type, List<Listener>>();
        private readonly Dictionary<Delegate, Listener> lookup = new Dictionary<Delegate, Listener>();
        private readonly HashSet<List<Listener>> dirty = new HashSet<List<Listener>>();
        private int raiseDepth;

        /// <summary>Số listener đang đăng ký.</summary>
        public int DelegateLookupCount => lookup.Count;

        /// <summary>Đăng ký listener. Đăng ký trùng thì bỏ qua.</summary>
        public void AddListener<T>(EventDelegate<T> del) where T : GameEvent
        {
            if (del == null || lookup.ContainsKey(del)) return;

            var listener = new Listener { Source = del, Invoke = e => del((T)e) };
            lookup[del] = listener;
            if (!listeners.TryGetValue(typeof(T), out var list))
            {
                list = new List<Listener>();
                listeners[typeof(T)] = list;
            }
            list.Add(listener);
        }

        /// <summary>Gỡ listener. Gọi nhiều lần hoặc gọi khi chưa đăng ký đều an toàn, kể cả trong lúc Raise.</summary>
        public void RemoveListener<T>(EventDelegate<T> del) where T : GameEvent
        {
            if (del == null || !lookup.TryGetValue(del, out var listener)) return;
            lookup.Remove(del);
            if (listeners.TryGetValue(typeof(T), out var list)) Detach(list, listener);
        }

        /// <summary>Gỡ toàn bộ listener của mọi kiểu sự kiện.</summary>
        public void RemoveAllListener()
        {
            lookup.Clear();
            if (raiseDepth == 0)
            {
                listeners.Clear();
                return;
            }

            foreach (var list in listeners.Values)
            {
                for (var i = 0; i < list.Count; i++) list[i] = null;
                dirty.Add(list);
            }
        }

        /// <summary>
        /// Gọi mọi listener đăng ký đúng kiểu <c>e.GetType()</c>. Listener ném exception không chặn các listener
        /// sau; listener thuộc object đã bị huỷ được tự gỡ. Listener thêm vào trong lúc Raise chỉ nhận từ lần Raise sau.
        /// </summary>
        public void Raise(GameEvent e)
        {
            if (e == null)
            {
                Debug.LogError("[EventManager] Raise(null): bỏ qua.");
                return;
            }

            if (!listeners.TryGetValue(e.GetType(), out var list)) return;

            raiseDepth++;
            try
            {
                var count = list.Count;
                for (var i = 0; i < count; i++)
                {
                    var listener = list[i];
                    if (listener == null) continue;

                    if (listener.Source.Target is UnityEngine.Object owner && owner == null)
                    {
                        Debug.LogWarning($"[EventManager] Listener {listener.Source.Method.Name} của {e.GetType().Name} thuộc object đã bị huỷ mà chưa RemoveListener, đã tự gỡ.");
                        lookup.Remove(listener.Source);
                        Detach(list, listener);
                        continue;
                    }

                    try
                    {
                        listener.Invoke(e);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                }
            }
            finally
            {
                if (--raiseDepth == 0) Compact();
            }
        }

        private void Detach(List<Listener> list, Listener listener)
        {
            var index = list.IndexOf(listener);
            if (index < 0) return;

            // đang Raise thì chỉ đánh dấu null để không làm lệch vòng lặp, dọn sau khi Raise xong
            if (raiseDepth > 0)
            {
                list[index] = null;
                dirty.Add(list);
            }
            else
            {
                list.RemoveAt(index);
            }
        }

        private void Compact()
        {
            if (dirty.Count == 0) return;
            foreach (var list in dirty) list.RemoveAll(l => l == null);
            dirty.Clear();
        }
    }
}
