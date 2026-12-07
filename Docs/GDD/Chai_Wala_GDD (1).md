INDIE GAME DESIGN DOCUMENT 

# **CHAI WALA** 

**_From a single kettle to a national empire_** 

Idle Tycoon   •   Mobile + Steam   •   Solo Dev   •   No Open World 

Free-to-play  |  Rewarded Ads + IAP  |  Godot 4  |  Pixel Art 

###### **CONTENTS** 

   1. What Is the Game 

   2. Core Systems 

   3. Everything in the Game 

4. Progression — Cart to Empire 

   5. Gameplay Loop 

   6. Random Events 

   7. How to Make It Addictive 

   8. Solo Dev Build Plan 

Solo Developer Edition  —  Full Game Design Document  —  2026 

**SECTION —** 

## **Table of Contents** 

|**1**|What Is the Game|
|---|---|
|**2**|Core Systems|
|**3**|Everything in the Game|
|**4**|Progression — Cart to Empire|
|**5**|Gameplay Loop|
|**6**|Random Events|
|**7**|How to Make It Addictive|
|**8**|Solo Dev Build Plan|



Chai Wala — Game Design Document 

Page 1 

**SECTION 1** 

## **What Is the Game** 

###### **ONE-LINE PITCH** 

Chai Wala is a desi idle tycoon where you start with a single kettle on a roadside cart and grow it into a national chai empire — one cup, one customer, and one jugaad at a time. 

You play as a young entrepreneur in a small North Indian town in the early 2000s. Your uncle left you a beat-up chai cart, Rs.200, and a family masala recipe. Everything else — the reputation, the customers, the upgrades, the rival stalls — is built by you, one decision at a time. 

The game blends idle mechanics (earn while you sleep), tycoon management (buy equipment, hire staff, set prices), and time-management tapping (serve customers during rush hours). No combat, no open world, no 3D — just a deeply satisfying build-and-grow loop wrapped in authentic desi flavour. 

### **Core game identity** 

##### **Genre** 

Idle tycoon + time management sim. Think Monopoly GO meets Overcooked meets Stardew Valley, but fully Indian. 

##### **Perspective** 

2D side-view. Warm pixel art — saffron, brick red, cream, dusty yellow. Achievable solo. 

##### **Platform** 

Mobile first (Android then iOS). Steam 6 months later. Same game, different monetisation layer. 

##### **Target players** 

Indian players 18-35, global South Asian diaspora (UK, Canada, UAE, USA), casual tycoon fans worldwide. 

##### **Session length** 

3-7 min active tap sessions + long idle stretches. Perfect for commuter gaming. 

##### **Tone** 

Warm, funny, nostalgic. Customers argue. The MLA wants free chai. Pigeons steal samosas. Feels real. 

### **Why this game wins** 

###### **MARKET GAP** 

Zero chai or Indian street food tycoon games exist on Steam or any mobile store. India is the #1 country by mobile game downloads. You are building for the largest untapped gaming demographic on earth with zero direct competition. 

###### **EMOTIONAL HOOK** 

Every Indian, Pakistani, Bangladeshi — and their global diaspora of 30M+ people — has a chai wala memory. This game sells nostalgia before it sells gameplay. Organic sharing, word of mouth, zero marketing cost at launch. 

###### **CREATOR POTENTIAL** 

Indian gaming YouTube is the fastest-growing gaming content market in the world. A chai stall tycoon will get picked up by top creators whose audiences immediately recognise and share the concept. 

Chai Wala — Game Design Document 

Page 2 

**SECTION 2** 

## **How It Works — Core Systems** 

### **The four pillars** 

##### **Active tapping** 

During morning (8-10am) and evening (4-7pm) rush hours, customers queue up. Tap to take orders, brew chai, and serve. Miss too many and customers leave, hurting reputation. 

##### **Idle earning** 

Outside rush hours, the stall earns a slow drip of coins based on reputation and staff count. Close the app and return to accumulated earnings — the core 'come back' hook. 

##### **Upgrade tree** 

