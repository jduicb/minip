# 📦 Minip - מערכת ניהול משלוחים

מערכת לניהול חברת משלוחים: שליחים, הזמנות ומשלוחים.  
**C# .NET 8 | WPF | N-Tier Architecture**

---

## 🎯 תיאור המערכת

המערכת מאפשרת ניהול מלא של תהליך המשלוחים עם שני סוגי משתמשים:

| תפקיד | יכולות |
|-------|--------|
| **מנהל (Admin)** | ניהול שליחים והזמנות, צפייה בסטטיסטיקות, איפוס מערכת |
| **שליח (Courier)** | קבלת משימות, עדכון סטטוס משלוח, צפייה בהיסטוריה |

---

## 🏗 ארכיטקטורה

```
┌─────────────────────────────────────┐
│         PL (WPF Application)        │
│    Admin │ Courier │ Order Views    │
└───────────────────┬─────────────────┘
                    │
┌───────────────────▼─────────────────┐
│       BL (Business Logic Layer)     │
│  AdminManager │ CourierManager │    │
│  OrderManager │ DeliveryManager     │
└───────────────────┬─────────────────┘
                    │
┌───────────────────▼─────────────────┐
│    DalFacade (Interfaces + DO/BO)   │
└───────────────────┬─────────────────┘
           ┌────────┴────────┐
           ▼                 ▼
    ┌─────────────┐   ┌─────────────┐
    │   DalList   │   │   DalXml    │
    │ (In-Memory) │   │ (XML Files) │
    └─────────────┘   └─────────────┘
```

---

## 📊 ישויות עיקריות

| ישות | תיאור |
|------|-------|
| **Courier** | שליח: שם, טלפון, רכב, סטטוס פעילות |
| **Order** | הזמנה: כתובת, לקוח, משקל, שבריריות |
| **Delivery** | משלוח: קישור הזמנה-שליח, זמנים, מרחק, סטטוס |

---

## ✨ יכולות מרכזיות

### לוגיקה עסקית
- **חישוב סטטוס אוטומטי** – לפי היסטוריית המשלוח (Open ← InTreatment ← Supplied/Late) 
- **שיוך שליח אופטימלי** – חישוב מרחק בנוסחת Haversine
- **סינון ומיון חכם** – לפי סטטוס, עדיפות וסיכון

### ממשק משתמש
- **עדכונים בזמן אמת** – Observer Pattern בין חלונות
- **הרשאות לפי תפקיד** – תפריטים שונים ל-Admin ו-Courier
- **סימולטור** – תשתית ל-Threads ושעון מערכת

---

## 🛠 Design Patterns

| Pattern | שימוש |
|---------|-------|
| **N-Tier** | הפרדת שכבות PL/BL/DAL |
| **Singleton** | Factory ל-BL ו-DAL |
| **Facade** | ממשק אחיד ל-Business Logic |
| **Observer** | עדכון אוטומטי של UI |
| **Abstract Factory** | בחירה בין DalList/DalXml |

---
## 🔧 תוספות שבוצעו (עם קישור לשורות וניקוד)

* **שימוש נכון ומלא ב-TryParse בתוכניות בדיקה** *(1 נק׳)* –
  [LoginWindow.xaml.cs#L90-L94](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/LoginWindow.xaml.cs#L90-L94)

* **הוספת תכונת סיסמא (בשכבת הנתונים)** *(2 נק׳)* –
  [Courier.cs#L34-L37](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/DalFacade/DO/Courier.cs#L34-L37)

* **מימוש Singleton (Lazy + Thread-Safe) ב-DalList** *(1 נק׳)* –
  [DalList.cs#L18-L31](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/DalList/DalList.cs#L18-L31)

* **מימוש Singleton (Lazy + Thread-Safe) ב-DalXml** *(1 נק׳)* –
  [DalXml.cs#L13-L27](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/DalXml/DalXml.cs#L13-L27)

* **שימוש בתכונות מצורפות (Attached Properties)** *(1 נק׳)* –
  [PasswordBoxHelper.cs#L10-L54](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/PasswordBoxHelper.cs#L10-L54)

* **קיבוץ רשימות (Grouping) לפי תכונה** *(2 נק׳)* –
  [CourierListWindow.xaml#L18-L22](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Courier/CourierListWindow.xaml#L18-L22)

* **כפתור פעולה מותנה ברלוונטיות (מופיע/פעיל רק כשניתן לבצע)** *(2 נק׳)* –
  [Converters.cs#L325-L367](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Converters.cs#L325-L367),
  [CourierListWindow.xaml#L157-L171](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Courier/CourierListWindow.xaml#L157-L171)

* **תצוגה גרפית אינטראקטיבית - צביעה לפי סוג (Converter ויזואלי)** *(2 נק׳)* –
  [Converters.cs#L369-L415](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Converters.cs#L369-L415),
  [CourierListWindow.xaml#L110-L115](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Courier/CourierListWindow.xaml#L110-L115)

* **לחיצה על מקש ה-ENTER המדמה לחיצה על כפתור** *(1 נק׳)* –
  [OrderWindow.xaml#L198-L203](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Order/OrderWindow.xaml#L198-L203)

* **ולידציה משולבת ב-Binding ושימוש בטריגרים** *(2 נק׳)* –
  [AdminMainWindow.xaml#L18-L41](https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Admin/AdminMainWindow.xaml#L18-L41)

---

#
## 🚀 התקנה והרצה

### דרישות
- Visual Studio 2022
- .NET 8.0 SDK

### הרצה
```bash
git clone https://github.com/jduicb/minip.git
```
1. פתח את `minip.sln`
2. הגדר את `PL` כ-Startup Project
3. Build & Run

### הגדרות
- קבצי XML נשמרים בנתיב יחסי `../xml/` (יחסית לתיקיית ה-bin של הפרויקט)
- מעבר בין DalList ל-DalXml דרך Factory

---

## 🧪 בדיקות

| פרויקט | תיאור |
|--------|-------|
| `DalTest` | בדיקות CRUD לשכבת הנתונים |
| `BlTest` | בדיקות לוגיקה עסקית |

---

## 📁 מבנה הפרויקט

```
minip/
├── PL/           # WPF UI (Admin, Courier, Order views)
├── BL/           # Business Logic + BO entities
├── DalFacade/    # Interfaces + DO entities
├── DalList/      # In-memory implementation
├── DalXml/       # XML persistence
├── DalTest/      # DAL tests
├── BlTest/       # BL tests
└── xml/          # Data files
```

---

> 📚 **פרויקט קורס**: מבוא לניתוח מערכות ופיתוח .NET

```
