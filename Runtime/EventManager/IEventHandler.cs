namespace Vtcong.EventManager
{
    /// <summary>
    /// Quy ước cho class nghe sự kiện: đăng ký trong SubscribeEvents, gỡ trong UnsubscribeEvents.
    ///
    ///     public void SubscribeEvents() => EventManager.Instance.AddListener&lt;MoveResolvedEvent&gt;(OnMoveResolved);
    ///     public void UnsubscribeEvents() => EventManager.Instance.RemoveListener&lt;MoveResolvedEvent&gt;(OnMoveResolved);
    /// </summary>
    public interface IEventHandler
    {
        void SubscribeEvents();

        void UnsubscribeEvents();
    }
}