Spend coins on equipment, recipes, staff, and stall expansions. Every upgrade changes what you can serve, how fast, and what customer types you attract. 

##### **Reputation system** 

Your 1-5 star reputation score multiplies idle income. It rises with happy customers and falls otherwise. Reviews are written in desi style — funny and brutally honest. 

### **The three core meters** 

**Quality** = ingredient freshness x recipe accuracy. **Speed** = equipment level x number of staff. **Reputation** = rolling 7-day average of customer satisfaction. All three feed your idle income multiplier. Neglect any one and the whole system suffers. 

### **Recipe system** 

Every recipe has three variables: Sweetness, Spice level, and Milk ratio. Different customer types have different preferences. Regulars remember what they ordered. You can name and save custom recipes — 'Sharma ji ki special' becomes a signature item regulars return for specifically. Named recipes build brand identity and make players emotionally invested. 

### **Staff system** 

##### **Helper boy (Chotu)** 

Takes orders while you brew. Reduces queue wait. Can be trained to brew simple chai independently. 

##### **Delivery partner** 

Unlocked at Stage 3. Takes orders from nearby offices. Passive income independent of rush hours. 

##### **Cook / Mistri** 

Makes snacks so you don't have to. Quality depends on their skill level. Upgradeable over time. 

##### **Manager** 

Unlocked at Stage 4+. Runs a branch location while you focus elsewhere. Essential for scaling. 

Chai Wala — Game Design Document 

Page 3 

**SECTION 3** 

## **Everything in the Game** 

### **Menu — what you can sell** 

##### **Chai varieties (9+)** 

Adrak, elaichi, masala, cutting, kashmiri pink, tandoori, sulaimani, lemon, tulsi, saffron. Each has a unique brew animation and customer base. 

##### **Snacks** 

Glucose biscuits, samosa, pakoda, bread butter, kachori, bread omelette, vada pav, Maggi, poha. Each snack unlocks a new customer type. 

##### **Cold drinks** 

Unlocked in summer event. Nimbu paani, lassi, shikanji, aam panna. Counters seasonal drop in hot chai sales. 

##### **Seasonal specials** 

Diwali: meetha chai. Monsoon: pakoda thali. Holi: thandai. Cricket WC: victory cutting chai. 

##### **Regional items** 

Mumbai: vada pav + cutting. Rajasthan: kesar lassi. Assam: loose-leaf brew. Unlocked via city expansion. 

##### **Signature items** 

Player-named custom recipes. Highest reputation points and best reviews when you nail the preference profile. 

### **Customer types** 

##### **Office wallah** 

Morning rush regular. Wants cutting chai, fast. Pays extra for speed. Leaves a review if impressed. 

##### **Auntie ji** 

Specific preferences, less sugar more ginger. Complains loudly. When happy, tells the entire mohalla. 

##### **Trucker** 

Night shift only. High spender, multiple orders. Loves heavy masala and pakoda. 

##### **College group** 

Afternoon crowd. Low budget, high volume. Stays long, orders snacks more than chai. Spreads word socially. 

##### **MLA / VIP** 

Rare random event. Wants free chai. Give it: fame boost. Refuse: inspector arrives tomorrow. 

##### **Tourist** 

Pays 2x price after regional expansion. Can be upsold premium specials. Doesn't know the menu. 

##### **Auto driver** 

All-day loyal customer. Once satisfied, refers friends — sudden group arrivals. Loves cutting chai + biscuit. 

##### **Food influencer** 

Rare post-Stage 3 spawn. Goes viral = massive reputation spike and 3-day customer wave. 

##### **NRI uncle** 

Holiday event appearances. Nostalgic, highest per-order value in the game. 

### **Equipment upgrade lines** 

##### **Stove line** 

Gas stove -> Induction -> Double burner. Double burner = brew two orders simultaneously. 

##### **Kettle line** 

Kettle -> Deg -> Automatic dispenser. Larger batches and idle brewing during off-hours. 

##### **Seating line** 

Wooden bench -> Plastic chairs -> Proper furniture. More seats = more simultaneous customers. 

##### **Signage line** 

