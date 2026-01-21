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
└───────────────────┬───────────��─────┘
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
  [PL/LoginWindow.xaml.cs#L105-L109](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/LoginWindow.xaml.cs#L105-L109)

* **הוספת תכונת סיסמא (בשכבת הנתונים)** *(2 נק׳)* –  
  [DalFacade/DO/Courier.cs#L35-L38](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/DalFacade/DO/Courier.cs#L35-L38)

* **מימוש Singleton (Lazy + Thread-Safe) ב-DalList** *(1 נק׳)* –  
  [DalList/DalList.cs#L19-L26](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/DalList/DalList.cs#L19-L26)

* **מימוש Singleton (Lazy + Thread-Safe) ב-DalXml** *(1 נק׳)* –  
  [DalXml/DalXml.cs#L19-L26](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/DalXml/DalXml.cs#L19-L26)

* **שימוש בתכונות מצורפות (Attached Properties)** *(1 נק׳)* –  
  [PL/PasswordBoxHelper.cs#L11-L55](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/PasswordBoxHelper.cs#L11-L55)

* **קיבוץ רשימות (Grouping) לפי תכונה** *(2 נק׳)* –  
  [PL/Courier/CourierListWindow.xaml#L19-L23](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/Courier/CourierListWindow.xaml#L19-L23)

* **כפתור פעולה מותנה ברלוונטיות (מופיע/פעיל רק כשניתן לבצע)** *(2 נק׳)* –  
  [PL/Converters.cs#L338-L357](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/Converters.cs#L338-L357),  
  [PL/Courier/CourierListWindow.xaml#L161-L172](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/Courier/CourierListWindow.xaml#L161-L172)

* **תצוגה גרפית אינטראקטיבית - צביעה לפי סוג (Converter ויזואלי)** *(2 נק׳)* –  
  [PL/Converters.cs#L382-L408](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/Converters.cs#L382-L408),  
  [PL/Courier/CourierListWindow.xaml#L110-L117](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/Courier/CourierListWindow.xaml#L110-L117)

* **לחיצה על מקש ה-ENTER המדמה לחיצה על כפתור** *(1 נק׳)* –  
  [PL/Order/OrderWindow.xaml#L200-L203](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/Order/OrderWindow.xaml#L200-L203)

* **ולידציה משולבת ב-Binding ושימוש בטריגרים** *(2 נק׳)* –  
  [PL/Admin/AdminMainWindow.xaml#L19-L44](https://github.com/jduicb/minip/blob/b46eb749e31e508a1fecdccab40c0023d32fe3e4/PL/Admin/AdminMainWindow.xaml#L19-L44)

---

### מה נדרש להרצה (בקצרה)
- Visual Studio 2022
- .NET 8.0 SDK
- חיבור אינטרנט (המערכת משתמשת ב-LocationIQ לקריאות geocoding/directions)
- LocationIQ API key: המפתח מוטמע בקובץ `BL/Helpers/Tools.cs` (בריפו פרטי זה הושאר במכוון)

---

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
