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
- **חישוב סטטוס אוטומטי** – לפי היסטוריית המשלוח (Open → InTreatment → Supplied/Late)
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
- קבצי XML נשמרים בתיקיית `xml/`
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
��── DalXml/       # XML persistence
├── DalTest/      # DAL tests
├── BlTest/       # BL tests
└── xml/          # Data files
```

---

> 📚 **פרויקט קורס**: מבוא לניתוח מערכות ופיתוח .NET