No sign -> Hand-painted -> LED board -> Neon. Each tier attracts more walk-in customers passively. 

Chai Wala — Game Design Document 

Page 4 

##### **Cups line** 

##### **Entertainment** 

Plastic -> Kulhad -> Glass -> Branded. Kulhad = Radio -> TV -> Cricket match event. Keeps customers authenticity bonus. Branded = marketing multiplier. seated longer, spending more. 

Chai Wala — Game Design Document 

Page 5 

###### **SECTION 4** 

## **Progression — Cart to Empire** 

Six stages take you from a pushcart under a peepal tree to a national chai brand. Each stage is gated by a minimum reputation score, a coin reserve, and a short story mission — not grinding, just a memorable narrative moment. 

###### **Stage 1** 

#### **The Chai Cart** 

One kettle, one gas stove, one type of chai. You do everything. 10-15 customers per day. First goal: earn enough for a proper gas stove and a second recipe. 

**Rs.200 start | Manual tap only | 3 customers/rush | No staff | 2 chai types** 

###### **Stage 2** 

#### **The Corner Stall** 

Permanent corner location, wooden bench, your name on a board. Hire Chotu. Unlock samosa and pakoda. First newspaper mention at 3.5 stars. Morning rush gets hectic. 

**First staff hire | 5 menu items | Reputation live | Idle income starts | Health inspector event** 

###### **Stage 3** 

#### **The Nook Cafe** 

Permanent indoor+outdoor setup. Electricity, TV, tables for 10. Add Maggi and lassi. Delivery unlocked. Stall on in-game map. Influencer can discover you. First rival stall spawns. 

**Delivery mechanic | Rival system | 10 menu items | Influencer event | Night shift** 

###### **Stage 4** 

#### **The Dhaba** 

Full kitchen, dedicated cook, multiple staff. Thali meals unlocked. Open a second location managed by a hired manager. Supply chain matters — where you buy affects quality and cost. 

**2nd location | Supply chain | Manager hire | Thali menu | City map** 

###### **Stage 5** 

#### **The Chain** 

3-5 locations across the city. Franchise option for NPCs to run a branch under your brand. Rival tycoons compete for prime spots. Ingredient market introduced. 

**Franchise system | 5 locations | Ingredient market | Rival tycoons | Brand identity** 

###### **Stage 6** 

#### **National Brand** 

Bottled chai products in local shops. Airport stall. Celebrity endorsements. Pan-India presence across Mumbai, Delhi, Jaipur, and Assam. IPO event is the final milestone. 

**Packaged product | Airport stall | Celebrity collab | National map | IPO finale** 

Chai Wala — Game Design Document 

Page 6 

**SECTION 5** 

## **Gameplay Loop — The Full Daily Cycle** 

One in-game day takes approximately 8 real-world minutes of active play. Every phase has a clear reason to engage and a clear reward. No phase should ever feel like grinding. 

#### **1 Morning prep (60 sec)** 

Buy today's ingredients. Set recipe mix. Assign staff roles. Check yesterday's reviews. Limited budget forces meaningful choices. Run out of milk mid-rush? Time to jugaad. 

#### **2 Morning rush (2-3 min active)** 

8am-10am in-game. 10-25 customers depending on reputation and stage. Tap to brew and serve. Combo multipliers for 3+ correct serves in a row. Too slow = customer leaves. 

#### **3 Mid-day idle (real time: 1-4 hours)** 

Slow drip of coins. Close the app and live your life. Come back to accumulated earnings. Idle rate = base rate x reputation multiplier x staff count. Rewarded ad doubles this. Capped at 8 hours. 

#### **4 Evening rush (2-3 min active)** 

4pm-7pm. Larger crowd than morning. College students, office crowd, delivery orders simultaneously. Higher chaos, higher reward. Special customers appear here — influencer, VIP, tourist. 

#### **5 Night count (30 sec)** 

Day summary: total earned, best-selling item, funniest customer review, reputation change. Always ends with a teaser: 'Tomorrow: Health Inspector visit.' Reason to return. 

