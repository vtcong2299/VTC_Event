# VTC Event

Bus sự kiện toàn cục. Sự kiện là class kế thừa `GameEvent`, đăng ký bằng `AddListener<T>`,
gỡ bằng `RemoveListener<T>`, phát bằng `Raise`.

Lưu ý: `Raise` chỉ gọi listener đăng ký đúng kiểu `e.GetType()`, listener đăng ký theo lớp cha
không nhận được. Đăng ký bằng lambda thì giữ lại tham chiếu để còn gỡ ra.

## Cài đặt

Unity > **Window > Package Manager > + > Add package from git URL**:

```
https://github.com/vtcong2299/VTC_Event.git
```

Không phụ thuộc package nào khác. Assembly runtime: `vtcong.event.runtime`.

## Cập nhật

Mỗi lần mở Unity Editor, package kiểm tra tất cả các package `com.vtcong.*` đang cài qua git URL.
Có bản mới hơn trên GitHub thì hiện hộp thoại: **Cập nhật**, **Để sau** hoặc **Bỏ qua bản này**.
Cài bằng git URL **không gắn tag** để nút Update của Package Manager lấy được bản mới.

## Dùng

```csharp
using Vtcong.EventManager;

public class CoinChanged : GameEvent
{
    public int Amount;
}

void OnEnable() => EventManager.Instance.AddListener<CoinChanged>(OnCoinChanged);
void OnDisable() => EventManager.Instance.RemoveListener<CoinChanged>(OnCoinChanged);
void OnCoinChanged(CoinChanged e) { }

EventManager.Instance.Raise(new CoinChanged { Amount = 10 });
```

- Listener ném exception không chặn listener khác: exception được ghi ra Console.
- Gỡ hoặc thêm listener ngay trong lúc `Raise` đều an toàn; listener mới nhận từ lần `Raise` sau.
- Quên `RemoveListener` trước khi object bị huỷ thì listener được tự gỡ kèm cảnh báo. Vẫn nên gỡ
  trong `OnDisable`/`OnDestroy`.
- Tắt Domain Reload thì bus được làm mới mỗi lần vào Play mode.
