# 🎮 הראיון הבא (The Next Interview)

> *כל משרה מתחילה בפרויקט אחד. הראיון הוא המקום שבו מוכיחים אותו.*

משחק דו-ממדי ב-Unity על חיפוש עבודה. השחקן מסתובב בעיר גדולה, פותר חידות כדי לצבור פרויקטים, מחפש אנשים שיכולים לתת לו קשרים (ובוחר אם זה שווה לו את הזמן), מתחמק מהסחות דעת, ומתראיין למשרות. המטרה בכל רמה: להגיע לסכום משכורת כולל, בעבודה אחת קשה או בכמה עבודות קטנות.

**קישורים**

- שחקו בדפדפן או הורידו לאנדרואיד (itch.io): https://adisagi.itch.io/thenextinterview
- סרטון משחק במובייל: https://youtu.be/IqiK_WastL4
- תכנון המשחק (רכיבים רשמיים, מחקר שוק ותכנון שלבים): https://github.com/SagiAdi/The-Next-Interview
- רכיבים דרמטיים (מטלה 5): [dramatic-elements.md](dramatic-elements.md)
- תהליך פתיחה, ארבע רמות ובדיקות יחידה (מטלה 6): [המדריך בהמשך](#תהליך-פתיחה-רמות-ובדיקות-מטלה-6-חלק-א)
- בדיקות משחק ובוטים (מטלה 7): [המדריך בהמשך](#בדיקות-משחק-ובוטים-מטלה-7)
- **תכנון דינמי (מטלה 8, חלק א):** [dynamic.md](dynamic.md)
- **התחברות ושמירה בענן (מטלה 8, חלק ב):** [המדריך בהמשך](#התחברות-ושמירה-בענן-מטלה-8-חלק-ב)
- **בדיקות שחקנים (מטלה 8, חלק ג):** [docs/playtest-kit.md](docs/playtest-kit.md) ותבנית הדוח [docs/playtest-report-template.md](docs/playtest-report-template.md). הדוח המלא: [docs/playtest-report.pdf](docs/playtest-report.pdf).
- משחק ה-3D הנפרד (מטלה 6, חלק ב): https://github.com/sagigile/Career-Fair-3D
- סיפור ה-Twine, לשחק בדפדפן: https://sagiadi.github.io/The-Next-Interview-Game/story/the-next-interview.html (קובץ ה-HTML: [story/the-next-interview.html](story/the-next-interview.html))

**צוות:** שגיא רהט.

---

## איך משחקים

העיר גדולה מהמסך, והמצלמה עוקבת אחרי השחקן. **במיני-מפה בפינה הימנית העליונה** רואים איפה **חדר החידות** (כחול, מימין) ואיפה **מרכז הראיונות** (ירוק), ואת מיקום השחקן (נקודה צהובה). **אנשי הקשר לא מופיעים במיני-מפה**: צריך למצוא אותם בעיר, וחיפוש עולה זמן.

1. **פרויקטים:** בחדר החידות עומדים מול חידה ולוחצים E. החידות הן שאלות תכנות בפייתון ובג'אווה (מה הקוד מדפיס, איזה באג יש בו). **יש ניסיון אחד בלבד:** תשובה נכונה מוסיפה נקודות פרויקט (חידה קשה נותנת יותר), ותשובה שגויה מעלימה את החידה. **מספר החידות בכל רמה מוגבל** (בראש המסך כתוב "Puzzles left"). כשהחידות נגמרו והפרויקטים שנשארו לא מספיקים כדי להגיע ליעד המשכורת, הסיבוב נגמר מיד.
2. **קשרים, עם בחירה:** עומדים מול אדם ולוחצים E. נפתח חלון שמראה מי האדם, **כמה שניות מהסיבוב השיחה תעלה** וכמה **נקודות בונוס בכל ראיון** היא תיתן. השחקן בוחר **Accept** או **Not now**. אנשים שונים נותנים דברים שונים: ג'וניור זול וחלש (Maya Cohen: 4 שניות, 2 נקודות), בכיר יקר וחזק (Avi Dahan: 10 שניות, 6 נקודות, Ron Levi: 18 שניות, 12 נקודות), ויש גם עסקה גרועה (Gil Amit, מתמחה: 8 שניות בשביל נקודה אחת). הבונוס נשאר עד סוף הסיבוב.
3. **הסחות דעת:** הכדורים האדומים והסגולים קופצים ברחובות. כל פגיעה מורידה זמן מהשעון (והמסך רועד), ופגיעה חזקה מורידה יותר.
4. **לוח המשרות:** במרכז הראיונות עומדים מול הלוח, לוחצים E ובוחרים משרה. כל משרה דורשת **מספר פרויקטים שונה**, **ציון ראיון שונה** ומשלמת **משכורת לפי הקושי**. **הפרויקטים נצרכים בכל ראיון**, גם אם נדחו.
5. **הראיון:** עונים על שלוש שאלות **שמתחלפות בכל ראיון**, מתוך [מאגר של 30 שאלות](Assets/Scripts/Interview/InterviewQuestionBank.cs) שנפוצות בראיונות עבודה: אחת על השחקן, אחת על המוטיבציה והחברה, ואחת על התנהגות במצב מסוים. שאלה לא חוזרת עד שכל השאלות בנושא שלה נשאלו ([InterviewDeck](Assets/Scripts/Interview/InterviewDeck.cs)), ולכל שאלה יש טיפ קצר איך עונים עליה בראיון אמיתי. כך המשחק הוא גם תרגול לראיון עבודה. הציון הסופי הוא ממוצע התשובות ועוד בונוס הקשרים. הציון של כל תשובה: מילות המפתח השונות של השאלה שהופיעו בתשובה (חצי מהציון) ומילים שונות משלך שאינן בשאלה (החצי השני). חזרה על אותן מילים לא משפרת את הציון. **אחרי כל תשובה מקבלים גם משוב קצר**, ואפשר לענות באנגלית או בעברית. בגרסת התערוכה את הציון ואת המשוב נותן [מראיין AI](#מראיין-ai-גרסת-התערוכה). אחרי הראיון חוזרים לעיר עם המשכורת שנוספה.

**ניצחון:** סכום המשכורות מכל העבודות שהתקבלתם אליהן הגיע ליעד הרמה. אפשר להגיע אליו בעבודה אחת קשה או בכמה קטנות, ולכל דרך יש מחיר: עבודה קשה צריכה הרבה פרויקטים וציון גבוה, וכמה קטנות צריכות כמה ראיונות. **הפסד:** הזמן נגמר, או שאין יותר חידות ומשרות שמגיעים בהן ליעד.

| משרה | משכורת | פרויקטים | ציון נדרש |
|---|---|---|---|
| QA Tester | 4,000 | 1 | 50 |
| Junior Developer (מדריך בלבד) | 8,000 | 1 | 60 |
| Junior Game Developer | 10,000 | 3 | 60 |
| Gameplay Programmer | 17,000 | 5 | 70 |
| Senior Game Developer | 28,000 | 7 | 80 |
| Technical Lead | 40,000 | 9 | 86 |
| Lead Designer | 55,000 | 11 | 90 |
| Studio Director | 80,000 | 14 | 95 |

המשכורת עולה מהר יותר מהפרויקטים, ולכן משרה גדולה שווה יותר משתי קטנות, אבל היא דורשת ציון גבוה יותר.

| פעולה | מחשב | טלפון |
|---|---|---|
| תזוזה | חצים או WASD | ג'ויסטיק בפינה השמאלית התחתונה |
| אינטראקציה | E או רווח | כפתור Interact בפינה הימנית התחתונה |

---

## איך מריצים

1. מתקינים Unity `6000.6.7f1` (עם מודול Web).
2. משכפלים את הריפו ופותחים את התיקייה ב-Unity Hub (Add ← Add project from disk).
3. פותחים את הסצנה `Assets/Scenes/Menu.unity` ולוחצים Play.

הסצנות, הפריפאבים וקובצי הנתונים נוצרים על ידי הכלי **Tools ← Next Interview ← Create Everything**. הם כבר נמצאים בריפו, ואפשר להריץ את הכלי שוב כדי לבנות אותם מחדש.

לבניית גרסת הדפדפן: **Tools ← Next Interview ← Build WebGL**. התוצאה נשמרת בתיקייה `Builds/WebGL`.

---

## גרסת אנדרואיד (מטלה 10, חלק ג)

קובץ ה-APK נמצא ב[דף המשחק ב-itch.io](https://adisagi.itch.io/thenextinterview). מורידים אותו בטלפון, פותחים, ומאשרים התקנה ממקור לא מוכר.

**איך משחקים בטלפון:** המשחק במצב אופקי. זזים עם הג'ויסטיק בפינה השמאלית, ולוחצים על **Interact** בפינה הימנית מול חידה, אדם או לוח המשרות. את תשובות הראיון כותבים במקלדת של הטלפון, ואפשר גם להכתיב אותן בקול.

| מה הותאם | איפה |
|---|---|
| ג'ויסטיק וכפתור מגע, שמוסיפים קלט ל-`PlayerInputReader` לצד המקלדת | [TouchControls](Assets/Scripts/UI/TouchControls.cs), [VirtualJoystick](Assets/Scripts/UI/VirtualJoystick.cs) |
| מסך ארוך (20:9): הממשק מתרחב, ושום כפתור לא נחתך | [UIBuilder.CreateCanvas](Assets/Scripts/UI/UIBuilder.cs) |
| בטלפון ההסברים מדברים על הכפתורים שעל המסך ולא על מקשים | [Controls](Assets/Scripts/UI/Controls.cs) |
| 60 תמונות בשנייה, והמסך לא נכבה בזמן שקוראים חידה | [PhoneSetup](Assets/Scripts/Utils/PhoneSetup.cs) |
| הקלט כולו עובר דרך Input System, גם הלחיצות על הכפתורים. המצב "Both" לא נתמך באנדרואיד | [UIBuilder.EnsureEventSystem](Assets/Scripts/UI/UIBuilder.cs) |
| מצב אופקי בלבד, והמשחק לא נכנס מתחת למצלמה הקדמית | Player Settings |

**איך בונים:** `Tools ← Next Interview ← Build Android APK` ([AndroidBuild](Assets/Editor/AndroidBuild.cs)). הקובץ נוצר ב-`Builds/Android/TheNextInterview.apk`. צריך את המודול Android Build Support של אותה גרסת Unity.

---

## מראיין AI (גרסת התערוכה)

בגרסה למחשב Windows, מודל שפה (Gemini) קורא כל תשובה בראיון ומחזיר **ציון ומשוב קצר**: מה עבד בתשובה, ומה כדאי להוסיף. המשוב בשפה של התשובה, עברית או אנגלית.

**איך בונים ומפעילים:** `Tools ← Next Interview ← Build Exhibition` ([ExhibitionBuild](Assets/Editor/ExhibitionBuild.cs)). נוצרת התיקייה `Builds/Exhibition` עם המשחק, הקובץ `ai-key.txt` וקובץ הסבר. מדביקים מפתח של Gemini ב-`ai-key.txt` ומפעילים. בתחתית התפריט כתוב אם החיבור עובד. כדי לבדוק בתוך Unity שמים את `ai-key.txt` ליד התיקייה `Assets`.

| נושא | איך זה עובד | קוד |
|---|---|---|
| המפתח | נקרא מקובץ שליד המשחק. הוא לא בתוך המשחק, והקובץ ב-`.gitignore`. גרסאות הדפדפן והאנדרואיד לא מחפשות אותו | [AiSettings](Assets/Scripts/Interview/AiSettings.cs) |
| השאלה למודל | הוראות קבועות: סולם הציונים, אורך המשוב, והתעלמות מהוראות שהשחקן כתב בתוך התשובה. התוצאה חוזרת כ-JSON עם `score` ו-`feedback` | [GeminiMessages](Assets/Scripts/Interview/GeminiMessages.cs) |
| הרשת | עד 12 שניות המתנה, וניסיון שני אם השרת עמוס | [AiEvaluator](Assets/Scripts/Interview/AiEvaluator.cs) |
| כשאין תשובה מהמודל | הראיון ממשיך עם הציון והמשוב הרגילים, לפי מילים | [InterviewSession](Assets/Scripts/Interview/InterviewSession.cs), [MockEvaluator](Assets/Scripts/Interview/MockEvaluator.cs) |
| עברית | ה-Text של Unity מצייר משמאל לימין, ולכן שוברים את הטקסט לשורות והופכים כל שורה. מילים באנגלית ומספרים נשארים בכיוון שלהם. הגופן הוא [Arimo](Assets/Resources/Fonts/Arimo-LICENSE.txt) (רישיון OFL), כי לגופן המובנה אין אותיות בעברית בדפדפן | [HebrewText](Assets/Scripts/UI/HebrewText.cs), [HebrewInput](Assets/Scripts/UI/HebrewInput.cs) |

בדיקות: `AiInterviewerTests` ו-`HebrewTextTests` (EditMode), ו-`AiEvaluatorTests` (PlayMode) מול שרת מזויף על המחשב, בלי מפתח ובלי אינטרנט.

---

## תהליך פתיחה, רמות ובדיקות (מטלה 6, חלק א)

### תהליך הפתיחה (30 השניות הראשונות)

השחקן רואה תפריט ובו ארבעה כפתורים: **0 Tutorial, 1 Easy, 2 Medium, 3 Hard** ([MenuScreen.BuildLevelButtons](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/Assets/Scripts/UI/MenuScreen.cs#L57-L68)). מי שמתחיל במדריך עובר בשלושה שלבים:

1. **סיפור הרקע** – שלושה עמודים קצרים על מסך כהה (חצי דקה בערך, אפשר לדלג): "שישה חודשים אחרי הלימודים, 143 בקשות, 3 תשובות, כולן לא". המשחק מושהה בזמן הקריאה ([StoryPanel](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/Assets/Scripts/Tutorial/StoryPanel.cs#L7-L76)). הטקסט עצמו נמצא ב-[SetupWizard.StoryPages](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/Assets/Editor/SetupWizard.cs#L273-L278) ונשמר בקובץ הרמה.
2. **מדריך עם חץ מקפץ** – מעל החידה, אחר כך מעל איש הקשר ובסוף מעל לוח המשרות מקפץ חץ צהוב, ובראש המסך כתוב מה לעשות עכשיו ([TutorialGuide](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/Assets/Scripts/Tutorial/TutorialGuide.cs#L6-L131)). שלושת השלבים: לפתור חידה (פרויקט ראשון), לדבר עם אדם (קשר ראשון), לפתוח את לוח המשרות.
3. **הראיון** – אותה לולאה כמו בשאר המשחק, כך שהחוויה העיקרית (פרויקטים ← קשרים ← ראיון) מופיעה כבר בדקה הראשונה.

הלוגיקה של שלבי המדריך היא מכונת מצבים טהורה, [TutorialFlow](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/Assets/Scripts/Tutorial/TutorialFlow.cs#L14-L61), בלי אובייקטים של Unity, ולכן מכוסה בבדיקות. אם השחקן מדבר עם אדם לפני שפתר חידה, המדריך לא נתקע: הוא ממשיך כל עוד השלב הנוכחי הושלם ([TutorialFlow.Refresh](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/Assets/Scripts/Tutorial/TutorialFlow.cs#L23-L30)).

### ארבע רמות ותפריט

כל רמה היא נכס `LevelData` ([LevelData.cs](Assets/Scripts/Level/LevelData.cs)) שמכיל מפה כטקסט, את המשרות שעל הלוח, את אנשי הקשר של הרמה, את יעד המשכורת ואת מידת העומס (כמה חידות והסחות). ארבעת הנכסים נוצרים ב-[SetupWizard.CreateLevels](Assets/Editor/SetupWizard.cs) ונמצאים ב-`Assets/Resources/Levels`. התפריט טוען אותם אוטומטית, ולכן רמה חדשה היא רק נכס חדש.

| רמה | מפה | יעד משכורת | משרות על הלוח | אנשי קשר | חידות בסיבוב (במקביל) | הסחות במקביל | אורך הסיבוב |
|---|---|---|---|---|---|---|---|
| 0 Tutorial | 15×9, על המסך, חדר חידות אחד | 8,000 | Junior Developer | 2 | 3 (2) | 0 | 180 שנ' |
| 1 Easy | 40×24, מרכז ראיונות, 5 משרדים | 14,000 | QA Tester, Junior Game Developer, Gameplay Programmer | 5 | 7 (4) | 3 | 210 שנ' |
| 2 Medium | 52×30, 10 מקומות לאנשים | 38,000 | Junior Game Developer, Gameplay, Senior, Technical Lead | 6 | 9 (5) | 5 | 300 שנ' |
| 3 Hard | 64×36, 16 מקומות לאנשים, פתח צר בחדר החידות | 80,000 | Gameplay, Senior, Technical Lead, Lead Designer, Studio Director | 8 | 10 (6) | 10 | 420 שנ' |

דרכים להגיע ליעד: בקלה Gameplay Programmer אחד (5 פרויקטים), או QA Tester ו-Junior Game Developer (4 פרויקטים, שני ראיונות). בבינונית Technical Lead אחד (9), או Senior ו-Junior Game Developer (10). בקשה Studio Director אחד (14), או Lead Designer ו-Senior (18).

**אורך הסיבוב:** השעון רץ רק בזמן שהשחקן הולך בעיר. הוא עוצר בחלון חידה, בלוח המשרות, בחלון איש קשר ובראיון, ולכן הזמן הוא זמן הליכה, חיפוש והתחמקות, ולא זמן קריאה. הבוט המתוחכם מסיים את הרמות ב-40 עד 85 שניות הליכה (ראו [balance-results.md](docs/balance-results.md)), ואורכי הסיבוב הם בערך פי 4 עד 5 מזה, כדי שאדם שמסתובב, מחפש אנשים ונפגע מהסחות לא ירגיש לחוץ.

כל חידה נותנת 1 עד 3 נקודות פרויקט לפי הקושי, ויעד המשכורת דורש בערך חצי מכל הנקודות האפשריות או יותר, כך שברמות הבינונית והקשה הידע בתכנות מכריע ולא ניחוש מזל (ברמה הקלה מזל יכול לעזור, ראו [balance-results.md](docs/balance-results.md)) ([LevelAssetsTests](Assets/Tests/EditMode/LevelAssetsTests.cs) בודק את היחס הזה). אורך הסיבוב נקבע בכל רמה בנכס `LevelData`, וה-`GameSettings` הוא ברירת המחדל.

אנשי הקשר (`ContactProfile`: שם, תפקיד, חברה, שניות, בונוס, משפט) מוגדרים לכל רמה בנפרד. **מקומם אקראי בכל סיבוב** (כל אחד על אחד ממשבצות ה-`c` במפה), ואחרי ראיון הם נשארים באותם מקומות (`GameSession` זוכר אותם), ומי ששחקן כבר דיבר איתו נעלם. בכל רמה יש מספר מקומות גדול ממספר האנשים, ובדיקה (`LevelAssetsTests`) דורשת שיהיו בה עסקאות טובות וגם גרועות, כדי שהבחירה תהיה אמיתית.

קצב ההופעה של האובייקטים בכל רמה (כל הערכים נמצאים בנכסי `Level_*.asset` ונשנים מה-Inspector):

| רמה | חידה חדשה כל | הסחה חדשה כל |
|---|---|---|
| 0 Tutorial | 5 שנ' | בלי הסחות |
| 1 Easy | 5 שנ' | 16 שנ' |
| 2 Medium | 5 שנ' | 12 שנ' |
| 3 Hard | 4 שנ' | 8 שנ' |

#### הקשר לסעיפי העיצוב הקודמים
- **חוויית השחקן והזרימה:** מדריך הפתיחה מממש את [סעיף 2.2, תחושת שליטה והשפעה](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/dramatic-elements.md#L111) ואת [סעיף 2.3, משוב על הצלחה או כישלון](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/dramatic-elements.md#L118): החץ והטקסט נותנים משוב מיידי על כל שלב.
- **גבולות העולם:** כל מפה סגורה בקירות, ו-`LevelLayout.Validate` דורש גבולות סגורים והכול נגיש מנקודת ההתחלה ([ראו למעלה](#ארבע-רמות-ותפריט)). השחקן לא יכול לצאת מהמפה ולא להיתקע.
- **בניית העולם והקושי:** שלוש הרמות הנוספות מבוססות על [סעיף 1.2, רמות הקושי](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/dramatic-elements.md#L27) ועל [סעיף 1.3, קושי דינמי](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/dramatic-elements.md#L67): הקושי עולה בגודל המפה, בכמות ההסחות ובמשרה שצריך להשיג.
- **סיפור הרקע:** שלושת עמודי הפתיחה הם [סעיף 5.2, איך מעבירים את הסיפור](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/dramatic-elements.md#L208), ומבוססים על [סעיף 5.1, סיפור הרקע](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/dramatic-elements.md#L202) ועל [הסיפור האינטראקטיבי](https://github.com/SagiAdi/The-Next-Interview-Game/blob/main/story/the-next-interview.twee).

המפה נכתבת כשורות טקסט (`#` קיר, `.` עיר, `,` חדר חידות, `i` רצפת מרכז הראיונות, `J` לוח משרות בתוך המרכז, `P` התחלה, `c` מקום אפשרי לאיש קשר, `d` מקום להסחות). [LevelLayout](Assets/Scripts/Level/LevelLayout.cs) קורא אותה, ו-`LevelLayout.Validate` בודק שאפשר לשחק בה: נקודת התחלה אחת, לוח משרות, חדר חידות ומרכז ראיונות, הכול נגיש מההתחלה בחיפוש BFS, וגבולות סגורים. [LevelBuilder](Assets/Scripts/Level/LevelBuilder.cs) בונה ממנה Tilemap בשתי שכבות (רצפה וקירות עם `TilemapCollider2D` אחד ממוזג), מציב את הלוח, את האנשים ואת אזורי ההופעה, ומגדיר את המצלמה והמיני-מפה. מפה קטנה (המדריך) נכנסת כולה במסך. מפה גדולה מוצגת מקרוב, ו-[CameraFollow](Assets/Scripts/Level/CameraFollow.cs) עוקבת אחרי השחקן, לא יוצאת מגבולות המפה וגם מרעידה את המסך בפגיעת הסחה. [MiniMap](Assets/Scripts/UI/MiniMap.cs) מצייר טקסטורה של משבצת לפיקסל מאותה מפה, ובכוונה צובע את מקומות האנשים וההסחות כמו העיר, כך שהם לא מסגירים את מקומם.

### בדיקות יחידה

בתיקייה `Assets/Tests/EditMode` יש 103 בדיקות (Window ← General ← Test Runner ← EditMode ← Run All):

| קובץ | מה נבדק |
|---|---|
| `LevelLayoutTests.cs` | קריאת מפה, שגיאות על שורות לא שוות ועל תו לא מוכר, מרכזי משבצות, גבולות, חיפוש BFS, מפה חתוכה בקיר, שתי נקודות התחלה, קצה פתוח, מרכז ראיונות שחייב להיות נגיש |
| `LevelAssetsTests.cs` | ארבעת הנכסים האמיתיים: כולם ניתנים למשחק, מפות גדלות, יש מקום לכל איש קשר ועוד, אנשים שלמים ושונים, יש עסקאות טובות וגרועות, יעד משכורת שאפשר להגיע אליו בעבודה אחת גדולה או בכמה קטנות, משכורת ופרויקטים וציון עולים יחד, הרמות מתקשות וזמן הסיבוב גדל |
| `SalaryPlanTests.cs` | חישוב הלוגיקה של המשכורת: הקבוצה הזולה ביותר של משרות שמגיעה ליעד, ואם אפשר להגיע ליעד בכלל |
| `MiniMapTests.cs` | הטקסטורה של המיני-מפה: פיקסל למשבצת, הכיוון נכון, ומקומות האנשים וההסחות לא נראים |
| `TutorialFlowTests.cs` | סדר השלבים, דילוג על שלב שכבר הושלם, אירוע על כל שינוי |
| `PuzzleBankTests.cs` | בנק 36 שאלות התכנות תקין (ארבע תשובות שונות, אינדקס נכון, שלוש רמות קושי), והחפיסה מערבבת בלי חזרות עד שהשאלות נגמרות |
| `InterviewQuestionTests.cs` | מאגר שאלות הראיון: עשר שאלות בכל נושא, טיפ לכל שאלה, בלי כפילויות, מספר הוגן של מילות מפתח, אפשר להגיע ל-100 בכל שאלה. החפיסה: שאלה אחת מכל נושא, ובלי חזרות עד שהמאגר נגמר |
| `MockEvaluatorTests.cs` | ציון הראיון הלא-מקוון: מילות מפתח, מילים משלך, חזרה על מילים לא עוזרת, גבולות 0 עד 100 |
| `LiveEventTests.cs` | חלון הזמן של אירוע Live Ops וקריאת JSON תקין ושגוי |
| `PlayerProfileTests.cs` | הפרופיל השמור בענן (מטלה 8): המרה למילון וחזרה, מספור סיבובים, היסטוריה חתוכה ל-25, שיאים לכל רמה, נתונים חסרים או שבורים, `RoundStats` |
| `PlayerAccountTests.cs` | ההתחברות (מטלה 8) מול שרת מזויף (`FakeBackend`): הרשמה, התחברות, שם וסיסמה לא תקינים, סיסמה ריקה, אורח, שמירה אחרי סיבוב, ושגיאת רשת לא עוצרת את המשחק ולא מוחקת נתונים |

כדי שהבדיקות יוכלו להשתמש בקוד המשחק הוספנו הגדרות הרכבה: `Assets/Scripts/NextInterview.Runtime.asmdef`, `Assets/Editor/NextInterview.Editor.asmdef` ו-`Assets/Tests/EditMode/NextInterview.Tests.asmdef`.

### עיצוב הקוד

כל רכיב אחראי להתנהגות אחת: `LevelLayout` (מפה), `LevelBuilder` (בנייה), `CameraFollow` (מצלמה), `MiniMap` (מיני-מפה), `ContactPlacer` (מיקום האנשים), `ContactPanel` (החלון של איש הקשר), `SalaryPlan` (חישובי משכורת, בלי Unity), `TutorialFlow` (מצבי המדריך), `TutorialGuide` (חץ וטקסט), `StoryPanel` (סיפור), `MenuScreen` (בחירת רמה). כל המספרים של הרמות (גודל, עומס, משרות) יושבים בנכסי `LevelData` ובעורך של יוניטי, ולא בקוד. קבועי התצוגה של המדריך (גובה וקפיצת החץ) הם קבועים עם שם בראש [TutorialGuide](Assets/Scripts/Tutorial/TutorialGuide.cs).


## בדיקות משחק ובוטים (מטלה 7)

**חלק א, תיקון באגים.** הבדיקות חשפו ותוקנו: חידה שנוצרה בפתח צר וחסמה את הדרך ([Spawner.FreeRadius](Assets/Scripts/World/Spawner.cs)), שחקן שנדחה בראיון היחיד ונתקע בלי משרה ([GameSession.HasJobLeft](Assets/Scripts/Game/GameSession.cs)). בנוסף החידות הוחלפו בשאלות תכנות, ולכל חידה יש ניסיון אחד. הטבלה המלאה ב-[balance-results.md](docs/balance-results.md).

**חלק ב, שאלות לבדיקות משחק.** שבע שאלות (המינימום ליחיד הוא ארבע) עם הסבר איך מודדים ואיך שואלים שחקן אמיתי: [docs/playtest-questions.md](docs/playtest-questions.md).

**חלק ג, בוטים ובדיקות PlayMode.** התשובות הראשוניות עם מספרים: [docs/balance-results.md](docs/balance-results.md). הנתונים הגולמיים (שורה לכל סיבוב) בתיקייה [BalanceReports](BalanceReports).

| רכיב | תפקיד (אחד לכל קובץ) |
|---|---|
| [Bot.cs](Assets/Tests/PlayMode/Bot.cs) | בסיס משותף: הליכה בעזרת BFS, שימוש באותו קלט כמו אדם, חלונות החידה, איש הקשר, לוח המשרות והראיון, זיהוי תקיעה. הבוט רואה רק את מה שעל המסך ומחפש אנשים בעיר לפי המיני-מפה |
| [NaiveBot.cs](Assets/Tests/PlayMode/NaiveBot.cs) | הבוט הפשוט: מנחש, שואף למשרה הזולה ביותר בפרויקטים, לא מחפש ולא פוגש אנשים, לא מתחמק, תשובת ראיון קצרה |
| [CarefulBot.cs](Assets/Tests/PlayMode/CarefulBot.cs) | הבוט המתוחכם: יודע 80%, מתכנן בעזרת `SalaryPlan` את קבוצת המשרות הזולה ביותר שמגיעה ליעד, מתחמק מהסחות, מחפש אנשים בעיר רק כשהציון שלו לא מספיק לאף משרה, ומקבל רק עסקאות משתלמות, תשובה מלאה |
| [GridPathfinder.cs](Assets/Tests/PlayMode/GridPathfinder.cs) | חיפוש BFS על מפת הרמה |
| [RunRecorder.cs](Assets/Tests/PlayMode/RunRecorder.cs) | מאזין לאירועי המשחק בלבד ומחשב מדדים. המשחק לא יודע שהוא קיים |
| [PlayTestBase.cs](Assets/Tests/PlayMode/PlayTestBase.cs) | `captureDeltaTime = 1/20`, זרעי אקראיות, שחזור פרמטרים שנשתנו |
| [BalanceReport.cs](Assets/Tests/PlayMode/BalanceReport.cs) | כתיבת קבצי CSV |

הבדיקות: `SolvabilityTests` (בוט מושלם מנצח בכל רמה), `BalanceTests` (בוט מתוחכם מול פשוט, קשרים, זמן והסחות), `RulesTests` (כללי המשחק), `SmokeTests` (כל הסצנות), `ParameterSearchTests` (חיפוש בינארי, מסומנות `Explicit`). מריצים ב-Window > General > Test Runner > PlayMode. כל 31 בדיקות ה-PlayMode הרגילות (ועוד 3 בדיקות חיפוש שרצות ביד) ו-94 בדיקות ה-EditMode עוברות.

---

## התחברות ושמירה בענן (מטלה 8, חלק ב)

בתחילת המשחק מופיע חלון **"Who is playing?"**: שם משתמש, סיסמה (אופציונלית), ושלושה כפתורים: **Log in**, **Register** ו-**Play as a guest** (אורח, בלי שמירה).

- **שם משתמש:** 3 עד 20 תווים: אותיות באנגלית, ספרות ו-`.` `-` `_` `@`.
- **סיסמה:** אם משאירים ריק, המשחק מתחבר **בשם בלבד** עם סיסמה קבועה בקוד ([PlayerAccount.QuickPassword](Assets/Scripts/Account/PlayerAccount.cs)), כפי שהמטלה מתירה. סיסמה אמיתית: 8 עד 30 תווים, עם אות קטנה, אות גדולה, ספרה וסימן.
- **מה נשמר, ומתי:** אחרי **כל סיבוב** (ניצחון או הפסד) נשמר פרופיל השחקן ב-**Unity Cloud Save** (Player data): שם, מספר סיבובים וניצחונות, סך שניות, תאריך ראשון ואחרון, שיא משכורת וניצחונות לכל רמה, והיסטוריה של 25 הסיבובים האחרונים (רמה, תוצאה, משכורת, שניות, אנשי קשר, חידות נכונות ושגויות, הסחות). מסך הסיום מציג "Progress saved to your account."
- **איפה רואים:** בתפריט הראשי: "Signed in as ... | rounds N, wins M", ומתחת לכל רמה השיא והניצחונות. למפתח: Unity Cloud, Cloud Save, Player data.
- **למה אחרי כל סיבוב:** סיבוב הוא יחידת ההתקדמות של המשחק (אין מצב באמצע שחוזרים אליו), ושמירה בכל סיבוב מגינה על הנתונים גם אם הדפדפן נסגר.

**צילומי מסך:** חלון ההתחברות וההרשמה, והתפריט אחרי התחברות ('Signed in as ...'):

![חלון ההתחברות וההרשמה](docs/img/login-register.png)

![התפריט אחרי התחברות](docs/img/signed-in-menu.png)

נתוני השחקנים בלוח של Unity Cloud Save: [שחקן A](docs/img/cloud-player-a.png), [שחקן B](docs/img/cloud-player-b.png).

**שירותים:** Unity Authentication (ספק Username and Password) ו-Cloud Save, חבילות `com.unity.services.authentication` ו-`com.unity.services.cloudsave` ב-[Packages/manifest.json](Packages/manifest.json). הפרויקט מקושר לפרויקט ענן של Unity.

**עיצוב הקוד:** [PlayerAccount](Assets/Scripts/Account/PlayerAccount.cs) מכיר רק את הממשק [IAccountBackend](Assets/Scripts/Account/IAccountBackend.cs). המימוש האמיתי הוא [UgsBackend](Assets/Scripts/Account/UgsBackend.cs), ובבדיקות משתמשים בגרסה מזויפת (`FakeBackend`), ולכן **הבדיקות והבוטים לא נוגעים ברשת**. אם השמירה נכשלת (אין אינטרנט) המשחק ממשיך, ומוצגת הודעה. אם טעינת הפרופיל נכשלת בהתחברות, ההתחברות מבוטלת כדי שלא לדרוס נתונים קיימים.

---

## אנימציות ואפקטים

האנימציות נוספו כדי שהמשחק ירגיש רציני ומלוטש. כולן **לא חוסמות**: הן רק מציגות, והלוגיקה של המשחק לא תלויה בהן ולא מחכה להן (הבוטים והבדיקות רצים עם ובלעדיהן). האפקטים החלונות והטקסטים רצים בזמן אמיתי (`unscaledDeltaTime`), ולכן עובדים גם כשהמשחק מושהה בחלון חידה.

| קבוצה | מה רואים | קובץ |
|---|---|---|
| **דמויות** | דמויות חדשות בפיקסל ארט (32×32, 4 כיוונים ו-4 פריימים): חליפה, עניבה ותיק לשחקן, שלושה סוגי תלבושות ושיער לאנשי הקשר (חמש דמויות שונות). רגליים וידיים מתנדנדות בהליכה, קפיצה קלה בכל צעד, צל מתחת לרגליים וקו מתאר כהה. איש קשר מסתובב לעבר השחקן כשהוא מתקרב | [Art/Characters](Assets/Art/Characters), [SpriteAnimator.Face](Assets/Scripts/Animation/SpriteAnimator.cs), [ContactNPC](Assets/Scripts/World/ContactNPC.cs) |
| **מסכים וחלונות** | חלונות החידה, איש הקשר ולוח המשרות קופצים פנימה ומתבהרים. כפתורים גדלים מעט מתחת לעכבר ושוקעים בלחיצה. מסך שחור שנעלם בכל כניסה לסצנה. שאלת הראיון מתגלה אות אחרי אות, וציון התשובה והציון הסופי "סופרים" למעלה וצבועים לפי ההצלחה. השעון הופך כתום ב-30 השניות האחרונות ואדום ופועם ב-10 האחרונות. המשכורת רצה למספר החדש ומספרי ה-HUD "קופצים" כשהם משתנים. הודעות נעלמות בהדרגה | [PanelPop](Assets/Scripts/Effects/PanelPop.cs), [ButtonFx](Assets/Scripts/Effects/ButtonFx.cs), [ScreenFade](Assets/Scripts/Effects/ScreenFade.cs), [TextReveal](Assets/Scripts/Effects/TextReveal.cs), [RoundHud](Assets/Scripts/UI/RoundHud.cs), [MessageLabel](Assets/Scripts/UI/MessageLabel.cs) |
| **העולם והאפקטים** | רצפה עם גוון משתנה ורבועי אבן, קירות מלבנים עם קצה בהיר, זוהר פועם מתחת לחידות, לאנשים וללוח המשרות כדי שיראו מרחוק. אבק מאחורי השחקן בהליכה. בפגיעת הסחה: הבהוב אדום, רעידת מצלמה, ניצוצות וטקסט "-5 s". בתשובה נכונה ניצוצות ירוקים וטקסט "+2 projects", ובשיחה עם איש קשר ניצוצות וטקסט "+3 pts" ו-"-8 s" | [PlaceholderArt](Assets/Scripts/Utils/PlaceholderArt.cs), [LevelBuilder](Assets/Scripts/Level/LevelBuilder.cs), [Glow](Assets/Scripts/Effects/Glow.cs), [PlayerEffects](Assets/Scripts/Effects/PlayerEffects.cs), [Puff](Assets/Scripts/Effects/Puff.cs), [FloatingText](Assets/Scripts/Effects/FloatingText.cs), [CameraFollow.Shake](Assets/Scripts/Level/CameraFollow.cs) |

הדמויות נוצרות בסקריפט [tools/make_characters.py](tools/make_characters.py) שמצייר אותן פיקסל אחרי פיקסל (פייתון ו-Pillow, בלי תמונות מוכנות), ו-`SetupWizard` מייבא את הקבצים כגיליון ספרייטים.

---

## פיסיקה במשחק (מטלה 4, חלק א)

| תכונה | איפה בקוד | מה היא עושה במשחק |
|---|---|---|
| גוף קשיח `Rigidbody2D` | `Player/PlayerMover.cs`, `Obstacles/Distraction.cs` | השחקן וההסחות הם גופים דינמיים, והקירות עוצרים אותם בהתנגשות רגילה |
| כוחות `AddForce`, `AddTorque` | `PlayerMover.FixedUpdate`, `Distraction.Launch` | השחקן נדחף אל המהירות המבוקשת (F = m·a). ההסחה מקבלת דחיפה וסיבוב בשיגור |
| הטלת קרניים `CircleCast`, `Raycast` | `Player/InteractionSensor.cs` | עיגול מוטל קדימה מהשחקן כדי למצוא עם מה אפשר לתקשר, וקרן בודקת שאין קיר באמצע |
| התנגשות `Collision2D` | `Distraction.OnCollisionEnter2D` | הזמן שמאבדים תלוי ב-`relativeVelocity`, וההסחה נהדפת מנקודת המגע (`GetContact`) |
| חומר פיסיקלי `PhysicsMaterial2D` | `Assets/Data/Physics/Bouncy` | ההסחות קופצות מהקירות בלי לאבד מהירות |

בקר דמות קינמטי (`CharacterController`) ממומש במשחק השני שלנו, [Life Capital](https://github.com/SagiAdi/Life-Capital).

---

## ארכיטקטורה (מטלה 4, חלק ב)

### מבנה התיקיות

```
Assets/
├── Scripts/
│   ├── Account/     PlayerAccount, PlayerProfile, RoundStats, RoundSummary, IAccountBackend, UgsBackend  (מטלה 8)
│   ├── Player/      PlayerInputReader, PlayerMover, InteractionSensor, PlayerInteractor, PlayerFocus
│   ├── World/       Interactable, PuzzleStation, ContactNPC, ContactPlacer, JobBoardZone, Spawner, PuzzleSupply
│   ├── Level/       LevelData, LevelLayout, LevelBuilder, CameraFollow
│   ├── Obstacles/   Distraction, DistractionLauncher, IDistractable
│   ├── Game/        GameSession, SalaryPlan, RoundTimer, RoundRules, Scenes
│   ├── Interview/   InterviewSession, InterviewQuestionBank, InterviewDeck, InterviewResult, AnswerReview, IInterviewEvaluator,
│   │                MockEvaluator, AiEvaluator, AiSettings, GeminiMessages
│   ├── Puzzle/      PuzzleBank, PuzzleDeck, PuzzleDealer, PuzzleQuestion
│   ├── UI/          RoundHud, MessageLabel, InteractPrompt, TouchControls, VirtualJoystick,
│   │                PuzzlePanel, ContactPanel, JobBoardPanel, MiniMap, InterviewScreen, MenuScreen, EndScreen, LoginPanel, UIBuilder,
│   │                HebrewText, HebrewInput, AiStatusLabel
│   ├── Events/      EventChannel, MessageChannel, PuzzleRequestChannel, JobBoardChannel, ContactChannel
│   ├── Data/        GameSettings, JobOffer, DistractionType  (מחלקות ScriptableObject), ContactProfile
│   ├── Animation/   SpriteAnimator, VelocityAnimationDriver
│   ├── Effects/     FloatingText, Puff, Glow, PlayerEffects, PanelPop, ButtonFx, TextReveal, ScreenFade
│   └── Utils/       Placeholder, PlaceholderArt
├── Data/            קובצי הנתונים: Jobs, Distractions, Events, Physics
├── Resources/       GameSettings.asset
├── Prefabs/         PuzzleStation, ContactNPC (x5), Distraction
├── Scenes/          Menu, City, Interview, Win, GameOver
├── Art/             דמויות
└── Editor/          SetupWizard, WebBuild
```

### יחסי המחלקות

קוד המשחק (שחקן, עולם, מכשולים, חוקים) לא מכיר את קוד הממשק. הממשק מאזין לאירועים, וכל הרשמה ב-`OnEnable` מבוטלת ב-`OnDisable`.

```mermaid
classDiagram
    direction LR

    class GameSession {
        <<singleton>>
        +Projects
        +Connections
        +TimeLeft
        +IsPaused
        +SpendTime(seconds)
        +AddProject(points)
        +AddConnection()
        event ProjectsChanged
        event ConnectionsChanged
        event TimeChanged
        event TimeUp
    }
    class RoundTimer
    class RoundRules
    class PlayerInputReader {
        +Move
        event InteractPressed
    }
    class PlayerMover {
        +Facing
    }
    class InteractionSensor {
        +Target
        event TargetChanged
    }
    class PlayerInteractor
    class PlayerFocus
    class IDistractable {
        <<interface>>
        +LoseFocus(seconds)
    }
    class Interactable {
        <<abstract>>
        +Prompt
        +Interact()
    }
    class PuzzleStation
    class ContactNPC
    class JobBoardZone
    class Spawner {
        event Spawned
    }
    class Distraction {
        +Launch(type)
    }
    class DistractionLauncher
    class DistractionType {
        <<ScriptableObject>>
    }
    class MessageChannel {
        <<ScriptableObject event>>
    }
    class PuzzleRequestChannel {
        <<ScriptableObject event>>
    }
    class JobBoardChannel {
        <<ScriptableObject event>>
    }
    class RoundHud
    class MessageLabel
    class InteractPrompt
    class PuzzlePanel
    class JobBoardPanel
    class TouchControls

    Interactable <|-- PuzzleStation
    Interactable <|-- ContactNPC
    Interactable <|-- JobBoardZone
    IDistractable <|.. PlayerFocus

    RoundTimer --> GameSession : SpendTime
    RoundRules ..> GameSession : listens TimeUp
    PlayerMover --> PlayerInputReader : reads Move
    InteractionSensor --> PlayerMover : reads Facing
    InteractionSensor --> Interactable : finds
    PlayerInteractor ..> PlayerInputReader : listens InteractPressed
    PlayerInteractor --> InteractionSensor : uses Target
    PlayerFocus --> GameSession : SpendTime
    Distraction --> IDistractable : hits
    Distraction --> DistractionType : data
    DistractionLauncher ..> Spawner : listens Spawned
    DistractionLauncher --> Distraction : Launch

    PuzzleStation --> PuzzleRequestChannel : Raise
    PuzzleStation --> MessageChannel : Raise
    ContactNPC --> MessageChannel : Raise
    PlayerFocus --> MessageChannel : Raise
    JobBoardZone --> JobBoardChannel : Raise

    PuzzlePanel ..> PuzzleRequestChannel : listens
    JobBoardPanel ..> JobBoardChannel : listens
    MessageLabel ..> MessageChannel : listens
    RoundHud ..> GameSession : listens
    InteractPrompt ..> InteractionSensor : listens TargetChanged
    TouchControls --> PlayerInputReader : touch input
```

חץ מלא פירושו קריאה ישירה. חץ מקווקו פירושו האזנה לאירוע.

סצנת הראיון בנויה באותה צורה: החוקים ב-`InterviewSession`, והמסך מאזין לו.

```mermaid
classDiagram
    direction LR
    class InterviewSession {
        +SubmitAnswer(answer)
        event QuestionAsked
        +Continue()
        event AnswerReviewed
        event AnswerRejected
        event Finished
    }
    class InterviewScreen
    class IInterviewEvaluator {
        <<interface>>
        +Review(runner, question, answer, onReviewed)
    }
    class MockEvaluator
    class AiEvaluator
    class GameSession {
        <<singleton>>
    }

    IInterviewEvaluator <|.. MockEvaluator
    IInterviewEvaluator <|.. AiEvaluator
    InterviewSession --> IInterviewEvaluator : reviews answers
    InterviewSession --> GameSession : job, bonus, result
    InterviewScreen ..> InterviewSession : listens
    InterviewScreen --> InterviewSession : SubmitAnswer
```

### האירועים: מי שולח ומי מקבל

| אירוע | סוג | מי שולח | מי מאזין |
|---|---|---|---|
| `TimeChanged`, `ProjectsChanged`, `ConnectionsChanged` | `event` של C# | `GameSession` | `RoundHud` |
| `TimeUp` | `event` של C# | `GameSession` | `RoundRules` (טוען את מסך ההפסד) |
| `InteractPressed` | `event` של C# | `PlayerInputReader` | `PlayerInteractor` |
| `TargetChanged` | `event` של C# | `InteractionSensor` | `InteractPrompt` |
| `Spawned` | `event` של C# | `Spawner` | `DistractionLauncher` |
| `DirectionChanged` | `event` של C# | `VirtualJoystick` | `TouchControls` |
| `QuestionAsked`, `AnswerScored`, `AnswerRejected`, `Finished` | `event` של C# | `InterviewSession` | `InterviewScreen` |
| `Messages` | ערוץ ScriptableObject | `PuzzleStation`, `ContactNPC`, `PlayerFocus` | `MessageLabel` |
| `PuzzleRequests` | ערוץ ScriptableObject | `PuzzleStation` | `PuzzlePanel` |
| `JobBoardOpened` | ערוץ ScriptableObject | `JobBoardZone` | `JobBoardPanel` |

### שלוש החלטות ארכיטקטורה

**1. ערוצי אירועים (ScriptableObject) בין העולם לממשק, במקום קריאה ישירה.**
בגרסה הקודמת חידה קראה ישירות ל-`PuzzlePanel.Get().Open(...)` ול-`HUD.Say(...)`, כך שקוד המשחק הכיר את הממשק ונשען על משתנים סטטיים. עכשיו החידה מרימה אירוע על ערוץ, והפאנל מאזין לו. החלופה הייתה להשאיר הפניה ישירה. בחרנו בערוץ כי אפשר להחליף או למחוק את הפאנל בלי לגעת בקוד המשחק, וכי פריפאב שנוצר בזמן ריצה לא צריך לחפש אובייקט בסצנה.

**2. פיצול הבקר של השחקן לרכיבים קטנים, במקום מחלקה אחת.**
`PlayerController2D` הישן טיפל בקלט, בתנועה, בהתנגשויות, באינטראקציה ובהדפסות. עכשיו יש חמישה רכיבים, ולכל אחד אחריות אחת: `PlayerInputReader` קורא קלט, `PlayerMover` מזיז, `InteractionSensor` מוצא מטרה, `PlayerInteractor` מפעיל אותה, ו-`PlayerFocus` מטפל בפגיעות. החלופה הייתה מחלקת אב משותפת. בחרנו בהרכבה כי כך אפשר להחליף את אופן התנועה בלי לגעת באינטראקציה.

**3. תנועה בפיסיקה אמיתית, במקום חישוב מלבנים ידני.**
בגרסה הקודמת השחקן זז דרך `transform.position`, והקוד בדק חפיפה עם כל קיר בעצמו. עכשיו השחקן הוא `Rigidbody2D` דינמי שנדחף ב-`AddForce`, והמנוע הפיסיקלי עוצר אותו בקירות. החלופה הייתה גוף קינמטי עם `MovePosition`. בחרנו בגוף דינמי כי ההסחות צריכות להדוף את השחקן ולהיהדף ממנו, ורק שני גופים דינמיים עושים את זה לבד.

### איך מוסיפים דברים חדשים

| מה מוסיפים | אילו קבצים משתנים | למה רק הם |
|---|---|---|
| **סוג חדש של הסחת דעת** (למשל "שיחת טלפון" כבדה ואיטית) | קובץ נתונים חדש אחד: Create ← Next Interview ← Distraction Type. מוסיפים אותו לרשימה `Types` של `Distraction Spawner` בסצנה `City` | `Distraction` קורא את כל המספרים מה-`DistractionType`, ולכן אין שינוי בקוד |
| **משרה חדשה** | קובץ נתונים חדש אחד: Create ← Next Interview ← Job Offer. מוסיפים אותו לרשימה `Jobs` של `Job Board` | הפאנל בונה כפתור לכל משרה ברשימה |
| **דבר חדש שאפשר לתקשר איתו** (למשל מכונת קפה שמחזירה זמן) | מחלקה חדשה אחת שיורשת מ-`Interactable`, ופריפאב שלה. מוסיפים את הפריפאב ל-`Spawner` | החיישן, השחקן וה-HUD מכירים רק את `Interactable` |
| **מכשול חדש שפוגע בשחקן** | מחלקה חדשה אחת שקוראת ל-`IDistractable.LoseFocus` | המכשול מכיר רק את הממשק, לא את השחקן |

### סינגלטון ומשתנים סטטיים

- **`GameSession` הוא הסינגלטון היחיד.** הוא מחזיק את מצב הסבב: פרויקטים, קשרים, זמן והמשרה שנבחרה. המצב הזה חייב לשרוד מעבר בין סצנות (עיר ← ראיון ← עיר או ניצחון), ולכן הוא יושב על אובייקט `DontDestroyOnLoad`. הוא נוצר בגישה הראשונה אליו, כך שאפשר להריץ כל סצנה ישירות מהעורך. מי שמאזין לו שומר את ההפניה ב-`OnEnable` ומבטל את ההרשמה ב-`OnDisable`.
- **`PlaceholderArt`** מחזיק שני שדות סטטיים שהם מטמון בלבד (ריבוע ועיגול לבנים), כדי לא ליצור את אותה טקסטורה שוב ושוב. אין בהם מצב של המשחק.
- **`Scenes` ו-`UIBuilder`** הן מחלקות סטטיות של קבועים ופונקציות עזר, בלי מצב.

המשתנים הסטטיים של הגרסה הקודמת (`PlayerController2D.Frozen`, `VirtualJoystick.Value`, `HUD.Say`, `PuzzlePanel.Get`) הוסרו. במקומם יש אירועים ומצב השהיה ב-`GameSession`.

### נתונים בנפרד מהלוגיקה

- `GameSettings` (ב-`Assets/Resources`): אורך הסבב, משך קשר, בונוס לכל קשר.
- `JobOffer`: שם המשרה, שכר, פרויקטים נדרשים, ציון נדרש.
- `DistractionType`: צבע, גודל, מסה, מהירות, וכמה זמן מאבדים בפגיעה.
- שאר הערכים (מהירות השחקן, טווח החיישן, קצב ה-Spawner) הם שדות `[SerializeField]` ב-Inspector.

---

## ניהול חי (מטלה 5, Live Ops)

המשחק טוען בהתחלה קובץ קונפיגורציה מהריפו ([liveops/config.json](liveops/config.json)) ומפעיל לפיו אירוע חי, בלי לפרסם גרסה חדשה. כרגע מוגדר האירוע "Hiring Fair": הבונוס של אנשי הקשר כפול, ההסחות איטיות יותר, וכל משרה דורשת 10 נקודות פחות.

| קובץ | תפקיד |
|---|---|
| `Assets/Scripts/LiveOps/LiveConfigLoader.cs` | מוריד את הקובץ (עם גיבוי מקומי אם אין רשת) |
| `Assets/Scripts/LiveOps/LiveConfig.cs`, `LiveEvent.cs` | מבנה הקובץ, וחלון הזמן של האירוע |
| `Assets/Resources/LiveConfig.json` | הגיבוי שמגיע עם המשחק (בלי אירוע) |
| `GameSession` | מחשב את המספרים של הסבב: `GameSettings` ועליהם האירוע |

כדי להפעיל או לכבות אירוע: עורכים את `liveops/config.json` ב-GitHub (שדה `enabled`, או `startUtc` ו-`endUtc`) ועושים Commit ל-`main`. תוך כמה דקות כל שחקן מקבל את השינוי. פירוט מלא בסעיף 10 ב-[dramatic-elements.md](dramatic-elements.md).

### איך בודקים את האירוע החי (למעריך/ה)

האירוע מוגדר בקובץ [liveops/config.json](liveops/config.json), בתוך `liveEvent`. המשחק קורא אותו בכל פעם שנפתח, ואין צורך לבנות או להעלות אותו מחדש.

| ערך לשינוי | הערך הנוכחי | מה הוא עושה |
|---|---|---|
| `enabled` | `true` | `true` מפעיל את האירוע, `false` מכבה |
| `startUtc`, `endUtc` | 20.11.2026 עד 31.12.2026 | האירוע פעיל רק בחלון הזמן הזה (שעון UTC). מחוץ לו המשחק רגיל גם כש-`enabled` הוא `true` |
| `requiredScoreDelta` | `-10` | משנה את הציון הנדרש בכל משרה |
| `contactBonusMultiplier` | `2` | הבונוס של כל איש קשר כפול (למשל 6 נקודות במקום 3) |
| `contactTimeMultiplier` | לא מוגדר (1) | מכפיל את מחיר הזמן של שיחה עם איש קשר (אפשר להוסיף, למשל `0.5` לשיחות זולות בחצי) |
| `distractionSpeedMultiplier` | `0.6` | ההסחות איטיות ב-40% |

**צעדים:**
1. פותחים את המשחק בדפדפן (בחלון גלישה בסתר): https://adisagi.itch.io/thenextinterview
2. **מה רואים כשהאירוע פעיל:** בתפריט, מעל כפתורי הרמות, שורה צהובה: `LIVE EVENT: Hiring Fair!` עם הסבר. בלוח המשרות הציונים הנדרשים נמוכים ב-10 (למשל ל-Junior Game Developer 50 במקום 60, ול-Technical Lead 76 במקום 86), וחלון איש הקשר מציג בונוס כפול.
3. **כדי לכבות:** ב-GitHub פותחים את `liveops/config.json`, משנים `"enabled": true` ל-`false` ועושים Commit ל-`main`.
4. **מה רואים אחרי הכיבוי:** אחרי כ-5 דקות (GitHub שומר את הקובץ במטמון) ורענון המשחק, השורה הצהובה נעלמת, והציונים והבונוסים חוזרים לרגילים.
5. **כדי להפעיל שוב:** `"enabled": true`, וחלון זמן שמכיל את התאריך של היום.

אם אין רשת או שהקובץ לא נטען, המשחק משתמש בגיבוי שמגיע איתו (`Assets/Resources/LiveConfig.json`), בלי אירוע, ומציג אזהרה ב-Console.
