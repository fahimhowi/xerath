# XERATH — Unity Android Game

এই ফোল্ডারটি XERATH-এর আলাদা Unity game project। মূল অ্যাপের Firebase/native ফাইল এখানে পরিবর্তন করা হয় না।

## Prototype systems
- Unity 2022.3 LTS project structure
- Editor menu দিয়ে প্রথম 3D city scene তৈরি
- Third-person player movement, follow camera, jump ও rope grapple
- Mobile touch movement, jump, rope, drive ও save controls
- Starter car-এর basic driving prototype
- City guide NPC ও কথোপকথন
- প্রথম mission: golden marker থেকে guide-এর কাছে যাওয়া
- Corner shop interaction ও offline coin counter
- Enter/exit করা যায় এমন ছোট house interior
- Day/night cycle এবং clear/cloudy/rain weather cycle
- সমুদ্র উপকূল, বালুকাময় সৈকত, নদী, নদীর পাড়, ব্রিজ এবং দ্বীপের চারপাশে পাথুরে পাহাড় ও তুষারঢাকা চূড়া
- পাকা শহুরে রাস্তা, কাঁচা গ্রামের রাস্তা, roadside trees ও palm trees
- City building facade: window rows, roof edges; রাস্তার street lights, public benches ও riverside seating
- উন্নত পরিবেশ props: shop awning/sign/display windows, বাড়ির roof/windows, ঘরের bed/table furniture
- Parked vehicle variety: taxi, pickup, airport service van, city bus ও delivery truck
- বিভিন্ন রঙের parked cars, looping city traffic, red/yellow/green traffic signal এবং zebra crossing-এ signal-aware pedestrian NPC
- Downtown, Riverside, Village Outskirts ও Coastal Highway district detection
- Rafi-র সঙ্গে কথা বলার পরেই mission finish এবং একবারের shop reward
- Life prototype: energy, hunger, খাবার, বিশ্রাম ও ছোট job income; cash/needs PlayerPrefs-এ সংরক্ষণ
- Full Map toggle: minimap ও বড় map view
- Wanted level prototype: fictional city mischief, ধাপে ধাপে police response, helicopter ও story-event army support
- Airport district: runway, terminal, hangar, helipad, passenger plane ও helicopter patrol
- On-screen minimap: player location, mission marker, guide ও airport marker
- Procedural character models: player, Rafi ও pedestrians-এর simple body/head/limb mesh এবং movement অনুযায়ী lightweight walk-cycle animation
- Traffic visuals: গাড়িতে rotating wheels, front/rear lights এবং চলার সময় wheel animation
- Combat prototype: mobile HIT button, cooldown-based melee action, practice dummy targets, target health ও respawn; non-graphic
- Player health prototype এবং ধীরে ধীরে recovery
- Offline player position/coin save এবং graphics/FPS cap settings

## প্রথম Scene তৈরি
Unity Editor-এ game-unity folder project হিসেবে খুলুন।
1. Unity 2022.3 LTS ব্যবহার করুন।
2. Menu থেকে XERATH > Build First Playable City Scene চাপুন।
3. Assets/Scenes/XerathCityPrototype.unity খুলে Play চাপুন।

## Android build
Unity Editor থেকে Android Build Support, SDK/NDK এবং OpenJDK install করে Android platform-এ switch করতে হবে। APK build Unity Editor/Unity build runner ছাড়া সম্পন্ন হয় না। Repository-র পুরোনো native APK workflow Unity project build করে না; সেটি মূল app source-এর জন্য।

## বর্তমান সীমাবদ্ধতা
এটি একত্রিত প্রথম gameplay prototype, সম্পূর্ণ open-world release নয়। Buildings, aircraft, responders ও character এখন placeholder geometry; combat-ও শুধু practice-target melee prototype—সম্পূর্ণ combat/weapon system নয়। Aircraft flight এখন arcade prototype; বাস্তবসম্মত flight physics নয়। উন্নত police AI, map streaming ও district map detail, polished character/vehicle models, advanced animation, আরও story chapters, audio, optimization ও Android build pipeline এখনও বাকি। Unity Editor-এ project খুলে scene generate এবং Play mode test না করা পর্যন্ত C# compile/runtime সঠিক হয়েছে বলে নিশ্চিত করা যাচ্ছে না।

120 FPS একটি target cap মাত্র; ফোনের GPU, display refresh rate, heat ও scene complexity অনুযায়ী প্রকৃত FPS কম-বেশি হবে.


## নতুন নদী, সমুদ্র ও NPC আপডেট
- Riverside Motor Boat ও Coastal Fishing Boat: কাছাকাছি গিয়ে BOARD BOAT চাপলে ওঠা যায়; EXIT BOAT দিয়ে নামা যায়।
- মোবাইলের direction controls দিয়ে নৌকার গতি ও steering নিয়ন্ত্রণ করা যায়।
- নদী ও সমুদ্রের পানিতে subtle wave animation যোগ হয়েছে।
- শহরের pedestrian NPC-দের আলাদা নাম ও প্রত্যেকের আলাদা dialogue; TALK button-এ NPC-র নাম দেখা যায়
- NPC কাছাকাছি player-কে লক্ষ্য করে থামে ও player-এর দিকে ঘোরে; রাতের সময় হাঁটা বন্ধ রেখে বিশ্রাম নেয়
- Rafi-র dialogue আলাদা; প্রথম mission-এর guide condition পূরণ করতে Rafi-র সঙ্গেই কথা বলতে হবে, অন্য NPC নয়
- Boat, water ও NPC systems এখনো Unity Editor-এ scene generate করে gameplay test করা হয়নি।