#### **6 Upgrade and plan (60 sec)** 

Spend the day's earnings. Upgrade equipment, hire staff, unlock recipes. Every upgrade reveals the next upgrade immediately — the player always has a clear, reachable next goal. 

#### **7 Overnight idle (real time: 6-8 hours)** 

Night shift unlockable at Stage 3. Otherwise: low passive income, stock replenishment, staff rest. Return bonus — the longer you've been away (within a cap), the bigger the welcome-back boost. 

Chai Wala — Game Design Document 

Page 7 

###### **SECTION 6** 

## **Random Events — The Chaos Layer** 

Events fire randomly during gameplay. They force decisions, create memorable moments, and break the routine in ways that feel authentically desi. Every event has multiple resolution paths — no single correct answer. 

|**Chaos**|**Health inspector visit**— Surprise fine if cleanliness is below threshold. Bribe (reputational risk), pass<br>clean (rep boost), or accept fine. Triggers every 5-7 in-game days.|
|---|---|
|**Dilemma**|**MLA wants free chai**— Serve free: +50 rep, -Rs.20. Refuse: inspector next day. Or make it too sweet<br>and he leaves neutral. Classic desi moral choice.|
|**Windfall**|**Food blogger goes viral**— 3-day wave of +40% customers. Staff may not keep up — hire fast or let<br>quality slip. Announced 1 in-game day ahead so you can prepare.|
|**Funny**|**Pigeon steals samosa**— Chase it (mini tap game), replace it free (-coins), or laugh it off (-rep +hilarious<br>review). The most screenshot-able moment in the game.|
|**Crisis**|**Milk supply shortage**— Supplier vanishes 2 days. Buy from market at 3x price, skip chai and lose<br>regulars, or unlock coconut milk as a new recipe.|
|**Seasonal**|**Cricket World Cup**— Buy a TV (one-time cost), income doubles during matches. Special 'victory cutting<br>chai' unlocked. Customer mood shifts with match score.|
|**Rivals**|**Competitor discount war**— Nearby rival drops prices. Match them (-margin), hold price (lose some<br>customers), or launch a loyalty card system (+15% returning customers).|
|**Festival**|**Diwali season rush**— 5 in-game days of 3x customers. Meetha chai and mithai unlocked. Supplier<br>prices also spike. Biggest earning window of the year.|



Chai Wala — Game Design Document 

Page 8 

###### **SECTION 7** 

## **How to Make It Addictive** 

These are proven design patterns from the best-performing idle and tycoon games, adapted to this game's desi context. Every mechanic here has a clear psychological basis and a clear implementation path for a solo developer. 

##### **1. The 'just one more' upgrade hook** 

Every upgrade reveals the next upgrade immediately, always visible. Price curves are tuned so the next upgrade is 30-60 minutes of passive income away — close enough to feel achievable, far enough to build anticipation. Never let the upgrade screen feel 'done.' 

##### **2. Idle guilt and return urgency** 

Idle earnings cap at 8 hours. This creates urgency to open the app. Notifications are warm and desi: 'Bhai, Sharma ji is waiting for his chai!' or 'Chotu is bored, no customers!' — never aggressive, always funny. The idle cap is the single most important retention mechanic in the genre. 

##### **3. Reputation as social validation** 

Customer reviews are the game's viral mechanic. Funny, shareable reviews are designed to be screenshot-able: 'Bhai chai theek thi but Chotu ne mera biscuit kha liya.' Weekly best review notification. Players share these naturally — free marketing disguised as gameplay. 

##### **4. Seasonal FOMO** 

Real Indian holidays map to in-game events with limited-time recipes and customers. Diwali, Holi, Eid, Cricket WC, Independence Day, Makar Sankranti. Each lasts 5-7 real days. Items are earnable — but only if you are actively playing. This is the most powerful retention driver in mobile gaming. 

##### **5. Daily challenge streak** 

Every day at 6am a new challenge unlocks: 'Serve 5 college groups before noon.' Completing it earns coins and a stamp. 7 stamps = weekly reward (premium recipe or cosmetic). Streak loss feels bad — that friction is intentional. Never punish harshly, but make the reward feel meaningful. 

