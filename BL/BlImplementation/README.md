# שכבת Business Logic - מדריך מהיר

## 📋 מה זה?

שכבת ה-BL מתווכת בין ממשק המשתמש (UI) לשכבת הנתונים (DAL).  
היא מכילה את כל ההיגיון העסקי, בדיקות תקינות, והרשאות.

---

## 🗂️ מבנה התיקיות

```
BL/
├── BlApi/                  # ממשקים ציבוריים
│   ├── IBl.cs             # ממשק ראשי
│   ├── IAdmin.cs          # פעולות מנהל
│   ├── ICourier.cs        # פעולות שליח
│   └── IOrder.cs          # פעולות הזמנות
│
├── BlImplementation/       # מימושים פנימיים
│   ├── Bl.cs              # מימוש IBl
│   ├── AdminImplementation.cs
│   ├── CourierImplementation.cs
│   └── OrderImplementation.cs
│
├── Helpers/                # מנהלי עזר
│   ├── AdminManager.cs    # ניהול config ושעון
│   ├── CourierManager.cs  # לוגיקת שליחים
│   ├── OrderManager.cs    # לוגיקת הזמנות
│   └── Tools.cs           # geocoding, מרחקים
│
└── BO/                     # אובייקטים עסקיים
    ├── Courier.cs
    ├── Order.cs
    ├── Enums.cs
    └── Exceptions.cs
```

---

## 🚀 שימוש בסיסי

### 1. קבלת instance של BL
```csharp
using BlApi;

IBl bl = Factory.Get;
```

### 2. התחברות
```csharp
// כמנהל
var (role, id) = bl.Courier.Login(123456789, "admin_password");

// כשליח
var (role, id) = bl.Courier.Login(987654321, "courier_password");
```

### 3. פעולות מנהל
```csharp
// איפוס DB
bl.Admin.ResetDB(adminId);

// אתחול עם נתונים לדוגמה
bl.Admin.InitializeDB(adminId);

// קידום שעון
bl.Admin.AdvanceClock(adminId, BO.TimeUnit.Hour);

// קריאת הגדרות
var config = bl.Admin.GetConfig(adminId);
```

### 4. פעולות שליח
```csharp
// רשימת הזמנות זמינות
var orders = bl.Order.GetOpenOrdersForCourier(courierId);

// בחירת הזמנה
bl.Order.SelectOrderForDelivery(courierId, orderId);

// סיום משלוח
bl.Order.FinishDelivery(courierId, deliveryId, BO.DeliveryFinishType.Supplied);

// היסטוריית משלוחים
var history = bl.Order.GetClosedDeliveriesForCourier(courierId, courierId);
```

### 5. ניהול הזמנות (מנהל)
```csharp
// יצירת הזמנה
var order = new BO.Order 
{
    CustomerName = "ישראל ישראלי",
    CustomerPhone = "0501234567",
    Address = "רחוב הרצל 1, תל אביב"
};
bl.Order.AddOrder(adminId, order);

// רשימת הזמנות עם סינון
var orders = bl.Order.GetOrderList(
    adminId,
    filterProperty: BO.OrderFilterProperty.OrderStatus,
    filterValue: BO.OrderStatus.Open
);
```

---

##
---

## 🎯 חוקי הרשאות

| פעולה | מנהל | שליח | הערות |
|-------|------|------|-------|
| InitializeDB | ✅ | ❌ | |
| ResetDB | ✅ | ❌ | |
| AdvanceClock | ✅ | ❌ | |
| AddCourier | ✅ | ❌ | |
| UpdateCourier | ✅ | ✅ | שליח - רק עצמו |
| GetOrderList | ✅ | ❌ | |
| AddOrder | ✅ | ❌ | |
| SelectOrder | ❌ | ✅ | |
| FinishDelivery | ✅ | ✅ | שליח - רק משלוח שלו |

---

## 📊 סטטוסים

### OrderStatus
- **Open** - הזמנה חדשה, ללא משלוחים
- **InTreatment** - משלוח פעיל
- **Supplied** - סופק בהצלחה
- **Cancelled** - בוטל
- **Refused** - לקוח סירב

### ScheduleStatus
- **OnTime** - לפני זמן הסיכון
- **InRisk** - בטווח הסיכון (קרוב ל-deadline)
- **Late** - אחרי ה-deadline

---

## 🔍 בדיקות

### הרצת BlTest
```bash
cd BlTest
dotnet run
```

### תפריט ראשי
```
1. Login
2. פעולות מנהל
3. פעולות שליח
4. הצגת שעון
```

### איפוס מהיר
```csharp
bl.Admin.ResetDB(adminId);
bl.Admin.InitializeDB(adminId);
```

---

## ⚠️ שגיאות נפוצות

### `BlAuthorizationException`
```csharp
// ❌ שליח מנסה לאפס DB
bl.Admin.ResetDB(courierId);

// ✅ רק מנהל יכול
bl.Admin.ResetDB(adminId);
```

### `BlInvalidAddressException`
```csharp
// ❌ כתובת ריקה
var order = new Order { Address = "" };

// ✅ כתובת תקינה
var order = new Order { Address = "רחוב הרצל 1, תל אביב" };
```

### `BlCourierBusyException`
```csharp
// ❌ שליח עם משלוח פעיל מנסה לקחת עוד
bl.Order.SelectOrderForDelivery(courierId, orderId2);

// ✅ לסיים משלוח נוכחי קודם
bl.Order.FinishDelivery(courierId, deliveryId, FinishType.Supplied);
bl.Order.SelectOrderForDelivery(courierId, orderId2);
```

---

## 🧪 דוגמאות קוד

### מחזור חיים של הזמנה
```csharp
// 1. מנהל יוצר הזמנה
var order = new Order { CustomerName = "ישראל", Address = "תל אביב" };
bl.Order.AddOrder(adminId, order);

// 2. שליח רואה הזמנות זמינות
var available = bl.Order.GetOpenOrdersForCourier(courierId);

// 3. שליח בוחר הזמנה
bl.Order.SelectOrderForDelivery(courierId, order.Id);

// 4. שליח מסיים משלוח
bl.Order.FinishDelivery(courierId, deliveryId, FinishType.Supplied);
```

### סינון וסידור
```csharp
// הזמנות מאוחרות בלבד
var lateOrders = bl.Order.GetOrderList(
    adminId,
    filterProperty: BO.OrderFilterProperty.ScheduleStatus,
    filterValue: BO.ScheduleStatus.Late,
    sortProperty: BO.OrderSortProperty.RemainingTime
);

// שליחים פעילים לפי ביצועים
var topCouriers = bl.Courier.GetCourierList(
    adminId,
    isActiveFilter: true,
    sortProperty: BO.CourierSortProperty.OnTimeDeliveries
);
```

---

## 📞 תמיכה

- **תיעוד מלא:** `BL/README_COMPLETE_IMPLEMENTATION.md`
- **BO Entities:** `BL/BO/README_BO_IMPLEMENTATION.md`

---

**גרסה:** .NET 8  
**סטטוס:** ✅ Production Ready  
**עדכון אחרון:** ינואר 2025
