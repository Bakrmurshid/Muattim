<div align="center">

![مُعتّم لويندوز](docs/cover-ar.png)

[![تنزيل النسخة المحمولة · ZIP](https://img.shields.io/badge/%D8%AA%D9%86%D8%B2%D9%8A%D9%84%20%D8%A7%D9%84%D9%86%D8%B3%D8%AE%D8%A9%20%D8%A7%D9%84%D9%85%D8%AD%D9%85%D9%88%D9%84%D8%A9%20%C2%B7%20ZIP-126897?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Bakrmurshid/Muattim/releases/download/v1.2.0/Muattim-Portable.zip) &nbsp; [![تنزيل المثبت · EXE](https://img.shields.io/badge/%D8%AA%D9%86%D8%B2%D9%8A%D9%84%20%D8%A7%D9%84%D9%85%D8%AB%D8%A8%D8%AA%20%C2%B7%20EXE-203B52?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Bakrmurshid/Muattim/releases/download/v1.2.0/Muattim-Setup.exe)

[![تنزيل أحدث إصدار](https://img.shields.io/github/v/release/Bakrmurshid/Muattim?label=%D8%AA%D9%86%D8%B2%D9%8A%D9%84&color=0879cc)](https://github.com/Bakrmurshid/Muattim/releases/download/v1.2.0/Muattim-Portable.zip) [![عدد التنزيلات](https://img.shields.io/github/downloads/Bakrmurshid/Muattim/total?label=%D8%A7%D9%84%D8%AA%D9%86%D8%B2%D9%8A%D9%84%D8%A7%D8%AA&color=008990)](https://github.com/Bakrmurshid/Muattim/releases) [![Windows 11](https://img.shields.io/badge/Windows-11-1475ba)](#التوافق) [![MIT](https://img.shields.io/badge/%D8%A7%D9%84%D8%AA%D8%B1%D8%AE%D9%8A%D8%B5-MIT-659800)](LICENSE) [![حالة البناء](https://img.shields.io/github/actions/workflow/status/Bakrmurshid/Muattim/build.yml?branch=main&label=%D8%A7%D9%84%D8%A8%D9%86%D8%A7%D8%A1)](https://github.com/Bakrmurshid/Muattim/actions/workflows/build.yml)

[English](README.md) · [تفاصيل الإصدار](https://github.com/Bakrmurshid/Muattim/releases/tag/v1.2.0)

</div>

<div dir="rtl">

## اختر نسختك

- **المحمولة (نوصي بها)**، فك ضغط الملف في مجلد يسمح بالكتابة، ثم شغّل `Muattim-Portable.exe`. تُحفظ إعداداتك في `settings.json` بجوار التطبيق. انسخ المجلد كاملًا لنقلها إلى جهاز آخر.
- **نسخة التثبيت**، شغّل `Muattim-Setup.exe` لإضافة التطبيق إلى قائمة ابدأ وتشغيله عند تسجيل الدخول. يمكنك إزالته من إعدادات ويندوز.

أغلق النسخة السابقة من قائمة المؤشر قبل التبديل. إذا انتقلت إلى المحمولة، عطّل التشغيل التلقائي في نسختك السابقة أولًا. الملفان غير موقّعين رقميًا.

## اضبط السطوع

مرّر الماوس فوق الشمس وحرّك العجلة. إذا بقيت الشاشة ساطعة عند الصفر، اسحب الشريط إلى اليسار لتعتيم إضافي يصل إلى 95%. انقر مرتين على المؤشر لإلغاء التعتيم.

اسحب المؤشر لنقله، أو انقر بزر الماوس الأيمن لتثبيته. لتغيير اللغة اختر **Settings** ثم **العربية**.

## المظهر

يبدأ مُعتّم بالوضع الداكن مع الشفافية. افتح **الإعدادات** وأوقف **الوضع الداكن** لاختيار المظهر الفاتح. ولخلفية معتمة، أوقف **الشفافية**. يحفظ التطبيق الخيارين. عند تفعيل التباين العالي في ويندوز تتوقف الشفافية تلقائيًا.

<img src="docs/brightness-ar.png" width="45%" alt="الوضع الداكن"> <img src="docs/brightness-ar-light.png" width="45%" alt="الوضع الفاتح">

<details>
<summary>معاينة الإعدادات</summary>

<img src="docs/settings-ar.png" width="45%" alt="إعدادات النسخة المحمولة"> <img src="docs/settings-ar-light.png" width="45%" alt="الإعدادات في الوضع الفاتح">

</details>

## التوافق

يحتاج مُعتّم إلى شاشة تدعم ضبط السطوع عبر WMI وإطار ‎.NET Framework 4.x. صُمم لشاشات الحواسيب المحمولة على ويندوز 11. تشمل طبقة التعتيم كل الشاشات المتصلة.

## بناء التطبيق

شغّل `./build.ps1` في PowerShell على ويندوز 64 بت. لإنشاء المثبّت أيضًا، مرّر مسار مترجم Inno Setup 6 باستخدام `-InnoCompiler`. تجد الملفات في `dist`.

[ترخيص MIT](LICENSE) © 2026 Bakr

</div>