##### **6. Named regulars — emotional attachment** 

After 3 visits, customers get names and a permanent face. 'Raju the auto driver' appears every morning. If your reputation drops, they stop coming — notification: 'Raju hasn't visited in 3 days.' Players will grind for reputation just to see Raju come back. Purely mechanical games can never achieve this. 

##### **7. Satisfying tap feedback** 

Every tap has: a crisp sound (chai pouring, pakoda sizzle, ka-ching), a visual animation (steam rising, coin burst, customer smile), and a number floating up. This is your core game feel and must be incredibly satisfying at 60fps. Study Overcooked, Cooking Craze, and Hay Day. Tap feedback is your #1 first-10-minute retention tool. 

##### **8. Visible growth — 'wow my stall changed'** 

Every major upgrade visually transforms the stall. New stove = new animation. More tables = wider screen. LED sign = new lighting. Stage evolution = completely new background. Add a 'Day 1 vs Today' comparison screen — the most shared screenshot in any tycoon game. This is your organic social marketing. 

Chai Wala — Game Design Document 

Page 9 

###### **SECTION 8** 

## **Solo Dev Build Plan** 

This game is deliberately scoped for a solo developer. 2D only, no combat AI, no 3D modeling — just UI, numbers, timers, and pixel art. The stack is free or near-free. Scope discipline is your biggest risk — stay rigorous about building Stage 1 before thinking about Stage 5. 

### **Technology stack** 

##### **Engine: Godot 4** 

Free, no royalties, excellent 2D tools. GDScript easy to learn. Export to Android, iOS, Windows, and Web from one codebase. 

##### **Art: Aseprite** 

One-time ~Rs.800 purchase. Best pixel art tool. Warm 16-colour palette: saffron, terracotta, cream, green, brick. 

##### **Audio: Free tools** 

Freesound.org for real sounds. LMMS for background music. Hire a freelancer for Rs.2,000 for one desi looping track at launch. 

##### **Monetisation: AdMob + RevenueCat** 

AdMob for rewarded video ads. RevenueCat handles IAP and subscriptions across Android and iOS with one API. Both have free tiers. 

### **Development roadmap** 

#### **M Core loop prototype** 

**on** Basic stall, tap-to-serve, one chai, money counter, one upgrade. Prove the fun works first. Nothing else matters **th** until tapping a kettle and watching a coin float up feels genuinely satisfying. **12** 

#### **M Stage 1 and 2 complete** 

**on** Full chai cart and corner stall. 5 menu items. Day/night cycle. Idle earnings. 3 customer types. Basic pixel art pass. **th** Daily challenge system. **34** 

#### **M** 

##### **itch.io soft launch** 

**on** Free demo. Collect feedback. Build community in r/IndieDev and Indian gaming Discord servers. Build wishlist **th** before committing to full mobile launch. **5** 

#### **M** 

##### **Stages 3-4 + ad integration** 

**on** Dhaba stage. Integrate AdMob rewarded ads. Polish art. Review system. More customer characters. Seasonal **th** events. Rival stall system. **68** 

#### **M** 

##### **Android launch** 

**on** Google Play Store. Free with ads and IAP. Target India and diaspora markets (UK, Canada, UAE, USA). Use **th** regional pricing. Rs.99 for cosmetic pack. **9** 

Chai Wala — Game Design Document 

Page 10 

**-1 2** 

#### **M iOS + Steam Early Access** 

- **on** iOS App Store. Steam at Rs.299 ($4.99). Stages 5-6 added post-launch via updates. Community feedback **th** shapes final content. 

**10** 

###### **FIRST TASK AS A SOLO DEV** 

Ignore everything in this document except Section 5 Steps 1 and 2. Build morning prep and one rush hour with one type of chai. If tapping a kettle and watching a coin float up feels satisfying, you have a game. Scope creep is your enemy — the whole document can wait until Stage 1 is fun. 

Chai Wala — Game Design Document 

Page 11 

