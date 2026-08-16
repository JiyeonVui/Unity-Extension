# Unity Extension

Package cá nhân chứa các wrapper/extension dùng chung cho các project Unity của tôi.

## Packages

- `com.jiyeonvui.analytics` — lớp abstraction (`IAnalyticsBridge`, `BaseAnalyticsManager`, `MultiAnalyticsManager`) cho phép gộp nhiều SDK analytics vào chung 1 API.
- `com.jiyeonvui.analytics.firebase` — bridge cho Firebase Analytics. Phụ thuộc `Firebase.Analytics`.
- `com.jiyeonvui.analytics.appsflyer` — bridge cho AppsFlyer. Phụ thuộc `AppsFlyerSDK`.

## Cài đặt vào project khác

1. Add repo này làm git submodule:
   ```bash
   git submodule add git@github-jiyeon:JiyeonVui/Unity-Extension.git Packages/Unity-Extension
   ```

2. Thêm dependency vào `Packages/manifest.json` của project đó:
   ```json
   {
     "dependencies": {
       "com.jiyeonvui.analytics": "file:../Packages/Unity-Extension/com.jiyeonvui.analytics",
       "com.jiyeonvui.analytics.firebase": "file:../Packages/Unity-Extension/com.jiyeonvui.analytics.firebase",
       "com.jiyeonvui.analytics.appsflyer": "file:../Packages/Unity-Extension/com.jiyeonvui.analytics.appsflyer"
     }
   }
   ```

## SDK gốc bắt buộc phải cài riêng

Các bridge trong repo này KHÔNG tự kéo SDK gốc xuống (Unity Package Manager không resolve git URL lồng trong `dependencies` của 1 package con). Phải add thủ công vào `manifest.json` của project cuối cùng:

**AppsFlyer** (qua Package Manager → Add package from git URL):
```
https://github.com/AppsFlyerSDK/appsflyer-unity-plugin.git#upm
```

**Firebase Analytics** — chọn 1 trong 2 cách:
- Tải `.unitypackage` chính thức tại https://firebase.google.com/download/unity, import trực tiếp (không cần sửa manifest.json).
- Hoặc dùng mirror UPM mã nguồn mở (đồng bộ hơn với cách quản lý package ở trên):
  ```
  https://github.com/GameWorkstore/com.google.firebase.analytics.git#12.10.0
  ```

Sau khi cài đủ 2 SDK gốc + 3 package trong repo này, project sẽ build được ngay.
