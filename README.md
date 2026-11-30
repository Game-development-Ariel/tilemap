<div dir="rtl" lang="he">

# Light in the Tunnel — מטלה 6, חלק ב: רמה בדו-ממד עם Tilemap

מאגר של חלק ב במטלה 6 בקורס פיתוח משחקי מחשב (5787) באוניברסיטת אריאל.

המשחק האמיתי שלנו, "אור במנהרה", יהיה בתלת-ממד. לכן לצורך התרגול בנינו כאן רמה אחת שלו **בדו-ממד, עם Tilemap**, כמשחק נפרד. הרמה משתמשת בשלושת הכלים שלמדנו בשיעור:

| הכלי | מה הוא עושה ברמה | הקוד |
|---|---|---|
| **יצירת רמה אקראית** | בכל הרצה נחפרת מנהרה אחרת: חדרים במקומות אקראיים ומסדרונות ביניהם | [TunnelMapGenerator.cs](Assets/Scripts/Map/TunnelMapGenerator.cs#L14) |
| **מציאת מסלול** | השומר הולך בדרך הקצרה ביותר (BFS) לחדר הבא, למקום שממנו שמע רעש, ואל הגיבור. אותו חיפוש גם קובע איפה המים | [PathFinder.cs](Assets/Scripts/Map/PathFinder.cs#L21) |
| **מכונת מצבים** | לשומר שלושה מצבים: מסייר, חושד, רודף | [StateMachine.cs](Assets/Scripts/Guard/StateMachine.cs#L39), [GuardBrain.cs](Assets/Scripts/Guard/GuardBrain.cs#L44) |

* **לשחק:** https://game-dev-ariel.itch.io/ex6-tilemap
* המשחק האמיתי (חלק א) בדפדפן: https://game-dev-ariel.itch.io/ex6-light-in-the-tunnel
* המאגר של המשחק האמיתי (חלק א): [Game-development-Ariel/ex6](https://github.com/Game-development-Ariel/ex6)

## איך משחקים

הגיבור מתעורר בתא שלו. באחד החדרים במנהרה יש בקבוק מים. צריך להביא אותו ולחזור למזרן, בלי שהשומר יתפוס.

* **תנועה:** WASD או חצים.
* **הליכה שקטה:** מחזיקים Shift. ההליכה איטית פי שניים, אבל השומר לא שומע אותה.
* **השומר שומע** כל צעד רגיל במרחק של עד 5 משבצות, ובא לבדוק. **השומר רואה** רק את מה שבתוך קונוס הפנס שלו, וקיר מסתיר.
* **צבע הפנס** אומר מה השומר עושה: בהיר כשהוא מסייר, צהוב כשהוא חושד, אדום כשהוא רודף.
* **נתפסת:** יורדות 10 נקודות תקווה, הבקבוק חוזר למקומו, והגיבור חוזר לתא. בלי תקווה היום נגמר.
* **תקווה היא כוח:** ככל שיש יותר תקווה, האור סביב הגיבור רחב יותר. דף שהשאיר חטוף קודם נותן 5 תקווה, והמים נותנים 15.
* **הבאת את המים למזרן:** היום נגמר, ולמחרת נבנית מנהרה אקראית חדשה.

מקשים להצגה: **R** בונה מיד מנהרה אקראית חדשה. **F3** פותח דף בדיקה שמראה את ה-seed של המנהרה ואת המצב של כל שומר, ומצייר את המסלול שהשומר מצא (הקו התכול).

## שלושת הכלים

### 1. יצירת רמה אקראית

[TunnelMapGenerator](Assets/Scripts/Map/TunnelMapGenerator.cs) בונה [TunnelMap](Assets/Scripts/Map/TunnelMap.cs): רשת של משבצות, כל אחת רצפה או קיר. האלגוריתם:

1. **חופרים חדרים** ([DigRooms](Assets/Scripts/Map/TunnelMapGenerator.cs#L25)): מגרילים גודל ומקום. חדר שקרוב מדי לחדר קיים נזרק, ומנסים שוב.
2. **מחברים כל חדר לחדר שלפניו** ([ConnectEveryRoomToThePreviousOne](Assets/Scripts/Map/TunnelMapGenerator.cs#L66)) במסדרון בצורת L. כך בטוח שאפשר להגיע לכל חדר.
3. **מוסיפים לולאות** ([AddLoops](Assets/Scripts/Map/TunnelMapGenerator.cs#L74)): עוד כמה מסדרונות בין חדרים אקראיים, כדי שתהיה יותר מדרך אחת לעקוף את השומר.

אותו seed נותן תמיד אותה מנהרה, ולכן אפשר לבדוק את המחולל בבדיקות יחידה ולהראות שוב מנהרה מסוימת. כל המספרים (גודל המפה, מספר החדרים, רוחב המסדרון, מספר השומרים והדפים, seed קבוע) נמצאים בנכס [TunnelGeneration](Assets/Data/TunnelGeneration.asset) ומשנים אותם ב-Inspector.

אחרי המחולל, [LevelPlanner](Assets/Scripts/Map/LevelPlanner.cs) מחליט איפה כל דבר: הגיבור והמזרן בחדר 0, המים בחדר שההליכה אליו היא הארוכה ביותר ([FarthestRoom](Assets/Scripts/Map/LevelPlanner.cs#L45)), מסלול הסיור של השומר דרך שאר החדרים, ודפים בפינות. [TilemapPainter](Assets/Scripts/Level/TilemapPainter.cs#L39) מצייר את המפה על שתי שכבות Tilemap (רצפה וקירות), ו-[LevelPlacer](Assets/Scripts/Level/LevelPlacer.cs) מציב את החפצים ויוצר את השומרים.

### 2. מציאת מסלול

[PathFinder.FindPath](Assets/Scripts/Map/PathFinder.cs#L21) הוא חיפוש לרוחב (BFS) על המשבצות, בארבעה כיוונים. BFS מבקר במשבצות לפי המרחק שלהן מההתחלה, ולכן הדרך הראשונה שהוא מוצא היא הקצרה ביותר.

* [PathFollower](Assets/Scripts/Guard/PathFollower.cs#L33) מבקש מסלול והולך בו ממשבצת למשבצת. הוא לא מחליט לאן ללכת.
* מי שמחליט הם המצבים של השומר: [הסיור](Assets/Scripts/Guard/GuardPatrol.cs#L38) הולך לחדר הבא, [החשד](Assets/Scripts/Guard/GuardSuspicion.cs#L39) למקום של הרעש, ו[המרדף](Assets/Scripts/Guard/GuardChase.cs#L40) אל הגיבור, עם חיפוש חדש כמה פעמים בשנייה כי הגיבור זז.
* [PathFinder.StepsFrom](Assets/Scripts/Map/PathFinder.cs#L72) נותן את מספר הצעדים מכל משבצת, ומשמש את LevelPlanner כדי לשים את המים רחוק.

### 3. מכונת מצבים

[StateMachine](Assets/Scripts/Guard/StateMachine.cs) היא מחלקה קטנה וכללית: מצב נוכחי, ורשימת מעברים מהצורה "ממצב א למצב ב כשהתנאי מתקיים". היא לא מכירה שומרים, ולכן נבדקת לבד.

[GuardBrain](Assets/Scripts/Guard/GuardBrain.cs#L44) מגדיר את המעברים של השומר:

<div dir="ltr">

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: sees the hero
    Patrol --> Suspicious: hears a step
    Suspicious --> Chase: sees the hero
    Suspicious --> Patrol: looked around, found nothing
    Chase --> Suspicious: lost the hero for 2.5 seconds
    Chase --> Patrol: caught the hero
```

</div>

כל מצב הוא רכיב משלו על השומר, וה-GuardBrain מדליק רק את הרכיב של המצב הנוכחי ([TurnOnOnlyTheScriptOf](Assets/Scripts/Guard/GuardBrain.cs#L86)):

| מצב | רכיב | מה השומר עושה |
|---|---|---|
| Patrol | [GuardPatrol](Assets/Scripts/Guard/GuardPatrol.cs) | הולך מחדר לחדר ועומד רגע בכל חדר |
| Suspicious | [GuardSuspicion](Assets/Scripts/Guard/GuardSuspicion.cs) | הולך למקום של הרמז האחרון (רעש, או המקום שבו ראה את הגיבור) ומסתובב שם עם הפנס |
| Chase | [GuardChase](Assets/Scripts/Guard/GuardChase.cs) | רץ אל הגיבור |

התנאים באים מהחושים: [GuardEyes](Assets/Scripts/Guard/GuardEyes.cs#L68) (מרחק, זווית, ו-Linecast שבודק שאין קיר באמצע) ו-[GuardEars](Assets/Scripts/Guard/GuardEars.cs) (מאזין לאירוע הרעש). המספרים של השומר (מהירות בכל מצב, טווח וזווית הראייה, זמנים) בנכס [GuardSettings](Assets/Data/GuardSettings.asset).

## כל המחלקות

| תיקייה | מחלקה | מה היא עושה |
|---|---|---|
| Map | [TunnelMap](Assets/Scripts/Map/TunnelMap.cs) | מבנה הנתונים של המפה: רשת של רצפה וקיר, ורשימת החדרים |
| Map | [TunnelMapGenerator](Assets/Scripts/Map/TunnelMapGenerator.cs) | מחולל המנהרה האקראית |
| Map | [TunnelGenerationSettings](Assets/Scripts/Map/TunnelGenerationSettings.cs) | המספרים של המחולל, כנכס |
| Map | [PathFinder](Assets/Scripts/Map/PathFinder.cs) | BFS: הדרך הקצרה בין שתי משבצות |
| Map | [LevelPlanner](Assets/Scripts/Map/LevelPlanner.cs), [LevelPlan](Assets/Scripts/Map/LevelPlan.cs) | איפה כל דבר נמצא ברמה |
| Level | [TunnelLevel](Assets/Scripts/Level/TunnelLevel.cs) | מפעיל את המחולל ואת המתכנן, ומרים את האירוע LevelBuilt |
| Level | [TilemapPainter](Assets/Scripts/Level/TilemapPainter.cs) | מצייר את המפה על ה-Tilemap |
| Level | [LevelPlacer](Assets/Scripts/Level/LevelPlacer.cs) | מציב את המזרן והבקבוק ויוצר שומרים, דפים ונורות |
| Guard | [StateMachine](Assets/Scripts/Guard/StateMachine.cs), [GuardState](Assets/Scripts/Guard/GuardState.cs) | מכונת המצבים הכללית, ושלושת המצבים |
| Guard | [GuardBrain](Assets/Scripts/Guard/GuardBrain.cs) | המעברים בין המצבים של השומר |
| Guard | [GuardPatrol](Assets/Scripts/Guard/GuardPatrol.cs), [GuardSuspicion](Assets/Scripts/Guard/GuardSuspicion.cs), [GuardChase](Assets/Scripts/Guard/GuardChase.cs) | ההתנהגות בכל מצב |
| Guard | [PathFollower](Assets/Scripts/Guard/PathFollower.cs) | הולך לאורך המסלול ש-PathFinder מצא |
| Guard | [GuardEyes](Assets/Scripts/Guard/GuardEyes.cs), [GuardEars](Assets/Scripts/Guard/GuardEars.cs) | ראייה ושמיעה |
| Guard | [GuardCatch](Assets/Scripts/Guard/GuardCatch.cs) | תופס את הגיבור כשהוא קרוב ונראה |
| Guard | [GuardFlashlight](Assets/Scripts/Guard/GuardFlashlight.cs) | הפנס: בגודל של שדה הראייה, ובצבע של המצב |
| Guard | [PathLine](Assets/Scripts/Guard/PathLine.cs) | מצייר את המסלול של השומר כשדף הבדיקה פתוח |
| Guard | [GuardSettings](Assets/Scripts/Guard/GuardSettings.cs) | המספרים של השומר, כנכס |
| Player | [PlayerMovement](Assets/Scripts/Player/PlayerMovement.cs) | תנועה והליכה שקטה |
| Player | [PlayerNoise](Assets/Scripts/Player/PlayerNoise.cs) | כל צעד רגיל מרים את אירוע הרעש |
| Player | [Hope](Assets/Scripts/Player/Hope.cs), [HopeLight](Assets/Scripts/Player/HopeLight.cs) | התקווה, והאור סביב הגיבור שגדל איתה |
| Player | [BottleCarrier](Assets/Scripts/Player/BottleCarrier.cs), [CarriedBottle](Assets/Scripts/Player/CarriedBottle.cs) | האם הגיבור נושא את הבקבוק, והציור שלו על הגב |
| Player | [PlayerRespawn](Assets/Scripts/Player/PlayerRespawn.cs) | מחזיר את הגיבור לתא |
| Items | [WaterBottle](Assets/Scripts/Items/WaterBottle.cs), [BottlePickup](Assets/Scripts/Items/BottlePickup.cs), [MattressGoal](Assets/Scripts/Items/MattressGoal.cs), [MemoryPage](Assets/Scripts/Items/MemoryPage.cs) | הבקבוק, המזרן והדפים |
| Game | [TunnelRound](Assets/Scripts/Game/TunnelRound.cs) | החוקים: מחיר ההיתפסות, ניצחון, הפסד, והיום הבא |
| Game | [NewTunnelKey](Assets/Scripts/Game/NewTunnelKey.cs), [DebugView](Assets/Scripts/Game/DebugView.cs) | המקש R, והמתג של תצוגת הבדיקה |
| Events | [GameEvent](Assets/Scripts/Events/GameEvent.cs), [NoiseEvent](Assets/Scripts/Events/NoiseEvent.cs) | אירועים כנכסים, כמו במשחק האמיתי |
| UI | [HopeBar](Assets/Scripts/UI/HopeBar.cs), [ThoughtLine](Assets/Scripts/UI/ThoughtLine.cs), [ThoughtOnEvent](Assets/Scripts/UI/ThoughtOnEvent.cs), [DayTitle](Assets/Scripts/UI/DayTitle.cs), [ScreenFade](Assets/Scripts/UI/ScreenFade.cs), [DebugPage](Assets/Scripts/UI/DebugPage.cs) | הממשק. הוא רק מאזין לאירועים, והמשחק לא מכיר אותו |
| Camera, Audio | [CameraFollow](Assets/Scripts/Camera/CameraFollow.cs), [SoundOnEvent](Assets/Scripts/Audio/SoundOnEvent.cs), [StepSounds](Assets/Scripts/Audio/StepSounds.cs) | מצלמה שעוקבת, וצלילים |
| Editor | [SceneBuilder](Assets/Scripts/Editor/SceneBuilder.cs), [PrefabBuilder](Assets/Scripts/Editor/PrefabBuilder.cs), [HudBuilder](Assets/Scripts/Editor/HudBuilder.cs), [LevelAssets](Assets/Scripts/Editor/LevelAssets.cs), [SetupTools](Assets/Scripts/Editor/SetupTools.cs), [ProjectBuilder](Assets/Scripts/Editor/ProjectBuilder.cs) | כלי העורך שבונים את הסצנה, את ה-prefabs ואת הגרסה לדפדפן |

### האירועים

הרכיבים מדברים דרך אירועים שהם נכסים ([GameEvent](Assets/Scripts/Events/GameEvent.cs)), כך שהשולח והמאזינים לא מכירים זה את זה.

| אירוע | מי מרים | מי מאזין |
|---|---|---|
| LevelBuilt | TunnelLevel | TilemapPainter, LevelPlacer, PlayerRespawn, BottleCarrier, WaterBottle, ScreenFade, DayTitle |
| Noise (עם מקום ורדיוס) | PlayerNoise | GuardEars, StepSounds |
| PlayerCaught | GuardCatch | TunnelRound, PlayerRespawn, BottleCarrier, GuardBrain, GuardEyes, ScreenFade |
| BottlePicked, BottleDropped, BottleDelivered | BottleCarrier | WaterBottle (Dropped), TunnelRound (Delivered) |
| LevelWon, LevelLost | TunnelRound | PlayerRespawn, ScreenFade |
| PageFound | MemoryPage | הצליל והמחשבה |

## בדיקות יחידה

הבדיקות נמצאות ב-[Assets/Tests/EditMode](Assets/Tests/EditMode) ורצות מ-Window > General > Test Runner:

| קובץ | מה נבדק |
|---|---|
| [TunnelMapGeneratorTests](Assets/Tests/EditMode/TunnelMapGeneratorTests.cs) | על 200 seeds: אותו seed נותן אותה מנהרה, המסגרת תמיד קיר, החדרים לא נוגעים זה בזה, ואפשר להגיע לכל משבצת רצפה |
| [PathFinderTests](Assets/Tests/EditMode/PathFinderTests.cs) | המסלול קצר ביותר, עוקף קירות, בלי אלכסונים, וריק כשאין דרך |
| [StateMachineTests](Assets/Tests/EditMode/StateMachineTests.cs) | מעבר רק כשהתנאי מתקיים, סדר העדיפות בין מעברים, ומעבר אחד בכל Tick |
| [LevelPlannerTests](Assets/Tests/EditMode/LevelPlannerTests.cs) | הכול מוצב על רצפה, המים בחדר הרחוק ביותר, והשומר מתחיל בחדר של המים |

## איך מריצים

1. אחרי `git clone` מריצים `git lfs pull`, כי התמונות והצלילים שמורים ב-Git LFS.
2. ב-Unity Hub פותחים את התיקייה של המאגר, בגרסה 6000.3.25f1.
3. פותחים את הסצנה `Assets/Scenes/Tunnel` ולוחצים Play.

הסצנה וה-prefabs נבנים מקוד. אחרי שינוי בכלי העורך מריצים `Tools > Tilemap Level > Build Scene`. בנייה לדפדפן: `Tools > Tilemap Level > Build WebGL` (יוצאת לתיקייה `../tilemap-webgl-build`, מחוץ למאגר).

## מה לקחנו מהמשחק האמיתי

הציורים (המשבצות, הגיבור, הבקבוק, המזרן), הגופנים והצלילים באים מהגרסה הדו-ממדית הקודמת של המשחק ([מטלה 5](https://github.com/Game-development-Ariel/ex5)), וכך גם הרעיון של אירועים כנכסים. כל הקוד של הרמה הזאת נכתב מחדש למאגר הזה.

</div>
