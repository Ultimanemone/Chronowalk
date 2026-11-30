## 1. Introduction
##### 1.1. Project Background
##### 1.2. Motivation
##### 1.3. Project Challenges
##### 1.4. Project Objectives
##### 1.5. Project Scope
##### 1.6. Development Approach and Report Organization

## 2. Related Works
##### 2.1. Time-Loop and Time-Manipulation Games
##### 2.2. Puzzle Game Design
##### 2.3. Action Recording and Replay
##### 2.4. State Management
##### 2.5. Level Representation and Creation
##### 2.6. Comparison with the proposed Game

## 3. Implementation
##### 3.1. Overall Game Architecture
##### 3.2. Gameplay System
##### 3.3. Action Recording System
##### 3.4. Ghost Replay System
##### 3.5. Room Reset and State Management
##### 3.6. Puzzle Interaction System
##### 3.7. Level Data and Level Loading
##### 3.8. Level Creation Tool
##### 3.9. Puzzle and Level Design

## 4. Deployment and Reevaluation
##### 4.1. Prototype Deployment
  - State the Unity version, target platform, build configuration, and how to launch the prototype; include only details verified from the project.
  - Present the player flow: main menu (Start and Quit), level selector, and entry into a level. Explain the basic progressive unlock rule if it is implemented.
  - Show the in-level interface and the visible controls for the objective, turn allowance, loop ending, restarting, and deleting the latest ghost, as applicable.
  - Include screenshots of the menus and representative gameplay, with captions explaining what each view demonstrates.
##### 4.2. Testing
  - Describe the test environment, test method, and the build or source revision tested.
  - Organize functional checks by feature: movement and turn limits; action recording and ghost replay; room reset and loop deletion; object interactions; level completion and restart; level selection and unlocks.
  - For each check, report the setup, expected behaviour, observed result, and pass/fail status. Add a compact results table and supporting screenshots or logs where useful.
  - Report only tests actually performed and measurements actually collected; do not invent counts, success rates, or performance figures.
##### 4.3. Gameplay Evaluation
  - Explain how the puzzle rooms introduce and combine the mechanics, and what evidence will be used to judge whether their objectives and rules are understandable.
  - Summarize observed playthroughs or feedback about turn limits, ghost behaviour, mechanism feedback, difficulty, and level progression.
  - Separate player observations from the authors' interpretation, and state the number and type of participants only if sessions were conducted.
##### 4.4. Technical Evaluation
  - Evaluate whether recorded actions replay consistently and whether resets restore the expected room and object states.
  - Review level loading and validation, menu-to-level transitions, and persistence of basic unlock progress, if implemented.
  - Include measured performance or compatibility results only when those checks have been run; describe the device and conditions.
##### 4.5. Limitations
  - Identify incomplete or simplified features against the Phase 1 objectives, such as the number of rooms, supported mechanisms, UI/settings, placeholder art, editor workflow, or progress saving.
  - Distinguish implemented limitations and observed defects from planned Phase 2 features. Do not present planned features as completed work.
##### 4.6. Reevaluation
  - Compare the original objectives with the implementation and evidence reported above.
  - State which objectives were achieved, partly achieved, or not achieved, and briefly explain the evidence and remaining gaps for each.
  - Summarize the most important design or implementation lessons that affect the next development phase.

## 5. Conclusion
##### 5.1. Project Summary
  - Restate the problem, the time-loop puzzle approach, and the prototype delivered in a concise overview.
##### 5.2. Achieved Objectives
  - Summarize completed objectives using evidence from the implementation and evaluation chapters; avoid introducing new results here.
##### 5.3. Uncompleted Objectives
  - List objectives that remain incomplete or only partly implemented, and explain their effect on the prototype's scope.
##### 5.4. Lessons Learned
  - Reflect on practical lessons from implementing and evaluating action recording, ghost replay, room resets, level design, UI, or testing.
##### 5.5. Future Development
  - Prioritize next steps, such as improving the level set and feedback, adding planned mechanisms or hazards, refining menus/settings and visual assets, and expanding progression or scoring.
  - Keep future work clearly separate from features already present in the Phase 1 build.
