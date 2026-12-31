# 01 — SKYCRAFT Master Command
## Master Technical Direction, Android Compatibility & Adaptive Performance Charter

**Project:** SKYCRAFT — Level 01: The First Flight  
**Phase:** DESIGN & RESEARCH ONLY — GAME CODING NOT AUTHORIZED YET  
**Repository:** basittv17-creat/SKYCRAFT  
**Document version:** 2.1 · [آزاد دنیا](#world) · 2026-12-31 · [مکمل مہم، نقشے اور تصویری خاکے](#campaign)  
**Companion:** [PLAN.md](PLAN.md)

> یہ گیم کے لیے پہلا ماسٹر کمانڈ اور تکنیکی منصوبہ ہے۔ موجودہ مرحلے میں صرف تحقیق، تصویری خاکے، سین ڈیزائن اور دستاویزات کی اجازت ہے۔ Unity پروجیکٹ، گیم کوڈ، APK، AAB، سکرپٹس، خودکار builds یا deployment ابھی شروع نہیں کرنے۔ ہر نیا تکنیکی فیصلہ گیم کی اصل ضروریات، حقیقی ڈیوائس ٹیسٹ اور صارف کی منظوری کے مطابق دستاویزی شکل میں درج ہوگا۔

<a name="world"></a>

## آزاد دنیا • World Pass

**بنیادی فیصلہ** — گیم کھولتے ہی «آزاد سفر» اور «کہانی» برابر نمایاں ہوں۔ پہلے کھیلنے والے کو زبان چننے کے بعد کوئی سبق، مشن، کرایہ یا لاگ اِن پورا کیے بغیر جگہ منتخب کرنے دیں۔ جس کا کھیل محفوظ ہے اسے «وہیں سے جاری رکھیں» بھی دکھائیں۔ پرانے افتتاحی پوسٹر میں مینو کی جگہ اس فیصلے کو ترجیح دیں۔ اس حصے کے اصول پوری دستاویز میں سفر اور کہانی کی شرطوں پر مقدم ہیں۔

![چھ خیالی علاقوں کا سفری نقشہ](Designs/Posters/04-World-Pass.png)

### ایک ہی دنیا میں تین طرح سے کھیلیں

- **آزاد سفر** میں مقام چنیں، پیدل نکلیں، کلب کی سواری لیں یا مفت جہاز سے پرواز کریں۔ پہلا منظر چنتے ہی کنٹرول کھلاڑی کے پاس ہو۔ اسکرین پر کہانی کا تیر، الٹی گنتی اور خود کھلنے والا مشن بند رہیں۔ جہاں چاہیں اپنا نشان رکھیں۔ نشان مٹانے سے کام منسوخ نہ ہو۔
- **کہانی** میں ورکشاپ کی ڈائری کھولیں۔ S01-C سے آگے صرف اسی انتخاب پر جائیں۔ 48 کارڈ، ڈائری، معائنہ اور تین دائرے صرف اپنے تیار کیے ہوئے جہاز کا اختتام پانے کی شرط ہیں۔ کلب کی مفت پرواز کا کوئی آخری دائرہ نہیں۔ کہانی کی دعوت دوبارہ صرف جرنل سے کھلے۔
- **ورکشاپ** ہر علاقے کے کلب سے دستیاب ہے۔ پہلے دن سے نمائشی جہاز کا رنگ، پٹی، دم کا نشان اور کیمرہ چنیں۔ تین تیار نمونوں پر شکل کا فرق دیکھیں۔ اپنی پسند کا ڈیزائن محفوظ کرکے بعد میں اپنے جہاز پر لگائیں۔ نمائشی پرزے کہانی کی گنتی نہیں بڑھاتے۔
- ایان یا زارا کا انتخاب کلب پر بدل سکیں۔ ساتھی کو ساتھ رکھیں یا تنہا گھومیں۔ اشارے دونوں صورتوں میں جرنل سے دستیاب ہوں۔ بالغ رہنما سفر کی کہانی میں موجود رہیں۔ مرکزی کردار بدلنے سے اشیا، گفتگو یا رقم دوبارہ نہ ملے۔

### چھ خطے، بارہ اختیاری سرگرمیاں

یہ دنیا مختلف جغرافیائی ماحول سے متاثر چھ خیالی، مقامی طور پر محفوظ کھلے خطوں پر مشتمل ہے۔ تمام چھ پہلے دن دستیاب ہیں۔ خطوں کے درمیان نقشے سے مختصر قابلِ ترک سفر ہے۔ ہر خطے میں پیدل راستہ، سواری کا چکر، پرواز کا مقام، کلب اور دو سرگرمیاں ہوں۔ عالمی نقشے کی تصویر ماحول کا حوالہ ہے۔ مقامات کی شناخت نیچے دیے گئے نمبروں اور ناموں سے کریں۔

| مقام | بغیر مشن کے کیا کریں | پہلی سرگرمی اور کامیابی | دوسری سرگرمی اور کامیابی | دنیا میں نظر آنے والا اثر |
|---|---|---|---|---|
| W1 قراقرم | صحن سے دیودار کے پل تک سائیکل | پل، چھت اور برفانی چوٹی ایک فریم میں لائیں | تین رنگ کی پتنگوں کو ان کی ڈور کے نشان سے ملائیں | چوک پر پتنگوں کی قطار |
| W2 ساحلی بازار | فیری کی چھت سے بندرگاہ دیکھیں | کشتی پر بنے دو نقش درست گودی سے ملائیں | نقشے کے بغیر گھنٹی، نیلی چھت اور گھڑی والی گلی تلاش کریں | شام کو بازار کے فانوس روشن |
| W3 سبز وادی | کھیتوں کے بیچ ٹرین میں بیٹھیں یا پگڈنڈی پر چلیں | تصویر میں پل کا غائب عکس مکمل کریں | صرف دو اسٹاپ میں پھول اور چائے کی ٹوکری پہنچائیں، دونوں سامان ایک ہی اسٹاپ پر لیں | اسٹیشن پر پھولوں کی نمائش |
| W4 سنہری صحرا | میلے کے کھلے ڈرائیونگ پارک میں بگی چلائیں | دو راستوں میں سے ایک چن کر تین جھنڈے چھوئیں | رصدگاہ میں چار ستاروں کا خاکہ گھما کر ملائیں | رات کو روشن محراب |
| W5 مرجان کی جھیل | شفاف تہہ والی کشتی یا کلب طیارہ لیں | دو چٹانوں کے درمیان قوس کی تصویر لیں | گول، تکونی اور مربّع نشانات والی تین بوئیوں کا اپنا راستہ بنائیں اور پورا کریں | گھاٹ پر کھلاڑی کا روٹ کارڈ |
| W6 شمالی خلیج | برفیلے ساحل پر روشنی کا مینار دیکھیں | آسمانی روشنی کے ساتھ مینار فریم میں رکھیں | برف کے تین ٹکڑوں کے عکس اصل شکلوں سے ملائیں | کلب میں تصویری نمائش |

ہر سرگرمی پہلی بار 50 کریڈٹ اور ایک مقامی اسٹیکر دے۔ دونوں کے بعد متعلقہ منظر تبدیل ہو۔ کل 600 اضافی کریڈٹ، اصل کہانی کے حساب سے الگ رسیدوں میں۔ ایک ہی بٹوے میں دکھائیں۔ ری پلے پر انعام دوبارہ نہیں ملتا۔ کوئی کام قبول نہ کرنے پر بھی تمام راستے، مفت سواری اور وقت بدلنے کا اختیار موجود ہوں۔ W5 اور W6 کی تفریح شروع سے ہے، بعد کی ڈاک اور موسمی مہمات اپنے اضافی قصے لاتی ہیں۔

![آزاد کھیل کے چار منظر](Designs/Posters/05-Free-Roam.png)

### آزاد کھیل کی ایک مثال

زارا ساحلی بازار سے فیری پر بیٹھتی ہے۔ دور نیلی چھت دیکھ کر وہیں نشان لگاتی ہے۔ راستے میں دوست کی ترسیل کی پیشکش آتی ہے۔ «ابھی نہیں» دبانے سے صرف چھوٹا کارڈ ہٹتا ہے۔ وہ صحرا کا بگی ٹریک چنتی ہے، آدھا چکر لگا کر باہر نکلتی ہے اور شمالی خلیج میں شام کا وقت منتخب کرتی ہے۔ مینار کی تصویر مقامی البم میں رہتی ہے۔ اگلی بار اسی مقام پر واپس آ سکتی ہے۔ اس پورے سفر میں کہانی 0/48 پر رہ سکتی ہے۔

### مشن روکنا اور بدلنا

| اختیار | فوری نتیجہ | دوبارہ آنے پر |
|---|---|---|
| صرف دیکھیں | مقصد، متوقع وقت، خرچ، انعام اور متبادل کھلیں | کوئی وعدہ یا کٹوتی نہیں |
| قبول کریں | ایک فعال نشان، باقی کام فہرست میں | اگلا نامکمل قدم دکھائیں |
| بعد میں | نشان اور ٹائمر چھپیں، ادھورا کام محفوظ | پچھلا درست مرحلہ، سامان اور رقم برقرار |
| چھوڑ دیں | عارضی سامان واپس، زیرِ التوا ضمانت واپس، مستقل دریافتیں برقرار | چیلنج نئے سرے سے، مکمل سفر کا کرایہ دوبارہ واپس نہیں |
| آزاد سفر پر جائیں | فعال کام خود رک جائے، واپسی کی جگہ محفوظ ہو | ایک دباؤ سے اسی چیک پوائنٹ پر مفت واپسی |
| راستہ بدلیں | پرانی پیشکش روک کر نئی پیشکش کا خرچ پہلے دکھائیں | ہر رسید اور انعام صرف ایک بار |

تمام A تا H کاؤنٹر شروع سے تعلیمی نمونے پیش کریں۔ کھلاڑی اپنی مرضی سے کوئی بھی اصل کارڈ پہلے حاصل کر سکے، حتیٰ کہ H06 بھی۔ اس کی پہلی کامیابی پر جرنل خاموشی سے بن جائے۔ A01 ہمیشہ مفت ہے۔ پہلے سے مکمل سبق، رسید اور نصب کارڈ کہانی شروع کرنے پر برقرار رہیں۔ 600 کا ابتدائی تحفہ لفافہ کھولنے پر صرف ایک بار ملے۔ اگر A01 پہلے مل گیا ہے تو 01E اور 01F میں موجودہ حالت دکھائیں اور صرف باقی کام کروائیں۔ گروپ کی چھ رسیدیں مکمل ہوتے ہی انعام ملے۔ کہانی کے سراغ الگ فہرست میں رہیں اور ڈائری پڑھتے وقت ان کی داستانی ترتیب بحال ہو۔ آخری ملاقات کے لیے کہانی کا آغاز اور آٹھ مہریں لازم ہیں۔ مکمل آزاد کھیل میں منظر خود نہ چلائیں۔

### دنیا کو زندہ رکھنے والے انتخاب

- صبح، دوپہر، شام اور رات کلب کے نقشے سے منتخب کریں۔ بارش یا صاف موسم بدلنے پر سراغ نہ چھپے۔ دکاندار شام کو اسٹال سے کیفے منتقل ہو تو پرانے اسٹال پر مقام اور خدمات کا بورڈ باقی رہے۔ کوئی حقیقی دن، حاضری، ضائع ہوتا انعام یا نیٹ ورک گھڑی استعمال نہ ہو۔
- پیدل، سائیکل، کشتی، بند تفریحی راستے پر بگی اور آرکیڈ پرواز خود کنٹرول کریں۔ عام سڑک پر بس، ریل اور وین کا سفر بالغ ڈرائیور کے ساتھ ہو۔ سواری چھوڑنے پر قریب ترین محفوظ مقام دکھائیں۔ «راستہ بھول گیا» مفت کلب تک لے جائے۔ سمندر یا خطے کی حد پر اگلی منزل، واپس مڑنے اور وہیں رہنے کے انتخاب ہوں۔
- کلب پر «میرا راستہ» سے تین تا چھ نشان چنیں، نام کی جگہ آئیکن لگائیں، خود آزمائیں۔ اپنی بہترین مقامی کارکردگی سے مقابلہ اختیاری ہو۔ تصویر موڈ میں دنیا رک جائے، انٹرفیس چھپے، زوم اور زاویہ بدلیں۔ 12 مقامی تصویروں کی حد پر اگلی تصویر سے پہلے انتخاب دیں۔ فون کے کیمرے، عوامی شیئرنگ یا رابطوں تک رسائی درکار نہیں۔
- ایک ہاتھ کے لیے مقام دبانے سے چلنا، پرواز کے لیے خودکار توازن اور اختیاری سمت کا تیر۔ خاموش کھیل میں گھنٹی کی جگہ لہروں کا نشان ہو۔ رنگ کے ساتھ ہر پتنگ پر الگ شکل ہو۔ فوٹو چیلنج میں واضح فریم اور خودکار سیدھ دستیاب ہوں۔ اسکرین پر ایک وقت میں صرف قریب کا فعل نمایاں ہو۔

### فنی حدود اور آزمائش

چھوٹے فون پر ایک ہی فعال خطہ، باقی دنیا کے لیے نقشہ۔ پرانے 65 MB علاقائی بجٹ میں 23 مشترکہ، 12 قراقرم، 10 ساحل اور باقی چار کے لیے 5 فی خطہ تجویز ہیں۔ مختلف علاقوں کے لیے مشترکہ عمارتیں، الگ چھتیں، نباتات اور رنگ۔ سجاوٹ کم کرتے وقت کسی سرگرمی کا نشان نہ ہٹے۔ اگر ہدف پورا نہ ہو تو پہلے اصل فون کے نتائج کے ساتھ منصوبہ دوبارہ دیکھیں۔ لازمی مواد کو خاموشی سے آن لائن نہ منتقل کریں۔

ہر مقامی پروفائل میں مقام، سواری، منتخب وقت، نشان، پسندیدہ راستے، سرگرمی کی رسیدیں، فعال اور رکے کام، کہانی کی علیحدہ حالت اور البم محفوظ کریں۔ پرانے سیو پر نئے چھ علاقے کھولیں، پہلے کے 48 نمبروں اور بٹوے کو نہ چھیڑیں۔

1. نئے پروفائل، صفر کریڈٹ اور ہوائی جہاز موڈ میں چھ خطے، مفت کلب پرواز، کشتی اور بگی آزمائیں۔ کوئی سبق لازم نہیں۔
2. پہلے H06، پھر A01 حاصل کرکے کہانی کھولیں۔ دونوں موجود، 600 کا تحفہ صرف ایک دفعہ، ڈائری کے سراغ درست ترتیب میں ہوں۔
3. سامان کے ساتھ کہانی روکیں، آزاد سفر کریں، فون بند کرکے دوبارہ کھولیں۔ ادائیگی، نشان اور سامان دوبارہ شمار نہ ہوں۔
4. تمام 12 سرگرمیاں مکمل کرکے 600 اضافی کریڈٹ اور چھ مقامی تبدیلیاں گنیں۔ دوبارہ کھیلنے سے رقم نہ بڑھے۔
5. مجوزہ تجرباتی ہدف ہے کہ پانچ نئے آزمائشی کھلاڑیوں میں سے کم از کم چار بیرونی مدد کے بغیر پہلی منزل چنیں، کام روکیں اور دوبارہ تلاش کریں۔ ہر ناکام کوشش کی وجہ نوٹ کریں۔ کوئی نتیجہ ابھی ناپا نہیں گیا۔

### پلے اسٹور سے حاصل کردہ ڈیزائن فیصلے

جائزہ ڈویلپر کی شائع کردہ تفصیل پر مبنی ہے۔ ان گیمز کے عملی کارکردگی ٹیسٹ نہیں کیے گئے۔

| گیم | فہرست میں نمایاں تجربہ | SKYCRAFT میں الگ اطلاق |
|---|---|---|
| [SimplePlanes](https://play.google.com/store/apps/details?id=com.jundroo.SimplePlanes) | پرزوں سے ڈیزائن اور تجرباتی پرواز | کلب کے نمونے پر پہلے رنگ آزمائیں، حاصل کردہ حصوں سے بنے جہاز پر اپنی شناخت رکھیں |
| [OTR](https://play.google.com/store/apps/details?id=com.dogbytegames.offtheroad) | مختلف سواریاں، کھوج اور سامان کی ترسیل | سواری بدلتے وقت تعلیمی سفر، ادھورے کام اور سامان برقرار |
| [Flight Pilot](https://play.google.com/store/apps/details?id=com.fungames.flightpilot) | کھلے نقشے میں آزاد پرواز | پہلے ہی دن بلا شرط کلب پرواز، اپنا راستہ، بعد میں اپنے جہاز کی تقریب |

اصل شناخت قراقرم کے بچے، گم شدہ صفحہ، علمی ورکشاپ اور بدلتی دنیا ہیں۔ نقشے، نام، کردار، آواز اور انٹرفیس اصل رہیں۔ پلے اسٹور پر آزاد سفر کی اصل ریکارڈنگ پہلے دکھائیں اور اس کے بعد اختیاری کہانی۔ حتمی تشہیر میں وہی خصوصیات دکھائیں جو ریلیز میں آزمائی گئی ہوں۔

## 1. Mission and non-negotiable product vision

- SKYCRAFT is an original, family-friendly, educational third-person 3D open-world adventure. The player investigates clues, travels between regions, talks to mentors and suppliers, solves fair logical challenges, gathers materials, completes fictional factory missions, assembles a virtual civilian aircraft and completes the first flight.
- تمام کردار مکمل طور پر منفرد، humanized 3D کارٹون، دلکش اور اعلیٰ معیار کے ہوں گے۔ بنیادی کہانی میں زیادہ تر بچے اور ان کے دوست ہوں گے؛ بالغ استاد، انجینئر اور دیگر ذمہ دار ماہرین ان کی رہنمائی کریں گے۔ فوٹو ریئلسٹک حقیقی افراد اور پہلے سے موجود مشہور کرداروں کی نقل استعمال نہیں ہوگی۔
- Premium stylized art, natural anatomy and expressive animation, beautiful environments, readable amber/charcoal interface, strong narrative, meaningful exploration, and intelligent challenges must remain recognizable on every supported graphics tier.
- Preserve all core missions, educational explanations, inventory, interactive conversations, puzzle accessibility, save progress and flight gameplay across profiles. Only the visual detail, render workload, nonessential background activity and asset residency may scale. No player must lose mission progress because of a graphics change.
- Aircraft components are represented through simplified virtual educational models, names, purposes and fictional game assembly interactions. This is entertainment, not a certified aircraft manufacturing or flight-training guide.
- One maintainable Android-first product and one gameplay/save-data model. Avoid maintaining separate gameplay implementations or forks for low-end and high-end phones.

### 1A. Fully offline and child-led story rules (owner direction)

- **مکمل آف لائن گیم:** انٹرنیٹ صرف ابتدائی Google Play installation یا صارف کی مرضی کی مفت اپ ڈیٹس کے لیے ہوسکتا ہے۔ ایک بار مکمل گیم انسٹال ہو تو airplane mode، بغیر SIM، بغیر Wi-Fi اور بغیر اکاؤنٹ کے بھی نئی گیم شروع، تمام جاری شدہ کہانی اور مشنز مکمل، مقامی save/continue، تمام لازمی نقشے، تعلیمی کارڈ، آڈیو، مشن اشارے اور کنٹرول دستیاب رہیں۔ No first-launch download, remote configuration, online entitlement, advertisements, server claims, mandatory patch check, AI API, or network-dependent puzzles.
- Optional free online content or app updates can be opened only on user request, preferably through a parent-facing section for children. Updates are secondary to play, clearly state download size, fail gracefully offline, and do not lock existing missions, remove saves, collect unnecessary personal data, or make the story artificially depend on connectivity.
- Use child-led adventure storytelling, friendship, intelligence, humor, curiosity, mild mystery, suspense and varied atmosphere. Fictional disappearance/theft of non-dangerous clues and investigation can add gentle mystery; no glamorization or instruction in wrongdoing, realistic weapon use, graphic injury, extreme horror, threatening jump scares or cruelty. Children investigate with responsible adult guidance, safe virtual activities and appropriate help. Emotional stakes come from discovery and problem-solving.
- Every chapter teaches a general aviation or material-science concept (aircraft part identification, purpose, material properties, simplified virtual factory stages, quality reasoning, safety awareness and planning). Explain concepts in approachable language and use progressively challenging puzzles with optional hints and feedback. Fictional production simulations are educational abstractions, not actionable real-aircraft construction instructions. Do not use a real engineering blueprint or claim that an in-game build is safe or flight-certified.
- Keep scenes varied: scenic travel, discoveries, dialogue, logic, optional observation challenges, gentle suspense, workshops, animated lessons and rewarding achievements. Do not repeatedly ask the player to collect glowing objects in empty spaces. Avoid time-pressure barriers preventing children from learning; adjust hint level, optional complexity and resource-management challenge, while all difficulty modes retain the complete educational story.
- Offline acceptance: perform a complete fresh-install launch and a full released-story route in airplane mode, including save/exit/relaunch, all regions, all mandatory missions, educational text/audio and completion. Test the optional updates flow without internet; it must provide a clear dismissible message and leave main gameplay available. Do not mark this requirement complete until verified.

## 2. Android compatibility objective and actual limits

**Primary ambition:** support compatible Android devices with physical RAM starting from 1 GB; scale upward through 2, 3, 4, 6, 8, 12, 16 GB and future devices without arbitrarily excluding higher capacities.

**Important:** RAM alone does not prove compatibility. The minimum for running an engine is not a promise that a large 3D game runs smoothly. Available process memory, GPU and driver support, CPU architecture, OS version, storage throughput, thermal headroom, screen resolution and battery state all matter. Android shares physical memory between processes and GPU resources. The game must never advertise universal support or guaranteed frame rates before physical-device testing.

### Engine-version decision (before implementation)

| Candidate | Documented Android player baseline | Decision |
|---|---|---|
| Unity 6.3 LTS (6000.3) | Android 7.1/API 25+, ARMv7 NEON or ARM64, GLES 3.0+ or Vulkan, 1 GB+ RAM | Preferred compatibility candidate to benchmark if wider legacy coverage remains necessary. |
| Unity 6.7 LTS (6000.7) | Android 8/API 26+, ARMv7 NEON or ARM64, GLES 3.1+ or Vulkan, 1 GB+ RAM | Preferred newer candidate if it meets the required coverage and real-device performance. |
| Future supported Unity LTS | Re-evaluate official OS, graphics and ABI requirements | Upgrade only after comparing compatibility, tooling, regressions, release compliance, and actual player results. |

The expanded 1 GB requirement changes the earlier provisional preference for Unity 6.7. The selected Unity version must be supported and use its latest tested patch at implementation time. Unity 6.7 cannot support GLES 3.0-only devices lacking Vulkan. Do not silently drop such devices or promise to support them without evidence. Compare compatible versions using the same lightweight prototype and representative assets after design approval. Record results and lock the supported OS/API/GPU/ABI matrix before production; never ship an unsupported or insecure obsolete toolchain merely to widen device coverage.

Minimum SDK and target SDK are distinct. Current Play submission target is API 36 or newer as of 2026-12-31; re-verify at release. This requirement does not imply that the minimum supported OS is Android 16.

## 3. Languages, engines and technology stack

| Area | Planned technology | Scope |
|---|---|---|
| Core game | C# in a supported Unity 6 LTS | Gameplay, interactions, quests, inventory, world management, save system, input and quality controller. |
| Runtime rendering | Universal Render Pipeline (URP) plus ShaderLab/HLSL where necessary | One scalable mobile 3D renderer. Use simple validated shader variants; no HDRP dependency. |
| Android compatibility | ARM64 IL2CPP; ARMv7 IL2CPP where supported by selected toolchain/device coverage | 64-bit Play support is mandatory; consider 32-bit for compatible legacy devices only after testing. |
| Android native bridge | Kotlin or Java only where a required platform function is not covered by Unity | Narrow, optional and version-guarded interfaces. No second gameplay framework. |
| Native performance | C/C++ only for a verified, necessary native plugin or profiled bottleneck | Prefer Unity's managed architecture and measured optimization. IL2CPP generates native code as part of the build. |
| Art pipeline | Blender, glTF/FBX as appropriate, compressed textures and rigged models | Original stylized 3D characters, modular environments, vehicles and civilian aircraft; offline authoring only. |
| Data | ScriptableObjects and versioned JSON or other validated data formats | Data-driven content, localization, quests, inventory and save migrations. |
| Interface | Unity UI Toolkit or uGUI, chosen after touch, localization and performance tests | Landscape-first, scalable, high-contrast UI; support safe areas and readable Urdu/English text. |
| Mobile input | Unity Input System | Touch controls and optional accessible alternatives. |
| Audio | Unity Audio with streamed long clips, compressed short effects and bounded voices | Original or authorized audio; quality and voices scale without interrupting gameplay. |
| Build and release | Unity Hub Android tooling, Android SDK/NDK/JDK, Gradle, APK test builds and signed AAB | Pin compatible versions when implementation is authorized. |
| Profiling | Unity Profiler, Memory Profiler, Android Studio/Perfetto, Android Vitals | Compare release-like builds on actual devices. |

Flutter/Dart is not part of the 3D runtime. Do not introduce additional frameworks solely because they are modern. Apply Jobs/Burst, GPU instancing and other advanced packages only if supported and profiling verifies a useful performance gain; preserve fallback paths.

## 4. Automatic device capability and adaptive rendering system

Design a device capability and quality controller as a first-class system. It must not classify using only the phone brand, CPU name, core count or RAM number.

1. **First launch:** read supported graphics APIs/features, approximate total RAM and low-memory classification, ABI, Android version, display size/refresh rate, available storage and GPU capabilities. Use a conservative default; keep the initial UI/boot scene lightweight. Perform a brief benchmark only when useful and avoid intrusive delays.
2. **Choose a tier:** use the weakest critical resource and validated device behavior. A phone with 8 GB RAM but a weak GPU can select a lower tier. Use a tested Vulkan path on modern devices and GLES fallback when supported by that engine and device. Validate manifests and distribution filters; do not assume a renderer fallback can bypass an unsupported API.
3. **Runtime feedback:** monitor rolling CPU and GPU frame times, frame pacing, memory pressure, GC/allocation spikes, temperature/thermal state where supported, and asset loading. Use Unity Adaptive Performance/Android ADPF when a compatible provider/API is available; otherwise use measured frame-time and memory-based fallbacks. The deprecated Android Memory Advice beta must not be a dependency.
4. **Automatic scaling:** reduce settings in a controlled order based on whether the bottleneck is GPU, CPU or memory. Gradual adjustments, hysteresis, settling time and a cooldown prevent rapid quality oscillation and repeated asset loading.
5. **GPU-bound:** reduce internal render resolution, visual effects, shadow distance/quality, reflections, anti-aliasing and decorative mesh/vegetation density. Keep text, touch controls and puzzle elements at readable UI resolution.
6. **CPU-bound:** reduce nonessential crowd activity, distant AI/animation frequency, decorative simulation and culling overhead. Preserve input response, collision, core mission logic and flight/gameplay behavior. Do not arbitrarily change gameplay physics or puzzle difficulty with FPS.
7. **Memory-bound:** evict optional assets, LODs, textures, unused audio and caches; limit asynchronous loading concurrency. On Unity low-memory notifications, use a safe recovery path, save progress, downgrade residency and avoid reloading evicted content immediately. Never inflate heap or force resources beyond safe platform capabilities.
8. **Thermal or battery stress:** lower workload and sustainable target frame rate, honor OS power/game-mode signals where available, and provide a battery-saver option. Never overclock the device or require root access or modified operating systems.
9. **Recovery:** raise quality slowly after sustained headroom. Avoid expensive profile switches and shader compilation during critical gameplay; defer asset swaps to safe opportunities.
10. **Player control:** Auto (default), Battery Saver, Ultra Low/Lite, Low, Balanced, High and Ultra (when validated). Players can cap their preferred quality and FPS. Safety downgrades for overheating or severe memory pressure may override a manual preference, with clear nonintrusive status feedback. Remember preferences locally and allow reset/recalibration.
11. **Privacy:** classify devices locally without collecting persistent device fingerprints; no mandatory analytics, unnecessary permissions or network access for basic gameplay.

## 5. Graphics profiles and initial engineering budgets

RAM bands below are approximate eligibility hints only; measured capability selects final quality. These figures are **provisional design budgets, not benchmark results or device guarantees**. Revise after actual profiling; no release claim based solely on these numbers. Internal resolution scale is relative to the configured render surface; UI remains legible at the device's native UI scale.

| Profile | Nominal device | FPS target | Initial internal scale | Art and rendering policy |
|---|---|---|---|---|
| Ultra Low / Lite | 1 GB RAM, compatible weak CPU/GPU | 30, validate first; emergency lower cap only as a temporary recovery | 0.50–0.65 | Minimal forward URP, very small streamed sectors, baked lighting, compressed low-resolution textures, few background NPCs, no costly post-effects, simple contact/blob shadows if affordable. |
| Low | 2–3 GB | 30 | 0.65–0.75 | Lightweight textures and mesh LODs, short shadow distance or baked shadows, modest vegetation and particles. |
| Balanced | 4–5 GB | 30; 45 only on suitable tested refresh rate | 0.75–0.90 | Medium LODs, controlled real-time shadows and effects, moderate background density. |
| High | 6–8 GB | 30/60 selectable where sustained | 0.90–1.00 | Richer textures, improved lighting, detailed landscapes, more background life and shadows. |
| Ultra | 12 GB+ and proven fast GPU/CPU, or other validated high-capability hardware | 60 target; higher refresh optional only if validated | Up to 1.00 | Highest validated art assets and effects, greater view distance, quality shadows and weather; never assume RAM alone qualifies. |

Initial profiling experiment for Lite: target a small base installation and a representative active gameplay memory footprint of approximately 200–250 MiB PSS steady-state, with a provisional short peak ceiling of 300 MiB; use actual OS memory-pressure/termination observations to establish the device-safe limit. These are aggressive planning goals, not guaranteed Unity usage. Track native/GPU memory and platform metrics alongside PSS because one metric alone does not represent all memory pressure. For higher profiles, establish measured budgets for each asset category and peak using real device telemetry rather than multiplying by total RAM. If the Lite target cannot be reached, optimize content and streaming first; if it still fails, report the confirmed minimum honestly and get a decision on narrowing supported hardware versus further design simplification before shipping. A 1 GB target must never be marked complete without a physical-device pass.

For asset delivery, use small boot/base content, install-time packs for ALL required released story gameplay, and optional high-definition or future expansion packs. Revised provisional goal: target a compressed initial download near 80–120 MB, preferably 100 MB or less if feasible. Follow the explicit whole-level footprint targets and measurement rules in Section 5A. Lite users must never automatically download unused high-resolution packs.

Frame-time budgets: 30 FPS ≈ 33.3 ms; 45 FPS ≈ 22.2 ms; 60 FPS ≈ 16.7 ms. Target consistent presentation using Android optimized frame pacing and refresh-rate-compatible caps. Report measured sustained rates and slow frames instead of assuming peak FPS is representative.

## 5A. Compact game size and low-memory mandate (owner priority)

**صارف کی بنیادی ترجیح:** SKYCRAFT کو کم RAM، کم ڈاؤن لوڈ MBs اور کم اسٹوریج کے اندر ممکنہ حد تک خوب صورت، مکمل اور دلچسپ بنانا ہے۔ یہ ترجیح تمام آئندہ ڈیزائنوں، اثاثوں، سینز، فنکشنز اور ڈیولپمنٹ کے فیصلوں پر لاگو ہوگی۔ صرف پہلے ڈاؤن لوڈ کو چھوٹا دکھانا کافی نہیں؛ مکمل لازمی پہلے لیول کا ڈاؤن لوڈ اور حقیقی installed footprint بھی کم رکھنا ہوگا۔

### Proposed measurable size budgets — not tested or guaranteed

| Measurement | Provisional target / priority |
|---|---|
| Initial compressed device-specific download | 80–120 MB; stretch target 100 MB or less |
| Full mandatory Level 01 Lite content, including the initial download | At most 250 MB total compressed download if feasible |
| Full Level 01 Lite installed footprint | Aim for 500 MB or less after installation, excluding separately elected HD packs; measure actual disk space, updates and temporary space |
| 1 GB devices, active gameplay memory | Aim for 200–250 MiB PSS steady-state; initial short peak target at or below 300 MiB, subject to actual device-safe measurements and native/GPU metrics |
| Optional future expansions and HD packs | Separate, explicitly sized, downloadable only when freely elected; every region required for the currently released story is included at installation |

These are strict planning ambitions to test, optimize and revise transparently, not evidence that the complete game currently fits the budgets. Report initial store download, total required download for Level 01, installed footprint, optional packs, cache/save data and temporary install/update requirements separately. Never market a small base app as the complete game if additional mandatory downloads are required. Preserve the core Level 01 gameplay on every validated profile; no hidden mandatory high-resolution downloads.

### Footprint optimization requirements

1. Design a **Lite-first asset baseline**, then explicitly add enhanced High/Ultra assets. Reuse modular character rigs, environmental pieces, atlas textures, materials and animations. Keep the same recognizable character style, narrative and core puzzles across tiers.
2. Every asset must justify its installed size, runtime memory cost and visual benefit. Use small validated meshes and LODs, appropriate texture sizes and GPU-native compression, optimized skeletal animation data and compressed audio. Do not package large source Blender files, poster images, reference art, duplicate unused models, editor-only files or redundant textures into the game runtime.
3. Establish a size and memory budget before approving each scene and asset category. During actual development, inspect Unity build reports, device-specific AAB download estimates and real installed packages to identify oversized content and dependency bloat. Keep only required packages and supported native dependencies; strip unused code and shader variants safely. Retain 64-bit compatibility and validated low-end fallback.
4. Separate compressed downloads from in-use RAM. Loading a compact file can require considerably more memory after decompression. Use small, asynchronously loaded sectors; limit concurrent decoding/loading, release unused assets predictably and avoid simultaneous high-memory copies. Never load every region, factory, vehicle, voice clip or aircraft at boot.
5. Deliver one compact complete core game. All mandatory regions, story content, models, puzzles, audio, localized interface and lessons for the currently released game must be delivered with the app installation (install-time asset packs if needed). Base Lite art is sufficient for all mandatory gameplay. High-detail graphics, future expansions and optional voice enhancements may be offered as free, clearly sized, user-initiated downloads; offer Wi-Fi-only controls, pause/resume and storage checks. No required download, sign-in, advertising or internet check after installation to begin or finish any released core story mission.
6. Keep optional caches bounded and reclaimable, preserve saves and purchased/unlocked content metadata, provide clear safe controls to remove optional downloaded packs, and recover cleanly from storage exhaustion or interrupted downloads. Never delete user progress to reclaim space.
7. Treat app startup, world transitions, repeated travel, factory scenes, flight and returning from the background as peak-memory scenarios. Log and profile these locally on representative 1 GB and 2 GB devices, plus higher profiles. A smaller download must not introduce frequent stutter, memory pressure, crashes or unnecessarily long loads.
8. If actual complete Level 01 cannot meet the proposed budget, first optimize scene scope, duplication, asset density, compression, package dependencies and streaming. Present the real measured footprint, trade-offs and revised options to the owner before enlarging mandatory content or changing device support. Do not compromise essential puzzles, accessibility, offline functionality or save integrity merely to reach a marketing number.

**Design approval gate:** each new poster/scene specification must describe what the Lite profile retains, what decorative detail scales down or becomes optional, which assets can be reused, and any expected memory/download risk. No coding or build is authorized during the present design phase.

## 6. World streaming and asset architecture

- Partition the world into connected regions and smaller content sectors to preserve the feeling of a vast open world without loading countries, factories or terrain simultaneously. Use lightweight map representation for long-distance travel. Design streaming boundaries, safe transitions, prefetch zones and recovery if a load fails.
- Use Unity Addressables/additive asynchronous loading where appropriate; independently load/unload terrain cells, NPC groups, workshop interiors, aircraft models, localization and audio. Limit concurrent operations according to profile; avoid synchronous loading and loading spikes.
- Use model LOD groups, collision proxies, occlusion/frustum/distance culling, terrain LODs, instancing/batching, atlases and modular reuse. Profile SRP Batcher, GPU instancing and other optimizations; choose compatible strategies, don't assume every combination improves performance.
- Original art assets must be designed with mobile triangle, material, draw-call, animation, texture and memory budgets. Create explicit Lite/Low/High variants; keep recognizable silhouette and color. Use mipmaps and GPU-native compression; ETC2 fallback on compatible GLES devices and ASTC where supported, with Play texture-compression targeting as validated. Avoid runtime decompression of unsupported formats.
- Prefer baked lighting and inexpensive stylized material design as the baseline. Higher tiers may enable additional lighting/shadows/weather/particles only if supported. Avoid expensive real-time global illumination, ray tracing, excessive render passes, large HDR render targets and unnecessary depth/opaque texture copies on baseline hardware.
- Stream or prefetch longer audio where appropriate, cap nonessential simultaneous voices and recycle short sound effects. Pool recurring effects and NPC objects; avoid creating and destroying excessive objects during play.
- Keep core world state separate from rendering and persistent across unload/reload. Only nearby entities need detailed animation/AI; distant entities maintain simple simulation states. Puzzle clues and important interactables must stay readable and accessible on all profiles.

## 7. Software architecture and content rules (for future implementation)

Design modular systems with clear boundaries: game bootstrap; capability/quality controller; world streaming; character and camera/input; NPC dialogue; quest and puzzle engine; resource/inventory/economy; fictional factory challenges; virtual assembly/inspection; flight simulation; art/audio presentation; save/load; localization; and Android build integration.

- Use data-driven mission definitions with unique IDs, prerequisites, success/failure states, hints, accessible feedback, rewards and recovery. No soft locks; player can retry or use an alternate solution when the story allows.
- Do not tie simulation correctness to render frame rate. Maintain stable game time and carefully profiled fixed-step physics. Keep input responsive even while quality or assets change.
- Fully offline core play after the initial complete app installation. Make every released main-story mission, region, lesson, save and control available without a network, account, ads or server dependency. Save at meaningful events, use versioned transactional saves with safe recovery, handle app pause/resume, interruptions, rotation constraints, low storage and process restarts. Preserve progress when the OS kills a background process.
- No code unrelated to the approved milestone, no broken placeholders presented as features, no secret API keys or signing material in this public repository. Use original or appropriately licensed assets and record provenance. Pin dependencies, prefer supported packages, avoid unreviewed SDKs and collect only necessary data with consent if such features are approved later.
- Family-friendly content and accessibility: non-punitive hint system, readable contrast, comfortable touch targets, adjustable text/volume and camera sensitivity; localize Urdu/English layout and test right-to-left text. Preserve clear challenge feedback and rewarding progress.
- High quality means a coherent world, reliable gameplay, visual consistency and measured stable performance. Do not prioritize decorative graphics at the expense of usability, memory safety or core gameplay.

## 8. Mandatory real-device validation and acceptance gates

Before coding begins, agree on a device test matrix and a representative performance vertical slice. After implementation is authorized, do not claim support until tests pass.

| Required category | Representative validation |
|---|---|
| 1 GB compatible device / Android Go when available | Physical low-memory device, weak CPU/GPU, relevant OS/API and ABI; install, startup, tutorial, travel, workshop, NPC/puzzle, save/reload. |
| 2–3 GB | Old-to-mid architecture, storage and GPU; full representative gameplay cycle, memory pressure and quality fallback. |
| 4–6 GB | Mainstream phones, at least two different supported GPU families where practical; measure Balanced/High. |
| 8–12 GB+ | Modern Vulkan-capable phone, varied refresh rates and resolution; verify 60 FPS target only when sustainable. |
| Android compatibility | Oldest supported OS, current Android, both validated ABIs, supported graphics backends and 16 KB native memory page-size devices/builds. |

Measure using release-like Android builds, actual hardware and consistent test conditions; editor/emulators alone are insufficient for physical performance claims. Test cold start, warm resume, repeated region changes, crowds, factory interaction, assembly/flight, 30-minute sustained sessions, battery saver/thermal pressure, process death, low storage, memory warnings and offline mode. Record device, OS, ABI, graphics API, selected tier, scene, elapsed time, median/p95 frame time, slow frames, FPS, memory (PSS/native/GPU/platform metrics as available), maximum observed footprint, loading and errors. Report loading time separately.

Proposed target for a claimed 30 FPS profile: sustained target in representative active gameplay, with frame-time distributions near 33.3 ms and no recurring freezes; inspect and address p95/slow-frame outliers. A transient lower-FPS emergency fallback is not evidence of a passing 30 FPS profile. For High/Ultra, apply the same test at selected validated frame rate. No reproducible crash, ANR, OS low-memory termination in the agreed normal test suite, progress loss, blocked puzzle or severe quality oscillation. Profile repeatedly and fix bottlenecks at the source; do not hide failures by disabling essential game features. Document exceptions and any revised target for owner approval.

For every device tier claimed, retain a test report. Track Android Vitals crash, ANR, slow-session and memory indicators during any approved closed tests and after release. The 1 GB ambition is a mandatory research/validation item, not a marketing guarantee.

## 9. Android distribution readiness (future, not now)

- Android App Bundle for Google Play; APK only for appropriate device testing. Sign using owner-controlled release materials kept out of Git. ARM64 support and verified 16 KB page-size compatibility across the engine and native dependencies; include ARMv7 only if validated.
- Target API 36+ per the current Play requirement, and check updated policy, SDK/NDK/JDK and dependency compatibility again at release. Set minimum SDK from actual chosen engine and tested device matrix. Validate manifests/hardware feature filters and Google Play device catalog rather than forcing unsupported installs.
- Use Play Asset Delivery/texture-compression targeting where appropriate; mandatory content must be install-time, not on-demand after launching. Validate complete install, storage, interruption recovery and offline play from first launch through the final mission in airplane mode. High-resolution packs optional for capable devices.
- Play Console quality, Data Safety, privacy policy, content rating, target-audience settings and any applicable personal-account closed-test requirements must be reviewed at release. Do not publish, configure ads, create cloud services or introduce analytics without separate owner direction. Public GitHub does not mean the game has been released.

## 10. Repository operating order — design phase only

This document is the first technical master command; the existing PLAN.md remains the 18-part design roadmap. For each subsequent approved design, prepare a numbered design specification, screenshot/poster concept reference, game-flow/UX detail, asset list, performance implications for each profile and open decisions. Do not begin implementation until the owner explicitly changes the project's phase.

- Preserve original plans and approved design references; number and version changes, and record justification when evidence requires altering earlier choices.
- During design, use Markdown and visual concept assets only. Do not add scaffolding, engine project files, source code, build workflows or build outputs. Do not create issues, releases or other repository changes unrelated to the current authorized design task.
- For future implementation, work in small reviewed milestones, document tests, provide reproducible verification, and use Git history/branches to avoid overwriting approved work. Do not claim completion without a real result.
- At each step, report what was added, what was verified, what remains and any untested assumption. If a technical constraint conflicts with the 1 GB objective, explain the evidence and give viable options to the owner before changing the confirmed support target.

## 11. Research references (official sources)

The following references support platform facts and recommended approaches. The graphics settings, budgets, milestones and gameplay design above are project-specific proposals, not measured performance or official requirements unless marked as such.

1. [Unity 6.3 LTS player requirements](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements) — Android/API/ABI, RAM and graphics requirements.
2. [Unity 6.3 Android compatibility](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/introducing/requirements-and-compatibility) — GLES 3.0 support and API 36 targeting.
3. [Unity 6.7 LTS player requirements](https://docs.unity.com/en-us/engine/6000.7/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements) — Android/API/ABI, RAM and graphics requirements.
4. [Unity 6.7 Android compatibility](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/introducing/requirements-and-compatibility) — GLES 3.1 minimum, Vulkan and URP.
5. [Unity Adaptive Performance](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction) — workload adaptation and bottleneck/thermal signals.
6. [Android Dynamic Performance Framework](https://developer.android.com/games/optimize/adpf) — Android thermal/CPU optimization.
7. [Android game memory management](https://developer.android.com/games/optimize/memory-overview) — process memory management and measurement.
8. [Unity rendering optimization on mobile](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-optimize-rendering) — mobile rendering and bandwidth.
9. [Unity mobile memory reduction](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-reduce-memory) — memory risks and asset management.
10. [Unity Addressables asynchronous scenes](https://docs.unity.com/en-us/com.unity.addressables/4.1.2/manual/loading-scenes) — asynchronous loading; select package version compatible with chosen engine.
11. [Android frame pacing and slow-session guidance](https://developer.android.com/games/optimize/vitals/slow-session) — frame pacing and sustained performance.
12. [Play texture compression targeting](https://developer.android.com/guide/playcore/asset-delivery/texture-compression) — device-specific texture delivery.
13. [Android 16 KB page size compatibility](https://developer.android.com/guide/practices/page-sizes) — native library and build compatibility.
14. [Google Play target API requirements](https://support.google.com/googleplay/android-developer/answer/11926878) — current API target levels; verify again before release.
15. [Play Console technical quality requirements](https://support.google.com/googleplay/android-developer/answer/17492799) — 64-bit and 16 KB compatibility.
16. [Unity mobile settings reference](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-settings-reference) — mobile build and rendering considerations.

**Master command status:** Design specification only. No game source code, Unity project, build or implementation has been created by this document.


# Design 01 — The Beginning / Scene 01: The Missing Page

**Status:** Visual concept and design specification; no code, audio, animation, gameplay, UI implementation or builds have been made.  
**Revision:** Child-led original humanized 3D cartoon visual direction, replacing the earlier provisional adult lead.  
**Scene ID:** L01-S01 · First launch through first playable tutorial.  
**Scope:** Design 01 of 18; story, boot, main menu, difficulty selection, narrated opening and first objective.

## Visual concept poster (the exact image shared in chat for review)

![SKYCRAFT Scene 01 — The Missing Page; six visual mockups of launch, live menu, difficulty, arrival, mystery and first gameplay](Designs/Posters/01-The-Missing-Page.png)

This is the original generated concept poster, not an actual screenshot or final production art. The reference is for design/production review and is not an asset to bundle into the game runtime. Exact original PNG SHA-256: 58e82c2dde1ae833f534dca4a6850238fe6c7ba5505669f9393396e27bb8bec9. In screen 06, the mountain/wind/sun cards are provisional atmospheric journal clue icons visible before interaction; after inspecting the journal, the actual educational matching UI displays the aircraft-part icons described below. All characters and environments must be created as original rigged 3D assets; use the composition, colors and understandable screen hierarchy as reference. Proposed names/dialogue and screen positions remain editable in subsequent design review.

## A. Characters, atmosphere and opening premise

- **Ayaan / ایان** (proposed age 12): curious and observant child inventor; dark tousled hair, warm aviator-style jacket and contrasting backpack; default playable character for this chapter.
- **Zara / زارا** (proposed age 12): courageous, resourceful child friend; teal jacket and satchel; contributes clues and questions. She is an important peer, not merely a decorative companion.
- **Ustad Rahim / استاد رحیم:** kind adult mentor and retired workshop engineer; silver beard, traditional cap, warm clothing; encourages thinking, makes virtual safety boundaries clear and assists the children.
- Setting: a fictional Karakoram mountain village, an old workshop surrounded by green hills and snow-covered peaks; striking golden daylight gradually changing to soft rain and cool shadows inside. Maintain beautiful original 3D cartoon styling and humanized expressive faces, accurate hands and proportions. No real faces or copied characters.
- Mystery: the old inventor's journal is missing a page. A harmless clue hints at a trail of materials, puzzles and places. The children investigate with the mentor; nobody is threatened or injured. Curious suspense, not distressing horror. This question drives future chapters: what was recorded on the missing page, and who moved it?

## B. Complete screen and scene sequence

| Screen | State and visual | What the player does / what happens next |
|---|---|---|
| S01-A — boot / animated splash | Brief locally loaded skyline and paper glider silhouette crossing SKYCRAFT title; simple camera pan, soft wind and glider whoosh. No ads, online login, loading advertisement or required update. | Launch game. Use real local load status if needed; never fake progress. Let a tap skip optional animation as soon as menu is ready. For Lite/reduced-motion, show lightweight static logo/art and simple fade. |
| S01-B — living main menu | Cozy mountain workshop exterior. Ayaan casually walks/looks toward the hangar, Zara waves nearby, subtle foliage/cloud motion and golden light. Camera gently drifts; all controls stay stationary and readable. Menu animation loops without requiring a video file or streamed assets. | Free Roam and Story share equal priority. Free Roam goes straight to the world selector. Story goes to S01-C; Continue becomes available only with a valid local save; Settings opens language, audio, brightness/motion, accessibility and graphics choices; Optional Updates is secondary and never required. Back from settings returns to same menu. |
| S01-C — choose adventure | Ayaan and Zara portraits, three readable cards: Explorer (more help), Engineer (recommended balanced), Expert (harder optional logic/less help), Begin Journey. Small back button. | Select difficulty and begin. All story areas and learning remain accessible in every mode. Allow changing hint preferences later without deleting progress. Use explicit confirmation before overwriting an existing save; first-time player needs no account. |
| S01-D — arrival / opening cinematic | Wide valley at sunrise, children follow a calm path toward Karakoram workshop, meet Ustad Rahim by door. Gentle camera transitions based on live local 3D or lightweight static panels at low profile, subtitled dialogue. | Watch or skip the short local cinematic. Skipping immediately surfaces the same objective/history in the local journal. No action punishment or time pressure. |
| S01-E — mystery / missing page reveal | Soft rain outside, safe warm workshop interior. Old inventor journal on wooden desk, a page missing. Small flickering lamp, distant creak and music-free atmospheric rain; no jump scare. Zara points at familiar aviation symbols and mentor calmly encourages investigation. | Observe the clue; select Continue / advance subtitle. The missing-page premise and journal objective must be stored in the save, regardless of cinematic playback. |
| S01-F — first playable tutorial | Third-person camera behind Ayaan in a small streamed workshop cell; Zara nearby. Journal highlighted naturally by desk lamp, minimal touch HUD (move stick, camera swipe and interact button, objective text and optional hint). | Move to the workbench, interact with journal, inspect symbols, solve first educational matching challenge. Save completion and unlock the workshop investigation objective for the next scene. |

### Proposed timing and pacing

Boot and transition animation may be about 2–5 seconds on a ready device, but actual startup must be measured, no forced minimum wait. Display menu promptly after local assets are available. Main menu has no forced cinematic. Arrival cinematic about 25–35 seconds and journal reveal about 15–25 seconds, with skip/advance and subtitles; first playable tutorial about 2–4 minutes depending on player. All timings are design targets and can be adjusted after usability/performance testing.

## C. Narrative script (proposed Urdu dialogue with English UI equivalents)

**Opening visuals:** Paper glider, mountain panorama, village pathway, warm-colored workshop. The mentor opens the door to greet the children.

**استاد رحیم:** ہر بڑی ایجاد ایک سوال سے شروع ہوتی ہے۔ تم دونوں کو ایک ایسی اڑان کا خواب پورا کرنا ہے جس کی کہانی ابھی ادھوری ہے۔  
**ایان:** لیکن استاد جی، ہم شروع کہاں سے کریں؟  
**زارا:** دیکھو، یہاں تو ایک پرانی نوٹ بک بھی ہے!  
**استاد رحیم:** یہ میرے استاد کی یادگار ہے۔ اس میں جہاز کے مختلف حصوں کے بارے میں سیکھنے کی بہت سی باتیں لکھی ہیں۔  
**زارا:** رکیے! اس کا ایک صفحہ غائب ہے۔  
**ایان:** شاید باقی صفحات میں کوئی اشارہ ہو۔ ہم اسے کیسے تلاش کریں؟  
**استاد رحیم:** گھبرانے کی ضرورت نہیں۔ پہلے جو معلومات ہمارے پاس ہیں انہیں سمجھو۔ مل کر سوچو، اور جلد بازی نہ کرو۔  
**Objective shown:** Inspect the journal / نوٹ بک کا جائزہ لیں۔

Voice, music and final audio are later production work. Design for optional captions and subtitles in Urdu and English; use brief ambient effects such as paper flutter, wind, birds, soft rain and gentle workshop creaks, with an accessible volume control. Do not make essential hints audio-only.

## D. First cognitive challenge — The Three Symbols

The journal shows three educational icons. **Wing / پر**، **Propeller / پروپیلر** اور **Landing Gear / لینڈنگ گیئر**.
- The abstract clue asks: Which part helps generate lift as air flows around it? Player selects the wing icon, with a short animation explaining the general purpose of a wing.
- Follow-up challenge: match the other two icons to their primary roles (propeller moves air to provide thrust; landing gear supports ground movement and landing). Offer child-friendly visual cards and short explanations.
- Incorrect response provides calm, specific conceptual feedback and allows unlimited retries; Explorer includes a visual hint, Engineer uses a textual clue, Expert may reveal the explanation after a thoughtful attempt. No coins, penalties, lost time, or involuntary ads.
- Correct matching awards a journal entry (not a real aircraft build instruction) and reveals a new harmless clue for the next scene. The next scene opens with a clear instruction such as "Talk to Ustad Rahim"; its detailed mission is deliberately left for the following design.
- The tutorial verifies that movement, camera interaction, captions, controls and first save work. Keep the first task simple enough to learn, then increase multi-step logic later.

## E. Offline, mobile performance and accessibility checklist for Scene 01

- All six states and their required assets are bundled at install time, including offline Urdu/English text, icons, required audio/subtitles and save metadata. No initial content downloads, remote config, login, ad or network wait. Settings/Optional Updates available independent of the opening sequence. If offline, show a brief dismissible message only when the player voluntarily requests updates; gameplay continues.
- Keep boot/title/menu asset count small. Main menu reuses character rigs and a compact workshop exterior rather than loading the world. On 1 GB Lite profile, use a static background or minimal animated loop, baked light, low-poly LODs and a lightweight fade; preserve exactly the same menu, story and puzzle. High profile may add foliage/motion, lighting and particles. Avoid high-resolution pre-rendered intro videos and duplicate assets.
- Loading: initialize conservative device profile, preload only necessary local assets, avoid large memory spikes. Main gameplay workshop cell loaded asynchronously and never waits for internet. Unload cinematic-only assets on entry. Keep touch controls readable and responsive. Reduced motion, text readability, subtitles, larger buttons and clear skip navigation.
- Save checkpoints: after difficulty/intro start, after the journal discovery, and after first puzzle completion. Restore accurately after pause, process kill, app close and airplane-mode relaunch. Invalid/missing save disables Continue; handle recovery gracefully.
- Asset scope: Ayaan, Zara, Rahim, character rig/animations (walk, wave, point, inspect, talk), modular workshop exterior/interior, small mountain vista, paper glider prop, journal/pages and three educational icons; amber/charcoal UI widgets and localized text. Optional cosmetic details never hide clues or affect success.
- Quality acceptance for future implementation: verify airplane-mode first launch, complete story skip/replay, difficulty choices, fresh start/continue, puzzle wrong/correct/hint paths, update-offline dismissal, touch controls and safe local save. On an actual compatible 1 GB device measure cold/warm startup, active memory, peak transition memory, sustained frame times and input responsiveness. Mark no target complete until tested; no marketing screenshots presented as gameplay until built.
- Scene completion criteria during today's design-only phase: six screen concepts, story and dialogue, first puzzle, complete flow, offline policy, scalable visual direction and the exact visual poster stored and linked here. No source code or implementation.

**End state:** first tutorial completed; the player knows basic touch movement and has learned the three aircraft-part functions, and the missing journal page remains the overarching mystery. Continue the next numbered scene only after review.




# Level 01 — The Aircraft Quest: Research-backed parts, open-world journeys and mission economy

**Status:** DESIGN ONLY, broad system blueprint; no code, assets for production, playable level, aircraft build or completed gameplay.  
**Scope:** The next master-plan expansion after Scene 01 (The Missing Page). It establishes the collection list and mission architecture across Designs 03, 05–14; each detailed scene and poster is still to be planned in order.  
**Aircraft concept:** fictional original civilian strut-equipped high-wing single-piston-engine propeller training aircraft with fixed tricycle landing gear. The game's full-size 3D representation should look structurally credible with recognizable exterior parts, but its fit slots, dependencies, dimensions and mechanics are fictional and not an actual aircraft engineering blueprint.

## A. Research basis — real parts versus game modules

FAA's introductory aeronautical material describes common major structures including fuselage, wings, empennage, landing gear and powerplant. Its overview of aircraft systems further covers engines/propellers, fuel, electrical, ignition, cooling, lubrication and environmental systems. NASA's educational materials explain wing lift, stabilizers, ailerons, rudder, elevator, propulsion and other recognizable parts. Individual part counts are model/configuration dependent; counting fasteners and internal pieces leads to large catalogs. No authoritative fixed number applies to all airplanes, and we have not obtained or reproduced a manufacturer's parts catalog. The 48 below are **48 proposed collectible game modules**, not a real complete bill of materials. One module can represent a paired component or a collection of internal parts; all are presented at conceptual teaching level.

The real-world sources support names and functions. Locations, mission tasks, crafting tokens, economy figures, slots and rewards are invented for SKYCRAFT. Real aircraft production and airworthiness require qualified engineers/technicians, model-specific approved data and appropriate regulatory inspection; the game does not supply dimensions, specifications, actual fabrication instructions, operating procedures or certification. Children never perform dangerous machinery, fuel-handling, electrical or flight operations in real life; all such play is abstract virtual learning under story mentor guidance.

## B. Visual concept board

![SKYCRAFT Level 01 — The Aircraft Quest, eight mobile concept screens](Designs/Posters/02-The-Aircraft-Quest.png)

This new original generated concept board is the exact image shared in chat. Eight screens: parts journal, route/budget planner, earning credits, authorized bank-themed vault logic contest, travel and transport, supervised factory visit, cargo/inventory and virtual assembly. The image is a design reference, not actual gameplay and must not be packaged into the mobile runtime.

Exact original PNG fingerprint (SHA-256): `fa26b105875e9e2a1f5922303ff29e47d14a76d6e52fa580e6675f67b08cee26`.

## C. Complete Level 01 collectible module catalog — 8 systems × 6 modules

Each ID is permanent for design and saves. The source column identifies a fictional approved supplier/education zone; the puzzle column describes the game's safe virtual learning interaction. Every module has its own inspectable 3D model, short general function card (Urdu and English), acquisition milestone and visible pending/obtained/assembled status. Obtainable units may be delivered as a sealed kit; no real sourcing specification or actual construction sequence is implied.

### Group A — Fuselage / بنیادی باڈی (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| A01 | Body frame | Supports the aircraft's body | Metal Works: identify structural versus cosmetic sample cards |
| A02 | Bulkhead set | Separates/supports structural sections | Metal Works: match cross-section silhouettes |
| A03 | Stringer/longitudinal member set | Supports body structure along its length | Metal Works: pattern completion on a toy structural model |
| A04 | Fuselage exterior panels | Create the outer body surface | Materials Lab: compare general properties of aluminum, steel and composite sample icons |
| A05 | Cabin floor structure | Supports the cabin interior | Workshop supply depot: distribute fictional cargo weights on a training diagram |
| A06 | Door/window frame set | Supports openings in the body | Metal Works: match a labeled frame to shape silhouettes |

### Group B — Wings / پَر (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| B01 | Left wing structural carrier | Represents the left wing structure | Aero Factory: identify left/right model silhouettes |
| B02 | Right wing structural carrier | Represents the right wing structure | Aero Factory: mirrored pattern logic |
| B03 | Spar set | Main lengthwise structural members of the wing | Aero Factory: identify the highlighted member by function |
| B04 | Rib set | Helps give a wing its shape and structure | Aero Factory: sequence abstract shape cards |
| B05 | Wing exterior panel set | Represents wing outer surfaces | Materials Lab: visual surface-quality comparison |
| B06 | Wing strut set | External support on the selected strut-equipped concept | Metal Works: match support icons to annotated toy model |

Structural carriers are game-level collection abstractions, not physical extra assemblies counted on top of actual spars and ribs.

### Group C — Tail & flight-control surfaces / دم اور سمت (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| C01 | Horizontal stabilizer | Helps longitudinal stability | Aero Factory: recognize the horizontal tail surface |
| C02 | Elevator | Helps control pitch | Learning Lab: associate pitch with a short toy-plane animation |
| C03 | Vertical stabilizer | Helps directional stability | Aero Factory: match vertical-tail silhouette |
| C04 | Rudder | Helps control yaw | Learning Lab: arrow-direction matching with a toy plane |
| C05 | Aileron set | Helps control roll | Learning Lab: identify roll versus pitch versus yaw |
| C06 | Flap set | Changes wing lift and drag characteristics | Wind exhibit: compare simplified before/after airflow visualization |

### Group D — Landing gear / زمین پر حرکت اور لینڈنگ (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| D01 | Main landing gear leg set | Supports the airplane on ground | Gear Works: identify load-support icon |
| D02 | Nose gear unit | Supports front of selected tricycle concept | Gear Works: match front/side silhouette |
| D03 | Main wheel assemblies | Allow ground movement | Wheel Works: shape/symmetry classification |
| D04 | Nose wheel assembly | Supports front ground movement | Wheel Works: crate label reasoning |
| D05 | Brake module | Helps slow ground movement | Learning Lab: friction concept matching with toy wheels |
| D06 | Tire set | Contact between wheel and surface | Polymer Works: match flexibility and grip sample cards |

### Group E — Powerplant / حرکت پیدا کرنے کا نظام (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| E01 | Sealed piston engine unit | Produces mechanical power for the propeller | Powerplant Museum: energy-conversion concept quiz, sealed approved game kit |
| E02 | Propeller unit | Provides thrust by moving air | Wind exhibit: match thrust arrow to a toy propeller animation |
| E03 | Engine mount module | Represents support for engine | Powerplant supplier: recognize mounting function on an abstract 3D model |
| E04 | Cowling module | Covers engine area | Powerplant supplier: compare exterior shape cards |
| E05 | Cooling module | Helps manage engine heat | Training lab: compare heat-transfer sample animations |
| E06 | Intake/exhaust educational module | Represents air entry and exhaust flow | Powerplant Museum: arrange labeled input/output concept icons, no real routing or fitting |

The engine kit includes its internal parts/lubrication as a simplified sealed module. Never expose actual internal engine-building, fuel handling, tuning, mechanical tolerances, exhaust routing, fastening or test procedures.

### Group F — Fuel & electrical / توانائی اور بجلی (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| F01 | Fuel tank set | Represents fuel storage | Systems Lab: label a sealed inert model tank |
| F02 | Fuel delivery module | Represents fuel supply to powerplant | Systems Lab: general supply-to-consumer concept animation, no actual configuration |
| F03 | Ignition module | Represents system that initiates combustion | Powerplant Museum: identify an energy-conversion concept card |
| F04 | Battery module | Stores electrical energy | Circuit Center: identify energy storage icon |
| F05 | Charging module | Helps replenish electrical energy | Circuit Center: compare consumption and replenishment using virtual tokens |
| F06 | Electrical distribution/wiring module | Represents transfer of electrical power to systems | Circuit Center: connect abstract matching symbols in a puzzle, no real wiring diagram |

No fuel, battery or electrical work is performed physically by the children; real hazards stay outside the interactive mechanics.

### Group G — Flight controls & instruments / کنٹرول اور معلومات (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| G01 | Control stick/yoke | Pilot input device | Aviation Learning Center: match input to virtual pitch/roll animation |
| G02 | Pedal set | Pilot directional-control input | Training exhibit: recognize left/right motion |
| G03 | Flight-control linkage module | Represents transfer of control input | Learning Center: connect abstract same-color puzzle tiles |
| G04 | Engine-control console | General power-related user input | Simulator exhibit: distinguish purpose of controls on clearly fictional UI |
| G05 | Flight instrument panel | Presents speed, altitude, attitude and other information | Avionics Lab: match instrument names to purpose |
| G06 | Radio/navigation unit | Supports communications and navigation | Avionics Lab: fictional map-direction and message recognition |

### Group H — Cabin, finishing & safety / اندرونی حصہ اور حفاظت (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| H01 | Windshield/window set | Clear viewing surfaces | Glass & Polymer Lab: compare transparency samples |
| H02 | Seat set | Supports occupants | Cabin Works: fit a seat silhouette into the cabin illustration |
| H03 | Restraint set | Helps secure occupants | Cabin Works: identify seat belts and safety labels |
| H04 | Aircraft light set | Helps visibility and identification | Circuit Center: match visual purpose cards rather than real wiring |
| H05 | Cabin ventilation module | Represents movement of air in cabin | Cabin Works: general airflow illustration challenge |
| H06 | Hardware and finishing kit | Represents multiple small approved fasteners and protective finishing items | Supply Depot: sort symbolic labels to their purpose (no actual installation parameters) |

Total: **48 modules**. Paired parts count as one game module where specified. Catalog statuses distinguish "knowledge unlocked", "part obtained", "at workshop", "virtual fit complete" so the player never sees a misleading count. Show 0–48 obtained and 0–48 fitted separately. An optional educational glossary can reveal additional real component names without increasing the mandatory count.

## D. Open-world zones, resources and factory learning

All regions in this level are fictional, inspired by broad industrial and mountain environments. No actual supplier or security-sensitive location is used. World map shows travel time, route cost, optional story prerequisites, cargo capacity, suppliers and known mission offers. Locations are streamed cells and all required zones are available offline after installation.

| Region/facility | What the player learns and finds | Abstract educational technology |
|---|---|---|
| Karakoram Workshop & Village | Mission board, study, journal clues, basic storage, assembly, mentor | Materials cards, virtual measuring/recognition, model inspection |
| North Metal Works | Group A, B06 and some hardware | General metal properties, forming/shaping as a visual exhibit, quality comparison |
| Aero Factory and Wind Exhibit | Groups B/C and thrust lessons | General shape, air flow, structural concepts, abstract shape-forming/inspection mini-games |
| Gear & Wheel Works | Group D | Mechanical support, friction, rubber/metal property demonstration |
| Powerplant Museum/Supplier | Group E plus sealed systems units | Energy transformation, thrust and heat-management concepts |
| Circuit Center & Avionics Lab | Groups F/G and H04 | Low-voltage concepts demonstrated with graphical symbols, sensors, instrumentation, electrical energy |
| Glass/Polymer & Cabin Works | Group H | Transparency, flexibility, material properties, comfort/safety |
| Port/Depot and Transit Hub | Authorized supplier pickup, packaging and transport | Manifests, inventory, fictional shipping and budget planning |
| Aviation Learning Center / Training Airfield | Knowledge missions, safe virtual inspection and eventual arcade first flight | Four forces, navigation concepts, virtual civil aviation safety |

Common factory mission flow (fictional game logic):
- Learn the component's name and general job from a mentor or display.
- Find an approved supplier on the journal map, choose a travel method, gather fictional resource tokens or qualify for a sealed game kit, and compare displayed cost/reward.
- Visit the site safely under supervision. Watch a short optional local animated overview of the general material/manufacturing category (shaping, molding, electronics assembly, testing) from the visitor area. No machine settings, process recipes or real construction tolerances are provided.
- Solve an inspection/shape/material/property/logic mini-game. If failed, give feedback/hints, repeat, or take a valid alternative route. Earn a stamped fictional delivery card.
- Order, collect or win the corresponding game module, transport it with a suitable fictional cargo slot, and receive it at the workshop. Do not treat ordinary raw metal or found components as real aviation-grade material. Children themselves are never shown operating hazardous machinery.
- Each module has a small educational animation and knowledge entry. Reuse visuals across groups at Lite quality; no need to reproduce every industrial machine individually.

Resource categories are symbolic: aluminum/metal sample tokens, composite/fabric sample cards, rubber/polymer, clear glazing, electrical/circuit tokens, general workshop supplies, sealed specialist kits and game credits. No actual measurements, chemical recipes, wiring/fastening details, ingredient ratios, tool settings or instructions for making a flightworthy airplane.

## E. Free-choice missions, economy and transportation

### Economy rules
- Use earned in-game **SkyCredits**, not real money, gambling or paid shortcuts. Start with a small mentor grant (illustrative 600 credits, to be balanced). Clear price labels for fares, authorized rentals, vehicle purchase, cargo freight, contract/order fees and optional cosmetic items. Study and service missions may award a part directly or reduce its game cost.
- Proposed sample rewards (playtesting required): lesson/quiz 40–100; approved small delivery 100–180; multi-step research 150–300; science-fair/logic contest 200–350; factory contract 200–400 or one module; mentor grant/loan alternative where necessary. Costs and rewards must be tuned so no essential module requires repetitive grinding or one particular mission.
- Illustrative route choice: a delivery worth 180 credits, bus fare of 20 and cargo charge of 90 leaves 70 net; choosing a grouped shipment or free study award may be better. Show total cost before confirming; no trap choices or irreversible bankruptcy. A free fallback travel method/mentor help is always available when broke.
- Offers are local and deterministic offline; track quest completion and avoid infinite reward duplication. Replay for learning/practice, with repeatable rewards balanced. No forced ads, accounts, online bidding or paid virtual currency. Optional future free updates are manual only.

### Mission types (mix study, action, story and strategy)
| Type | Example | Reward |
|---|---|---|
| Study | Match parts to functions, airflow and energy concepts | Credits, knowledge stamp, supplier discount |
| Community service | Help an adult sort nonhazardous cargo labels, deliver a package with approved transport | Credits or module |
| Logic mystery | Compare harmless witness clues and records about the missing journal page | Story clue, suggested destination |
| Factory challenge | Identify mismatched symbolic quality card | Part collection authorization |
| Transport challenge | Choose time/capacity/cost-efficient route or complete a safe arcade course | Credits or delivery waiver |
| Friendly competition | Timed or untimed science fair, model-plane competition, skill course or nonviolent racing on designated track | Token/credits |
| Trading | Compare authorized vehicle offers, sell owned in-game vehicles/items, choose freight contracts | Budget strategy |
| Recovery side story | An antagonist misplaces or steals a harmless clue; return it with a mentor by solving symbolic evidence puzzles | Reputation and reward |
| Vault challenge | Optional authorized puzzle exhibition with a fictional bank-themed vault set | Contest credits; alternative to other jobs |

### Bank-mystery thrill option — Vault of Patterns
The main adventure is suitable for children. A bank-themed caper/mystery scene can provide tension, suspense, powerful choices and cinematic security imagery while remaining a wholly fictional, authorized **science-fair escape-room contest**. A story may mention a fictitious theft by an antagonist and the heroes' peaceful recovery of a clue with responsible adults, but they do not rob a real bank, threaten people or earn money from theft. The game never teaches or rewards real lock-breaking, security bypass, surveillance avoidance, entry-point exploitation, alarm disabling, escape routes, violent intimidation or carjacking.

- The contest host grants permission; a clearly fake puzzle chamber uses fantastical colored symbols, light paths, riddles and logic sequences, with theatrical alarms and an optional countdown that can be turned off. Win by solving a self-contained abstract puzzle, not by defeating a real lock or realistic security mechanism. Earn a predetermined contest prize equal to a comparable lawful mission.
- The player can choose **Vault of Patterns**, **Delivery Contract**, **Research Scholarship** or **Friendly Engineering Contest**. All are valid routes to the same budget/part progression; the vault is completely optional.
- Mild suspense and mystery are conveyed by rain, distant sound, mysterious notes, a ticking fictional puzzle timer, atmospheric light and story revelations. No jump scares, graphic harm, real-world robbery plans, realistic bank layouts or instructions to evade authorities.

### Vehicles and journeys
- Start on foot at workshop/village. Later use bus, freight pickup, rented/owned car, rail/coach and authorized cargo vehicle; long-distance journeys use a compact animated map transition. Adult NPCs handle road transport in the child story. The player may control safe fictional arcade driving on a supervised closed course or vehicle mini-game; no real-world driving training or driving without permission.
- Buy, rent, borrow with authorization, return and trade owned vehicles; transport cargo based on slots and cost. If a story has a vehicle theft or chase, represent the incident through noninstructional cutscenes and a stylized nonviolent recovery/observation puzzle with adults. No stealing vehicles, realistic theft mechanics, attack, police evasion, or reward for harm.
- Provide free route/mentor help so a player without credits cannot be stranded. Route selection considers destination, affordability, cargo and mission access; travel challenges never hide ways to resume core story.
- On Lite, map travel between cells, fewer decorative vehicles, simpler traffic and low-detail background props; preserve identical missions and choices. On High/Ultra, optional richer traffic/background movement and scenery.

## F. Virtual workshop assembly and educational progression

1. Journal modules start available from the outset, then researched, ordered, collected, delivered, fitted and virtually checked. Duplicate items are prevented by ID; any lost/damaged fictional load can be recovered through a free retry or mentor support. Show both **collected / 48** and **fitted / 48**.
2. At the workshop, select a collected module card, inspect a rotatable stylized 3D representation and learn its general purpose. The virtual model highlights a broad color-coded semantic destination (aircraft body, wing, tail, ground system, propulsion, cockpit, etc.).
3. Use swipe/rotate/select to match the symbol and silhouette in a deliberately simplified, non-engineering game slot. The correct virtual answer snaps into a harmless animation showing broad exterior conceptual location. Incorrect choices receive explanation and retry. Do not show actual manufacturing diagrams, exact connection geometry, joint layout, real equipment settings, measurements, torque, fastening sequences, fuel/electrical routing or steps sufficient for construction outside the game.
4. Show high-quality before/after exterior preview; on Lite use reduced meshes, texture variants and a lightweight static preview when not actively inspecting. One educational model at a time; stream unloaded modules from local install. Mark a module complete only after the puzzle feedback is presented.
5. A fictional mentor-approved virtual checklist confirms all 48 game modules, completed lessons and abstract quality checks. It is an in-game achievement, never real-world airworthiness certification. Unlock the safe virtual training-airfield chapter and arcade first-flight challenge under mentor guidance.
6. Player choices affect optional route, cost, credits, clues, reputation and quiz difficulty, not real part correctness or access to essential story. Provide structured data design for each mission and module (ID, title, region, prerequisites, allowed routes, hint, reward, costs, save status, education card, Lite asset variant); no code during planning.

## G. Level 01 milestone map and design-status register

| Milestone | Content | Status |
|---|---|---|
| L01-00 | Opening, main menu, story and first educational puzzle | Scene 01 poster and detailed design drafted; no implementation |
| L01-01 | Map, journal, economy, first supplier and transport | Design specified in campaign 2.0, implementation pending|
| L01-02 | Body modules A01–A06 (6/48) | Design specified in campaign 2.0, implementation pending |
| L01-03 | Wing modules B01–B06 (12/48) | Design specified in campaign 2.0, implementation pending |
| L01-04 | Tail/control modules C01–C06 (18/48) | Design specified in campaign 2.0, implementation pending |
| L01-05 | Landing gear D01–D06 (24/48) | Design specified in campaign 2.0, implementation pending |
| L01-06 | Powerplant E01–E06 (30/48) | Design specified in campaign 2.0, implementation pending |
| L01-07 | Fuel/electrical F01–F06 (36/48) | Design specified in campaign 2.0, implementation pending |
| L01-08 | Flight control/instrument G01–G06 (42/48) | Design specified in campaign 2.0, implementation pending |
| L01-09 | Cabin/safety H01–H06 (48/48) | Design specified in campaign 2.0, implementation pending |
| L01-10 | Virtual assembly, inspection and final tutorial flight | Design specified in campaign 2.0, implementation pending |

This table is a proposed progression, not a rigid real aircraft assembly order. Some areas and modules can be collected in another valid order, missions can branch, and required educational dependencies must remain comprehensible. **There are zero completed playable levels and zero implemented scenes.** See the campaign below for the current design register and detailed missions.

## H. New blueprint quality and offline acceptance
For every factory, supplier, mission, route and puzzle, specify its expected learner outcome, optional hint, safe failure/retry, cost and alternative, local assets, Lite representation and save checkpoint. All mandatory content and alternatives are part of the initially installed offline game. Preserve user-visible total collected/fitted counts and credit ledger across region changes and app restart. Verify actual first-level download/installed size and real-device memory before any marketing promise; concept posters are documentation only. No source code, builds, implementation or actual playable content in this phase.

## I. Research references (official educational/general sources, reviewed 2026-12-31)

1. [NASA — Airplane Parts and Function](https://www.nasa.gov/aeronautics/aeronautics-stem/bga/airplane-parts-and-function/) — general aircraft parts and control surfaces.
2. [NASA — Parts of an Airplane, Grades K–4](https://www.nasa.gov/wp-content/uploads/2023/06/parts-of-an-airplane-k-4.pdf) — child-appropriate part recognition and learning.
3. [FAA — Pilot’s Handbook of Aeronautical Knowledge, aircraft construction overview](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-3-aircraft-construction) — major aircraft structural categories.
4. [FAA — Flight Controls](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-6-flight-controls) — general control-system terminology.
5. [FAA — Aircraft Systems](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-7-aircraft-systems) — general system terminology.
6. [FAA — Flight Instruments](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-8-flight-instruments) — general instrument categories.
7. [FAA — Amateur-Built Aircraft Airworthiness Certification](https://www.faa.gov/aircraft/gen_av/ultralights/amateur_built/aw) — explains why real aircraft require formal approval and inspection; cited for distinction from in-game virtual checks.

These links are for the design team's factual grounding, not a real-world construction or flight tutorial to be embedded in children's gameplay. All in-game mission economics, counts and sequences are fictional design proposals.


<a name="campaign"></a>

![SKYCRAFT • وادی، کردار، جہاز اور پہلی پرواز](Designs/Posters/03-First-Flight-Atlas.png)

[اصل تصویری نقشہ اور کردار](Designs/Posters/03-First-Flight-Atlas.png) · PNG SHA-256 `c5ba97c5f58f82b1ee2af09c56b743189ab80759682a7ede46109422a73080ac`

# SKYCRAFT • مکمل مہم اور ڈیزائن 2.0

**منصوبے کی حد** — پہلی آف لائن ریلیز کی مکمل کہانی ایک چھوٹے سول جہاز کی پہلی پرواز تک ہے۔ آزاد سفر پہلے دن سے دستیاب ہے۔ بعد کے لیے تین اضافی مہمات کی تجویز ہے۔ ذیل کے نام، قیمتیں، نتائج اور وقت ڈیزائن کے فیصلے ہیں۔ صارف کی منظوری، قابلِ کھیل نمونہ اور فون پر جانچ ابھی باقی ہیں۔ جہاں پرانے خاکے میں مختلف اعداد ہوں وہاں یہ جدول استعمال ہو گا۔

## 01–02 | کردار اور کہانی

پہلی پہیلی کے بعد ایان پرانی ڈائری روشنی کے سامنے کرتا ہے۔ غائب صفحے کے نیچے والے کاغذ پر ایک پر، تین نقطے اور نیلے صندوق کا دبا ہوا نشان نظر آتا ہے۔ اسی وقت ڈاکیا ایک لفافہ دے جاتا ہے جس پر وہی تین نقطے ہیں۔ زارا کا سوال پوری کہانی کی بنیاد ہے۔ «اگر صفحہ چوری ہوا تھا تو کوئی ہمیں اس تک پہنچنے کا راستہ کیوں بھیجے گا؟»

| کردار | سامنے، پہلو اور پشت سے پہچان | حرکت، آواز اور کھیل میں کردار |
|---|---|---|
| ایان | بکھرے گہرے بال، گرم رنگ کی جیکٹ، پٹے پر گول بیج، پشت پر بیگ | سوچتے وقت بیج چھوتا ہے۔ چیز گھما کر دیکھتا ہے۔ جلد نتیجہ نکالنے کی عادت آخری منظر میں بدلتی ہے۔ |
| زارا | فیروزی جیکٹ، پہلو میں تھیلا، پشت پر ترچھا پٹا | ڈائری کھولتی ہے، ثبوت کا فرق بتاتی ہے۔ اس کا پورٹریٹ دبانے سے اشارہ ملتا ہے۔ |
| استاد رحیم | روایتی ٹوپی، چاندی جیسی داڑھی، اون کی واسکٹ، پشت پر کڑھائی | ہتھیلی سے راستہ دکھاتے ہیں۔ نرم آواز، سفر اور واپسی میں مدد۔ |
| مہر، سپلائر | زرد اسکارف، کندھے پر رجسٹر، پیچھے گول ڈاک نشان | مہر لگانے سے پہلے دو رسیدیں دکھاتی ہیں۔ سامان اور کرایوں کی ذمہ دار۔ |
| بلال، مکینک | نیلی وردی، گول چشمہ، پشت پر پہیے کی کڑھائی | کھلونا پہیہ گھما کر سوال کرتے ہیں۔ غلطی پر دوسرا نمونہ دیتے ہیں۔ |
| ڈاکٹر حنا، ماہر | سفید کوٹ، سبز قلم، پیچھے پروں کا بیج | نمونوں کا فرق دکھاتی ہیں۔ آخری معائنے میں بچوں سے وجہ پوچھتی ہیں۔ |
| سمیر، مقابل ٹیم کا بچہ | سرخ ٹوپی، نیلی ڈائری، پشت پر پتنگ کا نشان | شروع میں نظریں چراتا ہے۔ آخر میں اپنی غلطی تسلیم کرکے ثبوت ملانے میں ساتھ دیتا ہے۔ |

ہر کردار کے لیے سامنے، دائیں، پشت اور تین چوتھائی زاویے، خوشی، حیرت، شک، سوچ اور اطمینان کے تاثرات درکار ہیں۔ گفتگو میں ایک وقت میں ایک بولنے والا، دوسرے کا ردعمل اور واضح اردو سب ٹائٹل ہو۔ ایک ہی لباس اور چہرے کی شناخت تمام علاقوں میں برقرار رہے۔ پوسٹر رنگ اور انداز کا حوالہ ہے۔ حتمی ماڈل شیٹس پروڈکشن میں بنیں گی۔

## 03–05 | دنیا، مقامی نقشہ اور سفر

### مہم کا نقشہ

```mermaid
flowchart TD
 W["قراقرم ورکشاپ"] --- V["گاؤں • مہر"]
 V --- M["شمالی دھات گھر A"]
 M --- B["ہوا کی نمائش B C"]
 M --- D["پہیوں کی فیکٹری D"]
 B --- P["ساحلی بندرگاہ"]
 D --- P
 P --- E["توانائی میوزیم E"]
 P --- F["سرکٹ لیب F G"]
 P --- H["کیبن ورکس H"]
 W --- T["تربیتی میدان"]
 P --- W
```

### گاؤں میں پیدل راستے

```mermaid
flowchart LR
 Home["گھر • محفوظ مقام"] --- Yard["صحن • آغاز"]
 Yard --- Desk["میز • ڈائری"]
 Desk --- Bench["ورچوئل بینچ"]
 Bench --- Rack["سامان کا ریک"]
 Yard --- Square["چوک • بس"]
 Square --- Shop["مہر کا کاؤنٹر"]
 Square --- School["سائنس میلہ"]
 Shop --- Store["گودام • رسید"]
 Store --- Rack
```

راستے دونوں طرف کھلے ہیں۔ ایک ہی علاقے میں آزاد پیدل تلاش ہوگی۔ دور کے سفر پر کھلاڑی منزل، وقت، کرایہ اور سامان کی جگہ دیکھ کر تصدیق کرے گا۔ سطحیں مقامی فائلوں سے باری باری کھلیں گی۔ پہاڑی اور ساحلی خطے خیالی ہیں۔ نقشے پر ہر مقام پر آزاد سفر اور اختیاری کام الگ دکھائیں۔ قابلِ رسائی فہرست نقشے کا متبادل ہے۔

| سواری | فی سفر کریڈٹ | صندوق | فیصلہ |
|---|---:|---:|---|
| پیدل یا استاد کی شٹل | 0 | 1 | ہر منزل کے لیے مفت، مختصر منظر چھوڑ سکتے ہیں |
| بس | 20 | 2 | چوک سے علاقائی اسٹاپ |
| ریل | 40 | 4 | پہاڑ سے ساحل تک |
| کرائے کی پک اپ | 70 | 6 | ایک سفر، منزل پر خود واپس |
| اپنی وین | 480 خرید، 240 فروخت | 6 | ہر سفر مفت، فروخت سے پہلے سامان ریک پر منتقل |
| مال برداری | 15 فی صندوق | 6 | کھلاڑی وہیں رہتا ہے، سامان گھر پہنچتا ہے |

سڑک پر بڑا کردار ڈرائیور ہے۔ بند ٹریک کے اختیاری کھیل میں کھلاڑی بائیں یا دائیں موڑتا ہے، رفتار خود سنبھلتی ہے۔ تین ڈاک نشان ترتیب سے لینے پر 100 کریڈٹ۔ نشان چھوڑنے پر اسی موڑ سے دوبارہ شروع کریں۔ کسی گاڑی کا مالک ہونا لازم نہیں۔

## 06 | پہلا معاہدہ • The First Contract

یہ مثال نئے پروفائل کے لیے ہے۔ سابقہ کھلاڑی کی اصل گنتی برقرار رکھیں۔

| منظر | منظرنامہ اور مکالمہ | کھلاڑی کا فیصلہ اور محفوظ نتیجہ |
|---|---|---|
| 01A | میز پر لفافہ۔ رحیم کہتے ہیں «یہ چھ سو کریڈٹ تم دونوں کے ہیں۔ پہلے دیکھو سفر کے بعد کتنے بچیں گے۔» | لفافہ کھولیں۔ ایک مرتبہ 600 ملیں۔ نئے پروفائل کے جرنل میں 0/48 اور پہلا نشان ظاہر ہو۔ |
| 01B | زارا کہتی ہے «وہی نشان مہر کی دکان پر بھی ہے۔ چلو پہلے ان سے پوچھیں۔» | چوک سے پیدل جائیں یا نقشے کی فہرست کھولیں۔ زارا کا نشان دوبارہ راستہ دکھائے۔ |
| 01C | مہر کہتی ہیں «ایک ہی صندوق پر دو رسیدیں ہیں، صرف رنگ سے فیصلہ مت کرنا۔» | نیلا، پر، تین نقطے منتخب کریں۔ دوسری نیلی رسید پر دو نقطے ہیں۔ درست جوڑی سے شمالی دھات گھر کا سراغ ملے۔ |
| 01D | بورڈ پر چار راستے۔ ایان پوچھتا ہے «اگر ہم کرایہ بچائیں تو کیا دو صندوق ساتھ لا سکتے ہیں؟» | ایک پیشکش کا انتخاب یا مفت شٹل کا استعمال۔ پیشکش بدلنے سے پہلے رقم نہیں کٹے گی۔ |
| 01E | دھات گھر میں حنا ایک کھلونا ڈھانچہ اور آرائشی پٹی دکھاتی ہیں۔ | سہارا دینے والا ڈھانچہ چنیں، A01 حاصل کریں۔ واپس ریک پر جمع کریں۔ 1/48 حاصل، 0/48 نصب۔ |
| 01F | شفاف ماڈل پر ڈھانچے کا سایہ۔ زارا کہتی ہے «اب اس کے اندر چھپا نشان دیکھو!» | باڈی کی جگہ ملائیں۔ 1/48 نصب، باقی کارڈ دکھائیں اور نیلے صندوق کی تصویر محفوظ کریں۔ |

**چار آزاد راستے** — مطالعے میں پر، پہیے اور پروپیلر کے کام ملانے پر 80۔ ترسیل میں ایک اور دو صندوق والی دو رسیدیں چار جگہ والی ریل میں بھیجنے پر 160۔ سائنس میلے میں دو یکساں عکس چننے پر 200۔ فرضی والٹ مقابلے میں دائرہ، مثلث، مثلث، دائرہ، مثلث کے بعد مثلث رکھنے پر 200۔ ہر مقابلے کے بعد اگلا اختیاری چیلنج مشکل ہو۔ پہلی ادائیگی فی مشن صرف ایک بار ہو۔ والٹ یا کسی بھی مقابلے کو چھوڑ کر پوری مہم مکمل ہو سکتی ہے۔

**عقل کی آزمائش** — Explorer میں دو انتخاب اور مثال، Engineer میں تین اور ایک غیر متعلق اشارہ، Expert میں چار اور دو شرائط۔ پہلی غلطی پر فرق نمایاں کریں، دوسری پر ایک غلط انتخاب ہٹائیں، تیسری پر زارا وجہ سمجھا کر مشترکہ حل کروائے۔ وقت بند کرنا، دوبارہ سننا اور مشکل تبدیل کرنا مفت ہے۔ اعتماد کا ایک ستارہ ہر علاقے میں ایک اختیاری خدمت پر ملے گا۔ تین ستاروں پر نیلے رنگ کا جہاز اور چھ پر یادگاری اسکارف کھلے گا۔

## 07–10 | آٹھ علاقوں کے معاہدے، مواد اور نتائج

ہر قطار میں پہلے سے درج چھ شناختی نمبروں کا استعمال ہو۔ مقامی شاخ میں متعلقہ نمونوں کا کاؤنٹر موجود ہوگا۔ مثلاً D06 کے لیے پولیمر کا نمونہ پہیوں کے مرکز میں ملے گا۔ دوسرے علاقے میں سفر کے بغیر بھی یہ کاؤنٹر کھلا رہے گا۔ ہر گروپ میں چھ کارڈ اپنی مرضی کی ترتیب میں حاصل ہوں گے بشمول A01۔ ہر درست کارڈ پر ایک صندوق ملے گا۔ چھ کے چھ ریک تک پہنچتے ہی گروپ مکمل ہوگا۔ نصب کرنا ساتھ ساتھ یا آخر میں ممکن ہے۔

| معاہدہ | دستیابی، کردار اور منظر | جمع کرنے کے لیے مواد اور مشاہدہ | چھ صندوق ملنے پر کہانی کا نتیجہ |
|---|---|---|---|
| A • کاغذ پر سایہ | حنا، شمالی دھات گھر | دھات اور مرکب مادے کے کارڈ، شیٹ کو شکل دینے کی خاموش نمائش | رسید کے نیچے سمیر کا نام، ہوا اور پہیوں کے راستوں کی تجویز |
| B • آئینے کا پر | زارا، ہوا گھر | ہلکی شیٹ اور ریشے کے نمونے، سانچے اور معائنے کی جھلک | آدھا پتنگ نشان اور C کا اشارہ |
| C • ہوا کا خط | رحیم، ہوا گھر کی بالکونی | کپڑے کی پٹی، ہوا کے تیر، ماڈل کی حرکت | بندرگاہ کے ریکارڈ میں صندوق کی تصویر |
| D • گم شدہ پہیہ | بلال، پہیہ گھر | ربڑ اور دھات، سانچے سے بنے کھلونا پہیوں کی نمائش | مہر کی دوسری رسید، بندرگاہ تک متبادل راستہ |
| E • خاموش انجن | بندرگاہ سے میوزیم | بند ماڈل، توانائی اور حرارت کے کارڈ، معائنہ | بارش کی ریکارڈنگ میں سمیر کی آواز «کاغذ بچاؤ!» |
| F • بجھتی روشنی | حنا، سرکٹ مرکز | علامتی توانائی ٹوکن، سینسر کی نمائش | پرانی تصویر روشن، صندوق پر پتنگ کا نشان، G کا سراغ |
| G • غلط سمت | زارا، آلات کی لیب | سمت، پیغام اور ڈسپلے کارڈ، ورچوئل آلات | تصویر کا نمبر ۳ اور گودام کی رسید ایک ہی خانے سے ملتے ہیں |
| H • نیلا صندوق | مہر، کیبن ورکس | شفاف نمونے، کپڑا، ہوا کی جالی، مولڈنگ اور بصری جانچ | نیلے صندوق کی امانت رسید، تمام گروپ مکمل ہونے پر آخری ملاقات |

مواد کی ہر جوڑی نمائش کے دو نشان زدہ مقامات سے مفت ملے۔ راوی عمومی خاصیت بتائے۔ درست نمونہ متعلقہ کارڈ پر رکھیں، مختصر نمائش دیکھیں یا چھوڑیں، پھر ذیل کی پہیلی حل کریں۔ نمونوں کا دوبارہ استعمال مفت ہے۔ کوئی لازمی پرزہ صرف خریدنے سے مکمل نہیں ہوگا۔ کھلاڑی آرڈر کی فیس 30 دے یا اسی کاؤنٹر پر متعلقہ مادہ دوبارہ پہچان کر مفت تعلیمی واؤچر لے۔ تعارفی A01 مفت ہے۔ ہر گروپ پر 200 ایک بار۔ واؤچر نقد رقم میں تبدیل نہیں ہوتا۔

### پہیلیوں کی جواب نامہ شیٹ

پچھلے کیٹلاگ میں ہر نمبر کا نام، مقصد اور مقام دیا گیا ہے۔ ذیل میں اسی ترتیب سے درست جواب یا اسکرین پر کامیابی کی قابلِ جانچ شرط ہے۔ حروف اور علامتیں آواز میں بھی بیان ہوں۔

| گروپ | 01 | 02 | 03 | 04 | 05 | 06 |
|---|---|---|---|---|---|---|
| A | سہارا، آرائش نہیں | گول خاکے پر گول سیکشن | لمبا، چھوٹا، لمبا کے بعد چھوٹا | دیے گئے کارڈ پر یکساں حجم میں فولاد کے مقابلے میں ہلکی ایلومینیم مثال | ۳،۲،۱ کو دو برابر خانوں میں ۳ اور ۲+۱ | مستطیل دروازے پر ہم شکل فریم |
| B | پائلٹ کے رخ سے بایاں | بائیں کی عکس نما دائیں شکل | لمبا بنیادی سہارا | چھوٹی سے بڑی تین شکلیں | دکھائی گئی مثال کے برابر ہموار کارڈ | ترچھے سہارے کا نشان |
| C | دم کی افقی سطح | ناک اوپر نیچے کی حرکت | کھڑی دم | ناک دائیں مڑنے کا تیر | دونوں طرف جھکاؤ والی حرکت | بدلی ہوئی ہوا کی تصویر کو اسی حالت سے ملائیں |
| D | زمینی سہارا | اگلے حصے کا خاکہ | یکساں بڑے پہیوں کی جوڑی | ایک اگلا پہیہ، ایک دائرے کی رسید | کھردری سطح پر کھلونا پہلے رکا | لچکدار گرفت والا ربڑ کارڈ |
| E | توانائی سے گھومنے کی حرکت | کھلونا آگے، ہوا پیچھے | انجن کے سہارے کا نشان | بیرونی غلاف | دونوں تصویروں میں حرارت باہر جانے والا تیر | اندر آتی ہوا اور باہر جاتی گیس کے الگ نشان |
| F | ذخیرے کا نشان | ذخیرے سے استعمال تک حرکت | چنگاری والا تعلیمی کارڈ | بیٹری | ۵ میں ۲ خرچ اور ۱ واپس، جواب ۴ | ستارہ بہ ستارہ، چاند بہ چاند |
| G | جھکاؤ کی حرکت اور کنٹرول کی تصویر | بائیں اشارے کا بایاں عکس | یکساں نقش کے تین جوڑے | طاقت کی تبدیلی کا کارڈ | بلندی کا آلہ اور بلندی | شمال اوپر ہو تو مشرق دائیں |
| H | واضح منظر والا شفاف نمونہ | نشست کی ہم شکل جگہ | پٹے کا حفاظتی نشان | روشنی اور نظر آنے کا نشان | تازہ ہوا کا تیر | باقی علامتی سامان کو چھوٹے لوازمات کے خانے میں رکھیں |

**حساب کی جانچ** — 600 سے آغاز، مفت سفر، 47 واؤچر اور آٹھ انعامات کے بعد 2,200 بچیں گے۔ تمام 47 فیسیں دینے اور مفت سفر کی صورت میں 790 بچیں گے۔ ایک گروپ کے آخر میں سب سے زیادہ 180 فیس دینے سے پہلے بھی مفت متبادل دستیاب ہے۔ اختیاری خریداری سے پہلے رقم، باقی رقم اور سامان کی جگہ دکھائیں۔ خرچ کی تصدیق، رسید اور ریک کا ریکارڈ ایک ہی مرتبہ محفوظ ہوں۔

### آخری معمہ • بارش والی رات

کہانی میں آٹھوں مہریں ملنے اور آخری ملاقات منتخب کرنے پر بندرگاہ پر بادل گرجتے ہیں۔ تین صندوق نظر آتے ہیں۔ پہلے پر پرندے کا نشان اور تین نقطے، دوسرے پر جہاز کا پر اور دو نقطے، تیسرے پر جہاز کا پر اور تین نقطے ہیں۔ ترتیب ہر بار بدل سکتی ہے۔ بچہ ڈائری کا عکس رسید پر چڑھاتا ہے۔ دونوں نشان ملنے پر مہر امانت کھولتی ہیں۔ سمیر کا سرخ ٹوپی والا سایہ نمودار ہوتا ہے۔

> ایان — «تمہارا نام رسید پر تھا۔ میں سمجھا تم نے صفحہ چرایا ہے۔»  
> سمیر — «چھت ٹپک رہی تھی۔ میں نے بھیگا صفحہ سوکھنے کے لیے رکھا تھا۔ میلے کا صندوق اسی دن ساحل چلا گیا۔ مجھے پہلے ہی بتا دینا چاہیے تھا۔»  
> زارا — «تو لفافہ تم نے بھیجا تھا؟»  
> سمیر — «ہاں۔ میرے پاس صرف رسید کی نقل تھی۔»  
> رحیم — «اب ذرا کاغذ پلٹ کر دیکھو۔»

صفحے کی پشت پر پرانی وادی اور تین سنہری دائروں کی تصویر ہے۔ سامنے «ہماری پہلی پرواز» کے نیچے پوری ٹیم کے دستخطوں کی خالی جگہ ہے۔ کھلاڑی سمیر کو پہلے دستخط کی دعوت دے یا پہلے خود کرے۔ دونوں صورتوں میں پوری ٹیم شامل ہو۔ کوئی اصلی نام درج نہ کروایا جائے۔ ڈائری مستقل بحال ہو اور مفت واپسی کھلے۔

## 11–14 | ورکشاپ، معائنہ اور پہلی پرواز

### موبائل اسکرینوں کی ترتیب

```text
┌──── WORKSHOP ───────────────────────────────────┐
│ Journal  31/48     Fitted  24/48      Pause   │
│ A B C D E F G H   │ Rotating model  │ Purpose │
│ Outstanding only  │ Outline + icon  │ Listen  │
│ Return to rack    │ Match           │ Hint    │
└─────────────────────────────────────────────────┘
┌──── INSPECTION ─────────────────────────────────┐
│ Inventory    48/48  │ Missing IDs → journal   │
│ Fitted       47/48  │ H05 → focus model      │
│ Journal       ✓     │ Review recovered page   │
│ Lessons       8/8   │ Return to workshop      │
└─────────────────────────────────────────────────┘
┌──── VALLEY FLIGHT ──────────────────────────────┐
│ Gate 2/3          Next ◇          Camera  II  │
│             sky / horizon / valley            │
│   steer          trainer silhouette   assist  │
└─────────────────────────────────────────────────┘
```

**ورکشاپ** — ایک وقت میں ایک ماڈل۔ ریک سے منتخب کریں، انگلی سے گھمائیں یا دو تیر استعمال کریں، بڑا نشان چنیں۔ غلط حصے پر زارا اس کا کام بتائے گی۔ درست انتخاب پر مختصر حرکت اور پہلے اور بعد کی شکل دکھائیں۔ ایک نمبر دوبارہ گنتی میں شامل نہ ہو۔ ہر چھ مکمل نصب حصوں کے متعلقہ گروپ پر ایک سوال کی مختصر دہرائی ہو۔ جواب نامے سے اسی گروپ کا 01 کارڈ استعمال کریں۔ مشترکہ حل بھی کامیابی ہے۔

**معائنہ** — 48 موصول، 48 نصب، آٹھ دہرائیاں اور ڈائری کی بحالی ضروری ہیں۔ ہر نامکمل قطار براہ راست متعلقہ کام تک لے جائے۔ آخری سوال میں ڈائری کا جھوٹا لیبل «پہیے ہوا میں لفٹ بناتے ہیں» درست کرکے پر منتخب کریں۔ رحیم کے ورچوئل بیج کے بعد تربیتی میدان کھلے۔ یہ کھیل کے اندر تعلیمی نتیجہ ہے۔

**پرواز** — صبح ہینگر کھلے۔ کھلاڑی آغاز دبائے، مختصر خودکار روانگی کے بعد پیچھے والا کیمرہ متحرک ہو۔ بائیں پیڈ سے افقی اور عمودی سمت، دائیں مدد اور کیمرہ۔ سادہ موڈ میں بلندی خود برقرار رہے۔ ماہر موڈ میں دونوں محور اور اختیاری وقت کا تمغہ ہو۔ اندرونی کیمرہ پورا منظر بند نہ کرے۔ رفتار کھیل خود سنبھالے۔ تین دائرے ترتیب سے پل، جھیل اور ورکشاپ کے اوپر ہیں۔ پہلا موڑ، دوسرا منظر پہچان اور تیسرا دونوں آزمائے۔ دائرہ چھوٹ جائے تو واپس جانے کا روشن نشان، دو بار کے بعد رہنمائی اور ہر وقت آخری دائرے سے بحالی۔ تیسرا عبور ہوتے ہی خودکار واپسی اور ٹیم کا استقبال۔

**اختتام** — ڈائری کی پرانی تصویر اور آج کے منظر کو ایک دوسرے پر رکھیں۔ ایان کہتا ہے «اس صفحے پر تو جگہ اب بھی بچی ہے!» زارا اگلے صفحے پر جزیرہ بناتی ہے۔ ایک مرتبہ 300 کریڈٹ، پہلی پرواز کا بیج اور اپنے تیار جہاز میں آزاد پرواز۔ نتیجہ اسکرین پر 48 پرزے، 8 سبق، منتخب سفر اور اشارے سے سیکھا آخری تصور۔ دوبارہ پرواز، آزاد دنیا یا کریڈٹس۔ اختتام چھوڑنے پر انعام محفوظ رہے۔

## 15 | ماحول اور آواز

| مقام | روشنی اور حرکت | آواز اور نظر آنے والا متبادل |
|---|---|---|
| گاؤں | صبح کی سنہری روشنی، ہلتا جھنڈا | پرندے، ڈاک کی گھنٹی، لفافے کا نشان |
| فیکٹری | روشن وزیٹر گیلری، ماڈل الگ روشن | مدھم مشین، معائنے پر مختصر ٹک، درست نشان |
| ساحل | شام، ہلکی بارش، دور سایہ | بوندیں، صندوق کی کھڑکھڑاہٹ، سمت کا آئیکن |
| ہینگر | نیلی رات سے گرم صبح | دروازے کی آواز، تیاری کی روشن پٹی |
| وادی | صاف آسمان، دور برف | ہوا، ہر دائرے کا الگ نرم اشارہ اور نمبر |

موسم کہانی سے بدلے، موبائل گھڑی سے نہیں۔ بارش کم کرنے پر سراغ باقی رہے۔ گفتگو کے دوران پس منظر ہلکا ہو۔ موسیقی، ماحول، مکالمے اور انٹرفیس کی آواز الگ بند ہوں۔ صرف اصل یا مناسب لائسنس والی آڈیو استعمال ہو۔ اچانک تیز آواز، تیزی سے چمکتی روشنی اور لازمی ہیڈفون سے پرہیز کریں۔

## 16 | اینڈرائیڈ، سیو اور رسائی

- پہلی بار اردو اور English کا انتخاب، پھر آزاد سفر، کہانی، جاری رکھیں اور ترتیبات۔ دائیں سے بائیں اردو ترتیب میں متن اور بٹن بدلیں، جغرافیائی سمت، جہاز کا رخ اور نمبر برقرار رہیں۔ بڑے حروف، بلند تضاد، رنگ کے ساتھ شکل، بائیں ہاتھ کا موڈ، کم حرکت، بغیر وقت اور کیمرے کی حساسیت دیں۔
- پیدل حرکت میں بایاں پیڈ، دائیں خالی حصے سے کیمرہ، قریب پہنچنے پر ایک واضح فعل۔ ایک ہاتھ کے موڈ میں منزل دبانے سے خود چلنا۔ نقشہ، جرنل، سامان، مدد، توقف اور واپسی ہر فعال علاقے سے میسر ہوں۔ فون کا بیک پہلے اوپر والی کھڑکی بند کرے۔
- تین مقامی پروفائل، ہر ایک کی موجودہ اور پچھلی درست محفوظ حالت۔ پروفائل صرف کارٹون نشان سے منتخب ہوں۔ نئی گیم بھرے خانے کو دوسری تصدیق کے بغیر نہ مٹائے۔ محفوظ حالت میں ورژن، علاقہ، آخری محفوظ مقام، منتخب کہانی، رسیدیں، ہر ID کی حالت، استعمال شدہ انعام، کرنسی، گاڑی، سبق، اشارے، گفتگو اور آخری دائرہ شامل ہیں۔
- سفر کا خرچ، صندوق کی منتقلی اور انعام الگ الگ دوبارہ وصول نہ ہوں۔ مکمل تبدیلی محفوظ ہو تبھی کامیابی دکھائیں۔ بندش کے بعد آخری درست حالت کھلے۔ فائل خراب ہو تو پہلے نقل سے بحال کریں۔ کم جگہ پر واضح پیغام، دوبارہ کوشش اور پرانی محفوظ حالت برقرار رہے۔ نئی اپ ڈیٹ کی منتقلی سے پہلے پرانی نقل رکھیں۔
- پہلی تنصیب کے بعد ہوائی جہاز موڈ میں پہلی اسکرین سے اختتام تک ہر راستہ چلے۔ سرور، اکاؤنٹ، لوکیشن، مائیک، چیٹ، اشتہار، حقیقی ادائیگی اور لازمی آن لائن وقت کی ضرورت نہیں۔ اختیاری مفت مواد والدین کے حصے سے دستی طور پر آئے۔ ناکام اپ ڈیٹ موجودہ مہم پر اثر نہ ڈالے۔
- سیکشن 5 اور 5A کے بجٹ نافذ رہیں۔ 250 MB کے مکمل کمپریسڈ Lite ہدف کی مجوزہ تقسیم میں بنیادی نظام 55، علاقائی مناظر 65، کردار اور جہاز 45، آواز 35، مینو اور زبان 15، پہیلیاں 10 اور محفوظ گنجائش 25 MB ہے۔ ابتدائی پیکیج اس مجموعے میں شامل ہے۔ پوسٹرز اور دستاویزات گیم میں شامل نہ ہوں۔ ایک وقت میں ایک فعال علاقہ، مشترکہ مواد اور پہلے سے تیار روشنی۔ 1 GB ہدف کی تصدیق حقیقی ڈیوائس ٹیسٹ سے ہوگی۔
- فون گرم ہونے یا میموری کم ہونے پر پہلے دور کی سجاوٹ، عکس، ٹریفک اور اضافی آواز کم ہوں۔ اگلے مرحلے میں اندرونی ریزولوشن اور منظر کی حد کم ہوں۔ متن، سوال، سراغ، ضروری کردار، محفوظ حالت اور ٹچ درست رہیں۔ بہتر کارکردگی کچھ دیر قائم رہنے پر ایک وقت میں ایک تبدیلی واپس ہو۔

## 17 | پہلی پرواز کے بعد

پہلی مکمل کہانی میں اختتام موجود ہے۔ اضافی مہمات کا مجوزہ آرڈر نیچے ہے۔ ہر مہم کے اپنے الگ تمغے ہیں۔ پہلے جہاز کے 48 کارڈ دوبارہ جمع نہیں کرنے ہوں گے۔ یہ توسیعات پہلی ریلیز کی لازمی جگہ میں شمار نہیں ہوتیں۔

| مہم | سفر اور مسئلہ | کھیل کے تین مرحلے | نتیجہ |
|---|---|---|---|
| 02 • جزیرے کی ڈاک | ساحل، چھوٹا جزیرہ، جھیل۔ دو بستیوں کی ڈاک بدل گئی۔ | ڈاک کی تصویریں ملائیں، چار خانوں میں ۱+۳ اور ۲+۲ کی دو کھیپیں بنائیں، خیالی سمندری جہاز سے دو منزلیں تلاش کریں۔ | ڈاک کا نقشہ بحال، جھیل میں آزاد پرواز اور ڈاک بیج |
| 03 • خاموش بادل | جھیل، جنگل، اونچی وادی۔ موسم نمائش کا آخری خاکہ گم ہے۔ | تین تصویروں کو سایوں سے ترتیب دیں، ماڈل گلائیڈر کے دو نمونے مقابل کریں، مدد کے ساتھ پانچ روشن حلقوں پر تصویریں لیں۔ | تصویری نمائش مکمل، گلائیڈر اور فوٹو موڈ |
| 04 • فضائی میلہ | وادی، بندرگاہ، مشترکہ میدان۔ تین ٹیموں کے بورڈ بدل گئے۔ | تینوں پرانی مہریں ملائیں، بجٹ ۱۰۰ میں ۴۰ اور ۶۰ کے اسٹال لیں، تینوں جہازوں کے مجازی مظاہرے مکمل کریں۔ | مشترکہ پرواز کی تصویر، ٹیم کے نام، کہانی کا آخری البم اور آزاد کھیل |

ہر منزل پر خودکار محفوظ مقام اور مفت واپسی ہو۔ وصولی، انتخاب، اشارہ اور رسائی کی وہی پالیسی رہے۔ مہم کے بغیر بھی پچھلی پوری گیم چلے۔

## 18 | شناخت، اسٹور اور تکمیل کی جانچ

**آئیکن کا خاکہ** — گہرا نیلا پس منظر، گرم سنہری پر اور درمیان میں سفید جہاز۔ چھوٹے سائز پر تحریر کے بغیر پہچان آئے۔ فیچر گرافک میں دائیں بچے، بائیں ہینگر، درمیان میں پرواز کا خم اور واضح SKYCRAFT۔ اردو تعارفی سطر «ڈائری کا راز تلاش کریں، اپنا جہاز مکمل کریں اور وادی کے اوپر اڑیں۔»

**اسٹور کی مجوزہ ترتیب** — اصل قابلِ کھیل ورژن سے ڈائری، نقشہ، فیکٹری، ورکشاپ، معائنہ اور پرواز کی چھ تصویریں لی جائیں۔ 30 سیکنڈ کی ویڈیو میں پہلے 4 سیکنڈ آزاد پرواز، اگلے 6 سفر اور ڈائری، 6 پہیلی، 6 ورچوئل اسمبلی اور آخری 8 پرواز اور نام ہوں۔ اس وقت موجود تصویریں تصوراتی ہیں۔ ریلیز پر اس وقت کے Google Play قواعد، بچوں کی عمر کا انتخاب، معلومات کی تفصیل، لائسنس اور اصل ڈیوائس نتائج چیک کیے جائیں۔

### کام کی ترتیب اور قبولیت

| مرحلہ | منظوری کے بعد بننے والا حصہ | پاس ہونے کی شرط |
|---|---|---|
| 1 | چھوٹا قابلِ کھیل نمونہ | زبان، آغاز، رسید، A01، ریک، نصب اور دوبارہ کھولنے پر 1/48 درست |
| 2 | تمام علاقے اور مشن | پہلے دن ساحل پر جائیں، پھر کسی بھی ترتیب سے گروپ آزمائیں۔ باقی گروپ چھوڑنے پر آخری منظر قبل از وقت نہ کھلے۔ |
| 3 | معیشت اور محفوظ حالت | صفر رقم، مکمل ریک، دورانِ سفر بندش، دہرے ٹیپ اور پرانے سیو پر نہ رقم ضائع ہو نہ انعام دو بار ملے۔ ریک میں تمام 48 کے مستقل خانے ہوں۔ |
| 4 | معائنہ اور پرواز | 47 پر متعلقہ کارڈ کھلے۔ 48، اسباق اور صفحے کے بعد درست معائنہ، تین دائرے، واپسی اور انعام صرف ایک دفعہ۔ |
| 5 | رسائی اور آف لائن | خاموش، بڑے اردو متن، بائیں ہاتھ، تمام مدد فعال اور بغیر نیٹ کے مکمل مہم۔ ہر پہیلی کا راستہ قابلِ استعمال ہو۔ |
| 6 | کارکردگی اور ریلیز | کم، درمیانے اور اعلیٰ حقیقی فون پر پہلے چارٹر کی پیمائش۔ ناکام فون کو تصدیق شدہ فہرست میں شامل نہ کریں۔ اصل تصاویر اور رازداری کی جانچ کے بعد ہی اشاعت۔ |

**ڈیزائن رجسٹر** — 01 تا 18 کی منصوبہ بندی، کہانی، ورلڈ اور مقامی نقشے، 48 ماڈیول، 11 مرکزی مراحل اور اختتامی فیصلہ یہاں یکجا ہیں۔ تمام اضافی قیمتیں اور مستقبل کی مہمات مجوزہ ہیں۔ منصوبہ بندی کے بعد الگ منظوری تک گیم کوڈ، اصل 3D اثاثہ سازی، بلڈ، حقیقی ٹیسٹ اور اسٹور پر اشاعت شروع نہ کی جائے۔
