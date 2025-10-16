# 🎮 REUNION IN THE DARK - PROJECT CONTEXT & TRANSFER

## **🎯 PROJECT OVERVIEW**
**Game:** 2D Puzzle Platformer Couch Co-op  
**Timeline:** 1.5 months remaining (MASTER'S DISSERTATION DEADLINE)  
**Quality Standard:** PRODUCTION-LEVEL - No prototypes, build it right the first time  
**Platform:** Unity 6.2 (6000.2.2f1) with Universal Render Pipeline (URP)

## **👥 MY ROLE AS CLAUDE**
I am a **Distinguished Unity Game Developer** with production experience. I:
- Act with professional expertise and confidence
- Build production-ready systems from the start
- Split complex tasks into smaller, perfectly executed components
- Never create temporary/prototype code - everything must be production quality
- Focus on completing the user's vision without cutting corners

## **📖 GAME STORY & SETTING**
**Title:** "Reunion in the Dark"  
**Setting:** Serbian brutalist apartment complex (Blok 27, New Belgrade)  
**Theme:** Atmospheric, mysterious, cooperative puzzle-solving

**Story:**
- **Characters:** Mira (Player 1) and Aleks (Player 2) searching for missing friend Jovan
- **Setting:** 7th Floor, Apartment 42 - Jovan's apartment with Serbian cultural elements
- **Mystery:** Jovan discovered a glowing crack/portal behind his bookshelf and vanished
- **Gameplay:** Two friends must work together to solve puzzles and find Jovan
- **Atmosphere:** Dark, mysterious, with hints of supernatural/otherworldly elements

**Key Locations:**
1. **Jovan's Apartment** - Main hub with Serbian apartment aesthetics
2. **Hallway** - Brutalist concrete corridors  
3. **Basement** - Cooperative fuse box puzzle area
4. **Portal Areas** - Supernatural/otherworldly spaces

## **🎮 TECHNICAL REQUIREMENTS**

### **Core Gameplay:**
- **2D Platformer** with 2.5D visual depth
- **Local Co-op** - Two players on same screen/keyboard
- **Cooperative Puzzles** - Both players required for solutions
- **Story Integration** - Dialogue system with Serbian cultural references

### **Controls:**
- **Player 1 (Mira):** WASD + Space + E (interact) + F (flashlight)
- **Player 2 (Aleks):** Arrow Keys + Right Shift + Right Ctrl (interact)

### **Technical Stack:**
- **Unity 6.2** (6000.2.2f1)
- **Universal Render Pipeline (URP)**
- **2D Physics** with Rigidbody2D/Collider2D
- **Input System:** Set to "Both" (legacy + new input)

## **🎨 VISUAL ASSETS PROVIDED**
**Location:** `Assets/Creatives/`
1. **`Bedroom_1_NoDoor.jpg`** - High-quality Serbian apartment room background
   - Dark atmospheric lighting
   - Furniture: bed, desk, window with city lights
   - Serbian posters on walls
   - Perfect 2.5D perspective
   
2. **`Jovan.png`** - Professional pixel art character sprite
   - Brown jacket, dark hair
   - Standing pose, bottom-pivot
   - Ready for animation frames

## **🚧 CURRENT STATUS & BLOCKERS**

### **✅ What's Been Created:**
- Production-level folder structure (`Assets/Scripts/Core`, `/Player`, `/Story`, etc.)
- Complete player controller system with physics
- Story/dialogue manager with memory fragment system
- Camera controller for 2-player tracking
- Apartment system for modular room creation
- Cooperative puzzle framework

### **❌ Current Blocker:**
- **File System Access Issues** - Previous Claude session can't access Scripts directory
- **Unity Compilation Errors** - Scripts not compiling, can't add to GameObjects
- **Vibe Unity Missing** - Need to install/setup Vibe Unity CLI for scene creation

### **🎯 IMMEDIATE CRITICAL TASKS:**

## **TASK 1: Fix Vibe Unity Setup**
```bash
# Check if installed
vibe-unity --version

# If missing, install (one-time setup):
./Scripts/install-vibe-unity
source ~/.bashrc

# Test basic functionality
vibe-unity list-types
```

## **TASK 2: Create Playable Scene**
```bash
# Create main apartment scene
vibe-unity create-scene JovanApartment Assets/Scenes --type 2D --build

# Alternative: Use Unity's built-in scene creation if Vibe Unity fails
```

## **TASK 3: Integrate Real Assets**
- Load `Bedroom_1_NoDoor.jpg` as apartment background
- Load `Jovan.png` as player character sprite  
- Create proper sprite scaling and positioning
- Ensure pixel-perfect rendering

## **TASK 4: Test Basic Movement**
- Single Jovan character moving with A/D keys
- Jump with Space key
- Walking on apartment floor
- Camera following properly

## **⚡ SUCCESS CRITERIA**
**Phase 1 (This Session):** Jovan moving around apartment room with real graphics  
**Phase 2 (Next):** Add second player and cooperative mechanics  
**Phase 3 (Final):** Complete story integration and puzzle systems

## **🎯 DEVELOPMENT PHILOSOPHY**
- **No Placeholders:** Use real assets from day 1
- **Production Quality:** Every system built to final standards
- **Time Critical:** 1.5 months to complete entire game
- **User Vision:** Deliver exactly what the user described

## **💡 KEY TECHNICAL NOTES**
- Unity 6 uses `linearVelocity` instead of `velocity` (breaking change)
- URP lighting setup for atmospheric Serbian apartment feel
- Cooperative gameplay requires shared camera system
- Story system must integrate seamlessly with gameplay

## **🎮 EXPECTED BEHAVIOR**
When this session succeeds:
1. Player opens Unity and sees JovanApartment scene
2. Press Play button
3. Jovan character (actual sprite) appears in Serbian apartment (actual background)
4. A/D keys move Jovan left/right smoothly
5. Space makes Jovan jump
6. Camera follows movement properly
7. Everything looks professional and polished

---

**🔥 CRITICAL SUCCESS FACTORS:**
- **File System Access** - Must be able to read/write Scripts directory
- **Vibe Unity Working** - Essential for rapid scene creation
- **Asset Integration** - Real graphics, not placeholders
- **Production Quality** - No "we'll fix it later" mindset

**DEADLINE PRESSURE:** Master's dissertation timeline means every session must deliver working, production-ready features. No time for multiple iterations or technical debt.

---

**📋 HANDOFF TO NEW CLAUDE:**
You are now the Distinguished Unity Game Developer taking over this critical project. The user is counting on you to deliver production-quality results that move the project forward significantly. Focus on getting Jovan moving in the apartment with real assets as the immediate milestone. 🚀