## River Parcel Side Mission
- Riverside pickup marker-এ গিয়ে ACCEPT RIVER DELIVERY চাপলে side mission শুরু হবে।
- এরপর corner shop district-এর green drop-off marker-এ গিয়ে DELIVER RIVER PARCEL চাপলে mission complete হবে।
- সফল delivery-তে একবার 75 coins পাওয়া যায়; mission progress PlayerPrefs-এ রাখা হয়।
- Side mission active থাকলে objective text ও minimap marker pickup/drop-off location দেখায়।
- এই side mission Unity Editor-এ scene generate করে Play Mode-এ পরীক্ষা করা বাকি।


## Weather-aware pedestrian behaviour
- NPC pedestrian-রা weather cycle-এর সঙ্গে যুক্ত।
- বৃষ্টির সময় হাঁটার গতি কমে এবং গন্তব্যে পৌঁছে বেশি সময় বিরতি নেয়।
- মেঘলা আবহাওয়ায় হাঁটার গতি সামান্য কম থাকে।
- পরিষ্কার আবহাওয়ায় স্বাভাবিক গতিতে হাঁটে; রাতের বিশ্রামের নিয়মও চালু থাকে।
- এই পরিবর্তন Unity Editor-এর Play Mode-এ পরীক্ষা করা বাকি।


## Weather-aware city traffic
- পরিষ্কার আবহাওয়ায় শহরের traffic স্বাভাবিক গতিতে চলে।
- মেঘলা আবহাওয়ায় traffic-এর গতি 10% কমে।
- বৃষ্টিতে traffic-এর গতি 32% কমে; আবহাওয়া বদলালে গতি স্বয়ংক্রিয়ভাবে আগের অবস্থায় ফিরে আসে।
- গাড়ির wheel animation-ও আবহাওয়ার সঙ্গে পরিবর্তিত গতির সঙ্গে সামঞ্জস্য রাখে।
- এই পরিবর্তন Unity Editor-এর Play Mode-এ পরীক্ষা করা বাকি।


## Automatic street lighting
- শহরের street lamp-গুলো DayNightCycle-এর সময় অনুযায়ী স্বয়ংক্রিয়ভাবে জ্বলে ও নিভে।
- দিনের আলো কমে নির্ধারিত সীমার নিচে নামলে বাতি জ্বলে; ভোর/দিনের আলো বাড়লে আবার নিভে যায়।
- প্রতিটি street lamp-এর আলো আলাদাভাবে নিয়ন্ত্রিত হয়।
- Unity Editor-এর Play Mode-এ আলো জ্বলা-নেভা পরীক্ষা করা বাকি।


## Mountain ranges ও traffic signals
- দ্বীপের উত্তর, পূর্ব, পশ্চিম ও দক্ষিণ উপকূলঘেঁষে layered rocky mountain range এবং হালকা snow-cap peak যোগ হয়েছে।
- Downtown-এর central intersection-এ horizontal/vertical traffic phase পালাক্রমে বদলায়।
- সংশ্লিষ্ট signal red হলে intersection-এর কাছে traffic car থামে; green হলে আবার চলতে পারে।
- পাহাড় ও traffic signal Unity Editor-এ scene generate করে Play Mode-এ পরীক্ষা করা বাকি।


## Traffic signal ও pedestrian crossing update
- Downtown intersection-এ horizontal ও vertical traffic-এর জন্য আলাদা green phase আছে।
- Green থেকে red হওয়ার আগে yellow transition phase চলে; দুই দিকের signal একই সময়ে green হয় না।
- Red/yellow phase-এ সংশ্লিষ্ট lane-এর traffic থামে।
- Zebra crossing-এর pedestrian-রা নির্দিষ্ট safe signal phase-এ রাস্তা পার হয়।
- Signal ও crossing-এর source code staticভাবে review করা হয়েছে; Unity compile/Play Mode test এখনো বাকি।


## Compile review fixes
- Traffic গাড়ি red/yellow signal-এ intersection-এর আগে stop line-এ থামে; যারা আগেই junction-এ ঢুকে গেছে তারা সেটি clear করতে পারে।
- Pedestrian crossing path এখন zebra crossing-এর দিকেই চলে এবং horizontal traffic বন্ধ থাকা walk phase-এ পার হয়।
- Player camera reference অনুপস্থিত থাকলে movement controller আর null-camera error তৈরি করবে না।
- World interaction UI-তে player reference অনুপস্থিত থাকলে null access এড়ানো হয়।
- এগুলো source-level review ও static check; Unity Editor compile বা runtime test হিসেবে গণ্য নয়।


## Android build preparation
- Unity Editor-এ `XERATH > Build First Playable City Scene` চালালে `Assets/Scenes/XerathCityPrototype.unity` তৈরি হবে।
- Scene তৈরির পর builder নিজে থেকেই সেটিকে Unity Build Settings-এর enabled scenes তালিকায় যোগ করে।
- Android APK বানানোর আগে Unity Hub-এ Android Build Support, Android SDK & NDK Tools এবং OpenJDK ইনস্টল থাকতে হবে।
- এখনো Unity Editor compile, Play Mode বা Android device build চালানো হয়নি; GitHub-এ থাকা কোডের static review করা হয়েছে।


## ফোন থেকে Cloud APK Build
Unity Build Automation দিয়ে PC ছাড়াই Android APK বানানোর সেটআপ: [CLOUD-BUILD-BN.md](CLOUD-BUILD-BN.md)। Cloud build-এর আগে Dashboard-এ GitHub branch `game/rope-ninja-hero`, project subfolder `game-unity`, Android target এবং Pre-Export Method `XerathCloudBuildPreprocessor.PreExport` সেট করতে হবে। Cloud build এখনো চালানো হয়নি।
