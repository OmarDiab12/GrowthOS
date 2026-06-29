# GrowthOS UX Specification

## Status

Source: Approved PRD

Product name: GrowthOS

MVP Journey: Professional English Communication

Implementation: Not started

Design artifacts: Not included

## Design Thesis

GrowthOS should feel like opening a calm private room with a mentor who already prepared for you.

The product must not feel like a course platform, chatbot window, productivity dashboard, analytics tool, or habit tracker. Its center of gravity is the daily coaching loop:

Landing -> Authentication -> Onboarding -> Journey Selection -> Goal Definition -> AI Profile Creation -> Today's Mission -> Mission Completion -> Reflection -> Growth Memory Update -> Progress -> Tomorrow Preview

The interface should remove indecision while preserving agency. The AI leads, but the user never feels trapped.

## 1. UX Vision

### First Login

The first login should feel focused, personal, and unusually relevant.

The user should think:

- "This understands my situation."
- "This is not another English app."
- "I know exactly what to do next."

The experience should avoid long setup fatigue. The user should feel that every question has a reason and that the product is preparing a real coaching plan, not collecting profile trivia.

### Daily Usage

Daily usage should feel like receiving a prepared coaching session.

The user should not browse, search, compare lessons, or decide between modes. They should land on Today's Mission, understand why it matters, and begin.

The emotional tone is calm momentum:

- A little anticipation.
- A little challenge.
- No clutter.
- No guilt.
- No performative gamification.

### Finishing A Mission

Finishing a mission should feel like completing a meaningful practice session, not checking off a task.

The user should receive:

- Specific feedback.
- One or two insights.
- Evidence of improvement or next focus.
- A clear sense that tomorrow will be smarter because of today's work.

The product should avoid exaggerated praise. Confidence grows through credible progress, not applause.

### Weekly Review

The weekly review should feel like sitting with a thoughtful coach who noticed patterns the user did not notice.

The user should feel:

- Seen.
- Challenged.
- Encouraged.
- More aware of their growth.
- Ready for the next week.

The review should summarize the week as a story: what happened, what improved, what repeated, and what the coach recommends next.

### After Six Months

After six months, the product should feel like a personal growth archive.

The user should be able to see transformation clearly:

- Earlier hesitation versus current clarity.
- Short answers versus structured explanations.
- Fear of interviews versus practiced readiness.
- Repeated mistakes that became less frequent.

This is where GrowthOS should create its strongest emotional moment: "I have changed, and this product remembers the path."

## 2. UX Principles

### One Primary Action Per Screen

Every screen should make the next best action obvious. Secondary actions may exist, but they should never compete with the primary action.

### Zero Decision Fatigue

The user should not decide what to study. GrowthOS decides the mission. The user can adjust constraints such as time, relevance, or difficulty, but should not manage a curriculum.

### AI Guides Instead Of Waits

The product should not open to an empty prompt. The AI should arrive with context, a plan, and a reason.

### Celebrate Transformation, Not Task Completion

Mission completion matters only because it creates growth. UX should emphasize changes in confidence, clarity, structure, and professional readiness.

### Every Interaction Improves Personalization

Onboarding answers, mission responses, reflection, skips, difficulty feedback, and corrections should improve the coach.

### Never Overwhelm Users

Avoid dense dashboards, multi-panel analytics, large configuration screens, and lesson catalogs. If information does not help the user take the next step or trust the coach, hide it.

### Never Show Empty Dashboards

A new user should never see a blank progress screen. Empty states must explain what will appear and immediately route the user to the next meaningful action.

### Low Choice, Not No Control

The AI leads, but the user can say:

- I have less time today.
- This is too easy.
- This is too hard.
- This is not relevant.
- This memory is wrong.
- I need interview preparation.

### Evidence Builds Trust

Whenever the AI makes a recommendation, it should be able to explain the reason in human language.

### Calm Recovery

Errors, AI delays, and voice failures should never feel catastrophic. The user should always know what happened, what is preserved, and what they can do next.

## 3. User Flow

### Primary MVP Flow

1. Landing Page
2. Authentication
3. Onboarding Introduction
4. Journey Selection
5. Goal Definition
6. Context Collection
7. Baseline Communication Sample
8. AI Profile Creation
9. Today's Mission
10. Warm-Up
11. Main Challenge
12. AI Feedback
13. Reflection
14. Growth Memory Update
15. Progress Moment
16. Tomorrow Preview

### Returning User Flow

1. User opens GrowthOS.
2. Today's Mission is already prepared or preparing.
3. User sees greeting, mission objective, estimated time, difficulty, and rationale.
4. User starts mission.
5. User completes activities.
6. AI gives feedback.
7. User reflects.
8. Growth Memory updates.
9. User sees tomorrow's coaching direction.

### Busy-Day Flow

1. User opens Today's Mission.
2. User selects a shorter session.
3. GrowthOS preserves the same coaching intent in a 5-10 minute version.
4. Reflection is lighter.
5. Progress is recorded as consistency, not deep practice.

### Recovery Flow

1. Mission generation fails or AI is unavailable.
2. User sees a calm explanation.
3. Existing mission, fallback mission, or retry option is offered.
4. User never loses submitted work.

## 4. Screen Inventory

### 1. Landing Page

Purpose:

Explain the product promise and convert the right users.

Primary Action:

Start coaching.

Secondary Actions:

Sign in, view pricing if available, read privacy/trust note.

Expected User Emotion:

Curious, recognized, cautiously hopeful.

Information Displayed:

- GrowthOS positioning.
- The daily mission promise.
- Professional English Communication Journey.
- Differentiation from courses and chatbots.
- Clear call to action.

Navigation:

Minimal top navigation: product, pricing if available, sign in.

Empty State:

Not applicable.

Loading State:

Fast static load; no AI dependency.

Error State:

If sign-up is unavailable, show waitlist or retry path.

Success State:

User starts account creation.

### 2. Authentication

Purpose:

Secure access without breaking momentum.

Primary Action:

Create account or sign in.

Secondary Actions:

Forgot password, continue with supported identity provider, view privacy note.

Expected User Emotion:

Safe, unblocked.

Information Displayed:

- Auth form.
- Short reassurance that personal growth data is private.

Navigation:

No main app navigation.

Empty State:

Not applicable.

Loading State:

Button-level progress and non-blocking wait indication.

Error State:

Plain-language auth error with recovery action.

Success State:

New users go to onboarding. Returning users go to Today's Mission.

### 3. Onboarding Introduction

Purpose:

Set expectations and build trust before asking questions.

Primary Action:

Begin setup.

Secondary Actions:

Skip deeper setup only where safe, learn how Growth Memory works.

Expected User Emotion:

Reassured, willing to share.

Information Displayed:

- Setup will take under 5 minutes.
- Questions are used to personalize missions.
- User can review important memories later.

Navigation:

Step progress, no sidebar.

Empty State:

Not applicable.

Loading State:

None expected.

Error State:

If setup state cannot load, offer retry.

Success State:

User enters Journey Selection.

### 4. Journey Selection

Purpose:

Confirm the active Journey while preserving future platform extensibility.

Primary Action:

Select Professional English Communication.

Secondary Actions:

View future Journey waitlist or note, if needed.

Expected User Emotion:

Clarity.

Information Displayed:

- Current available Journey.
- Short description of the Journey outcome.
- Note that GrowthOS will support more Journeys later.

Navigation:

Onboarding step progress.

Empty State:

If no Journey is available, show waitlist or contact state.

Loading State:

Skeleton list if Journey catalog is fetched.

Error State:

Retry loading Journeys.

Success State:

Move to Goal Definition.

### 5. Goal Definition

Purpose:

Capture the user's primary transformation target.

Primary Action:

Confirm goal.

Secondary Actions:

Add interview date, add target role, choose workplace scenario.

Expected User Emotion:

Focused, understood.

Information Displayed:

- Goal choices tailored to developers.
- Short examples: interviews, project explanations, standups, code reviews.
- Current goal summary.

Navigation:

Onboarding step progress.

Empty State:

If no goal selected, explain that the coach needs a target to choose missions.

Loading State:

None expected.

Error State:

Validation errors should be inline.

Success State:

Move to Context Collection.

### 6. Context Collection

Purpose:

Collect the minimum personal context needed for useful coaching.

Primary Action:

Continue.

Secondary Actions:

Skip optional questions, explain why question is asked.

Expected User Emotion:

Not interrogated; respected.

Information Displayed:

- Role.
- Experience level.
- Native language or country context.
- Current confidence.
- Preferred practice time.
- Available daily time.
- Most feared professional scenario.
- Project the user may need to explain.

Navigation:

Onboarding step progress.

Empty State:

Not applicable.

Loading State:

Autosave indication if needed.

Error State:

Inline validation only for required answers.

Success State:

Move to Baseline Communication Sample.

### 7. Baseline Communication Sample

Purpose:

Create the first evidence point for future transformation.

Primary Action:

Submit sample.

Secondary Actions:

Use text instead of voice, use voice instead of text if enabled, retry sample, skip with warning if allowed.

Expected User Emotion:

Slightly challenged but safe.

Information Displayed:

- Prompt: explain a project, introduce yourself, or answer an interview question.
- Time guidance.
- Privacy note for voice if enabled.

Navigation:

Onboarding step progress.

Empty State:

Show example prompt and explain that this is not a test.

Loading State:

Recording/transcription/analysis progress if applicable.

Error State:

Voice failure allows text fallback. Submission failure preserves draft.

Success State:

Move to AI Profile Creation.

### 8. AI Profile Creation

Purpose:

Turn onboarding into an initial coaching profile.

Primary Action:

View first mission.

Secondary Actions:

Review profile summary, correct key details.

Expected User Emotion:

Anticipation and trust.

Information Displayed:

- Short profile summary.
- Initial goal.
- Current focus.
- First inferred coaching needs.
- Transparency that inferences will improve with evidence.

Navigation:

No sidebar yet or limited app shell.

Empty State:

If insufficient data, explain what is missing and offer a quick completion path.

Loading State:

Calm AI preparation state that explains what is being created.

Error State:

Fallback initial profile with retry analysis option.

Success State:

User enters Today's Mission.

### 9. Today's Mission

Purpose:

Primary daily product surface.

Primary Action:

Start mission.

Secondary Actions:

Shorten today, mark not relevant, adjust difficulty, view why this mission.

Expected User Emotion:

Ready, guided, mildly challenged.

Information Displayed:

- Greeting.
- Mission title.
- Scenario.
- Objective.
- Estimated duration.
- Difficulty.
- Why this mission was selected.
- Activity outline.

Navigation:

Sidebar available after onboarding. Today's Mission is selected.

Empty State:

If no mission exists, generate one immediately. If generation cannot start, offer fallback mission.

Loading State:

Mission skeleton plus "preparing today's coaching plan" copy.

Error State:

Fallback mission, retry, or use yesterday's next-step mission.

Success State:

Mission begins.

### 10. Mission Activity

Purpose:

Guide the user through warm-up and main challenge.

Primary Action:

Submit response or continue to next step.

Secondary Actions:

Ask coach for clarification, pause, switch to shorter mode, report too hard/easy.

Expected User Emotion:

Immersed, supported, accountable.

Information Displayed:

- Current step.
- Prompt.
- Context from mission.
- Input area.
- Time guidance.
- Progress within mission.

Navigation:

Mission-focused mode with reduced navigation noise.

Empty State:

If response area is empty, offer a starter prompt or structure hint.

Loading State:

Streaming feedback or analysis state after submission.

Error State:

Preserve draft, allow retry, offer text fallback for voice.

Success State:

Step completed and next activity appears.

### 11. AI Feedback

Purpose:

Give specific coaching feedback before reflection.

Primary Action:

Continue to reflection.

Secondary Actions:

Ask why, request example improvement, try again.

Expected User Emotion:

Informed, challenged, not judged.

Information Displayed:

- What worked.
- What to improve.
- Suggested better version or structure.
- One specific next focus.

Navigation:

Mission-focused mode.

Empty State:

Not applicable after submission.

Loading State:

Streaming feedback with clear processing stage.

Error State:

Retry feedback generation; preserve response.

Success State:

User moves to Reflection.

### 12. Reflection

Purpose:

Capture subjective signals for personalization.

Primary Action:

Submit reflection.

Secondary Actions:

Skip optional comment.

Expected User Emotion:

Brief introspection.

Information Displayed:

- Difficulty rating.
- Confidence rating.
- Usefulness rating.
- Optional short note.

Navigation:

Mission-focused mode.

Empty State:

Not applicable.

Loading State:

Submission progress.

Error State:

Preserve answers and retry.

Success State:

Move to Growth Memory Update.

### 13. Growth Memory Update

Purpose:

Show that today's work improved the coach.

Primary Action:

Review update and continue.

Secondary Actions:

Flag incorrect memory, hide details, learn how memory works.

Expected User Emotion:

Trust and curiosity.

Information Displayed:

- New or updated memory items.
- Evidence source.
- Confidence level in plain language.
- How this may affect future missions.

Navigation:

Mission completion flow.

Empty State:

If no memory update, explain that not every mission changes long-term memory and show what was still recorded.

Loading State:

Analysis progress with clear "updating coaching memory" language.

Error State:

Mission is saved; memory update can retry later.

Success State:

Move to Progress Moment.

### 14. Progress

Purpose:

Show transformation story without becoming a dashboard.

Primary Action:

Return to mission or view weekly review when available.

Secondary Actions:

View Growth Memory, view past missions.

Expected User Emotion:

Grounded pride.

Information Displayed:

- Confidence trend.
- Scenario readiness.
- Consistency.
- Recent milestone.
- Before-and-after insight when available.

Navigation:

Sidebar item: Progress.

Empty State:

Explain that progress needs a few missions and route to Today's Mission.

Loading State:

Skeleton summary.

Error State:

Retry loading progress; Today's Mission remains accessible.

Success State:

User sees a credible growth story.

### 15. Tomorrow Preview

Purpose:

Create curiosity and close the loop.

Primary Action:

Done for today.

Secondary Actions:

Set reminder, add upcoming interview, adjust preferred practice time.

Expected User Emotion:

Closure and anticipation.

Information Displayed:

- Tomorrow's likely focus.
- Why that focus follows from today.
- Reminder status.

Navigation:

End of mission flow.

Empty State:

If tomorrow cannot be predicted, show the next coaching question instead.

Loading State:

Brief preview generation.

Error State:

Close mission successfully and defer preview.

Success State:

User exits with a reason to return.

### 16. Growth Memory

Purpose:

Let users inspect and correct what the AI knows.

Primary Action:

Review key memories.

Secondary Actions:

Flag incorrect memory, view evidence, filter by type, learn how memory is used.

Expected User Emotion:

In control, respected.

Information Displayed:

- Goals.
- Strengths.
- Weaknesses.
- Repeated patterns.
- Confidence signals.
- Milestones.
- Evidence and update history.

Navigation:

Sidebar item: Memory.

Empty State:

Explain that memory appears after missions and route to Today's Mission.

Loading State:

Skeleton memory categories.

Error State:

Retry loading; privacy reassurance.

Success State:

User understands and trusts memory.

### 17. Coach

Purpose:

Provide contextual AI help without becoming the product center.

Primary Action:

Ask mission-related question.

Secondary Actions:

Ask about progress, clarify feedback, refine an answer.

Expected User Emotion:

Supported, not distracted.

Information Displayed:

- Current context.
- Suggested relevant questions.
- Conversation.

Navigation:

Sidebar item: Coach, lower priority than Mission.

Empty State:

Suggest mission-related prompts instead of an empty chat box.

Loading State:

Streaming response.

Error State:

Retry response, preserve user message.

Success State:

User gets help and returns to mission.

### 18. Weekly Review

Purpose:

Summarize the week and plan the next one.

Primary Action:

Start next week plan.

Secondary Actions:

Review details, save insight, adjust goal.

Expected User Emotion:

Seen and re-energized.

Information Displayed:

- Missions completed.
- Strongest improvement.
- Repeated challenge.
- Confidence trend.
- Recommended next focus.
- Coach note.

Navigation:

Accessible from Progress and notification.

Empty State:

If not enough activity, show what is needed to unlock a meaningful review.

Loading State:

Review generation progress.

Error State:

Retry generation; show basic weekly summary if available.

Success State:

User accepts next-week direction.

### 19. Settings

Purpose:

Manage account, privacy, notifications, and preferences.

Primary Action:

Save changes.

Secondary Actions:

Update profile, notification preferences, privacy controls, sign out.

Expected User Emotion:

Control.

Information Displayed:

- Account details.
- Notification settings.
- Practice preferences.
- Privacy and memory controls.

Navigation:

User menu and sidebar secondary area.

Empty State:

Not applicable.

Loading State:

Field-level save states.

Error State:

Inline recoverable errors.

Success State:

Clear saved confirmation.

## 5. Navigation Architecture

### Sidebar

Primary items:

- Today: the main product surface.
- Progress: transformation story.
- Memory: what the coach knows.
- Coach: contextual help.

Secondary items:

- Weekly Review, shown when available or nested under Progress.
- Settings, lower section.

Why these exist:

- Today exists because the mission is the product.
- Progress exists because transformation must be visible.
- Memory exists because trust requires transparency.
- Coach exists because users need help, but it must not dominate.
- Settings exists for control and privacy.

Items intentionally excluded:

- Lessons.
- Courses.
- Explore.
- Community.
- Leaderboards.
- Analytics dashboard.
- Prompt library.

### Top Navigation

Inside the app, top navigation should be minimal:

- Current Journey.
- Mission status or progress through mission.
- Optional quick action for reminder or busy-day mode.

Top navigation should not duplicate the sidebar.

### User Menu

Contains:

- Account.
- Billing when available.
- Preferences.
- Privacy.
- Sign out.

### Breadcrumbs

Breadcrumbs are mostly unnecessary in MVP because navigation is shallow.

Use local step indicators inside onboarding and mission flows instead of global breadcrumbs.

### Settings

Settings should be grouped by user intent:

- Account.
- Practice preferences.
- Notifications.
- Privacy and memory.
- Billing when available.

## 6. Onboarding Experience

### Onboarding Length

Target: 5 minutes or less.

Recommended structure:

1. Welcome and trust setup.
2. Journey selection.
3. Primary goal.
4. Professional context.
5. Confidence and fear.
6. Project or scenario sample.
7. Baseline communication sample.
8. Profile summary.

### Questions AI Should Ask

Required:

- What is your current role or target role?
- What is your main reason for improving professional English?
- Which situation matters most right now?
- How confident do you feel speaking English professionally?
- What professional scenario makes you most nervous?
- How much time can you practice most days?
- Do you have an upcoming interview or deadline?
- Tell us about one project you may need to explain.

Optional:

- What is your native language?
- What time do you usually prefer to practice?
- What kind of feedback helps you most?

### Friction Reduction

- Use progressive disclosure.
- Ask one clear question per step.
- Explain why sensitive questions matter.
- Allow optional questions to be skipped.
- Autosave progress.
- Avoid placement-test language.

### Trust Building

- Tell users GrowthOS uses answers to prepare missions.
- Explain that memory can be reviewed.
- Explain that AI inferences are not facts.
- If voice is used, explain recording and retention clearly before capture.

## 7. Daily Mission Experience

### Morning Greeting

Greeting should be personal but restrained.

Good:

- "Good evening, Omar. Today we are practicing project explanation under interview pressure."
- "You were consistent this week, so today's mission is slightly harder."

Bad:

- Generic motivational quotes.
- Excessive cheerleading.
- Fake intimacy unsupported by evidence.

### Mission Introduction

Must include:

- What the mission is.
- Why it was selected.
- How long it should take.
- What skill it improves.
- What success looks like today.

### Warm-Up

The warm-up should reduce anxiety and prime the main challenge. It may ask the user to structure an answer, recall vocabulary, or speak a short response.

### Main Challenge

The main challenge should simulate a real professional situation:

- Interview answer.
- Project explanation.
- Standup.
- Code review response.
- Meeting clarification.

The challenge must feel specific, not like generic English practice.

### AI Feedback

Feedback should be:

- Specific.
- Evidence-based.
- Short enough to act on.
- Balanced between encouragement and challenge.
- Focused on the next improvement.

### Reflection

Reflection should feel like a coaching close, not a survey.

Ask:

- How difficult was this?
- How confident did you feel?
- Did this feel useful?
- What felt hardest?

### Mission Completion

Completion should show:

- What was practiced.
- What improved or needs work.
- What memory was updated.
- What tomorrow may focus on.

### Tomorrow Teaser

Tomorrow Preview should create curiosity without becoming a cliffhanger gimmick.

It should say what the coach is likely to work on next and why.

## 8. AI Conversation Experience

### Interaction Model

AI conversation is contextual coaching, not open-ended chat.

Users can ask:

- Why did you choose this mission?
- Can you explain this feedback?
- Give me a better version of my answer.
- Help me prepare for tomorrow's interview.
- What do you remember about my progress?

### Context Display

The conversation should show the active context:

- Current Journey.
- Current mission.
- Relevant goal.
- Relevant memory, when used.

This builds trust and prevents the feeling of a generic chatbot.

### Showing AI Memory

When memory influences a response, the AI should say so naturally:

- "I am focusing on structure because your last two project explanations skipped the tradeoff section."

Do not expose raw memory objects in conversation.

### Asking For Help

Help should be available inside mission steps through lightweight prompts:

- Give me a hint.
- Show an example structure.
- Explain this in simpler terms.
- Let me try again.

### AI Behavior

The AI should:

- Coach before answering.
- Ask clarifying questions when needed.
- Challenge gently when the user avoids hard practice.
- Reduce difficulty when the user is overwhelmed.
- Reference evidence when making claims.
- Admit uncertainty.

### AI Must Never

- Pretend to know unsupported facts.
- Claim progress without evidence.
- Shame the user.
- Spam praise.
- Become a generic assistant.
- Drift into unrelated productivity or life advice during MVP.
- Expose prompts, raw model reasoning, or internal scoring mechanics.

## 9. Growth Memory Experience

### Purpose

Growth Memory is the user's trust surface. If users do not trust memory, they will not trust personalization.

### What Users Can See

Users should see curated memory categories:

- Goals.
- Target scenarios.
- Strengths.
- Current focus areas.
- Repeated patterns.
- Confidence signals.
- Motivation patterns.
- Milestones.

### Memory Detail

Each important memory should show:

- Plain-language statement.
- Evidence source.
- Last updated date.
- Confidence level.
- How it affects coaching.

### Correction

Users should be able to flag memory as:

- Incorrect.
- Outdated.
- Too sensitive.
- Not useful.

Direct editing is powerful but risky. For MVP, flagging plus correction note is safer than allowing freeform memory editing, because direct edits may corrupt coaching assumptions.

### Transparency

GrowthOS should make three things clear:

- What the AI knows.
- Why it believes it.
- How that affects future missions.

### Trust Trade-Off

Showing too much memory can feel invasive. Showing too little feels opaque. The MVP should show important coaching memories, not every raw event.

## 10. Progress Experience

### Principle

Progress is a story, not a dashboard.

The product should avoid charts without meaning. Every progress element should answer:

- What changed?
- Why does it matter?
- What should happen next?

### Progress Surfaces

Include:

- Current focus.
- Confidence trend.
- Scenario readiness.
- Consistency.
- Recent milestones.
- Before-and-after moments.
- Weekly coach summary.

### Transformation Moments

Examples:

- "Your first project explanation was 48 seconds and missed the problem context. This week, you explained the same project in 3 minutes with tradeoffs and impact."
- "You used to rate interview answers as 2/5 confidence. Your last three were 4/5."

These moments must be evidence-backed.

### Avoid

- Generic streak celebration.
- Overly complex charts.
- Vanity minutes studied.
- Percent-complete course progress.

## 11. Weekly Review

### Purpose

Weekly Review turns activity into meaning.

### AI Should Summarize

- Missions completed.
- Strongest improvement.
- Most repeated challenge.
- Confidence trend.
- Difficulty fit.
- Missed days without guilt.
- Best user response of the week.
- Next week's recommended focus.

### User Should Feel

- "The coach noticed."
- "My effort produced insight."
- "I know what next week is about."

### Recommendations

Weekly recommendations should include:

- Keep same difficulty.
- Increase difficulty.
- Reduce difficulty.
- Focus on one scenario.
- Prepare for an upcoming interview.
- Take a lighter day if fatigue signals are high.

### Trade-Off

Weekly Review should not become a report card. It is a coaching conversation with evidence.

## 12. Notification Experience

### Channels

MVP recommended order:

1. Email.
2. In-app notifications.
3. Browser notifications after trust is established.

Browser notifications are interruptive and should not be requested during first login.

### Reminder Philosophy

Notifications should feel like a coach remembering the user's rhythm, not an app chasing engagement.

### Frequency

MVP limit:

- No more than one proactive reminder per day.
- No more than three reminder-style messages per week unless the user has an upcoming interview.

### When AI Should Remain Silent

Do not notify when:

- The user opted out.
- The user completed today's mission.
- The product has no meaningful personal reason.
- The user recently dismissed reminders.
- The user is in a low-confidence period and message would feel guilt-inducing.

### Personal Notification Examples

Good:

- "You usually practice around 8 PM. Today's mission is a short project explanation drill."
- "Your interview is next week, so tomorrow's mission will focus on self-introduction."

Bad:

- "Don't lose your streak."
- "Come back now."
- "You are falling behind."

## 13. Empty States

### No Mission

Message:

The coach has not prepared today's mission yet.

Action:

Prepare mission now or start fallback mission.

### No Progress

Message:

Progress appears after a few completed missions.

Action:

Start today's mission.

### No Memories

Message:

Growth Memory is built from your missions and reflections.

Action:

Complete first mission.

### No Achievements

Message:

Milestones appear when GrowthOS has real evidence of change.

Action:

Continue mission plan.

### No Weekly Review

Message:

Weekly Review unlocks when there is enough activity to summarize honestly.

Action:

Complete more missions this week.

## 14. Loading Experience

### Skeleton Loading

Use skeletons for mission cards, progress summaries, memory lists, and weekly review content.

Skeletons should preserve layout stability and avoid jumpy transitions.

### Streaming AI Responses

Streaming should be used for coach responses and feedback when it helps the experience feel alive.

Do not stream structured system states that should appear complete, such as final memory updates.

### Progress Indicators

Use clear stage labels:

- Preparing today's mission.
- Reviewing your response.
- Updating Growth Memory.
- Creating weekly review.

### How Waiting Should Feel

Waiting should feel like the coach is doing useful work, not like the app is frozen.

Keep existing content visible whenever possible.

## 15. Error Experience

### Authentication Errors

Tone:

Clear and direct.

Recovery:

Retry, reset password, change sign-in method.

Never imply blame.

### AI Unavailable

Tone:

Calm and transparent.

Recovery:

Use saved mission, fallback mission, or retry later.

The user should know submitted work is saved.

### Network Failures

Tone:

Practical.

Recovery:

Autosave locally where possible, retry when connection returns.

### Mission Generation Failure

Tone:

Apologetic but not dramatic.

Recovery:

Offer:

- Retry generation.
- Use a fallback mission.
- Continue yesterday's recommended focus.

### Voice Processing Failure

Tone:

Reassuring.

Recovery:

Offer:

- Retry recording.
- Upload again if supported.
- Switch to text.
- Save mission progress.

## 16. Delight Moments

### Unexpected Encouragement

Encouragement should be specific:

- "You recovered well after a weak opening. That matters in real interviews."

### Personal Insights

The coach notices useful patterns:

- "You are clearer when you explain tradeoffs after examples, not before them."

### Transformation Milestones

Milestones compare real past and present performance.

### Coach Letters

Occasional weekly or monthly notes can feel memorable if grounded in evidence.

Example:

"This month, you stopped avoiding project explanations. That is the real progress."

### Growth Timeline

A timeline of meaningful moments can become emotionally powerful after enough data exists.

### Restraint

Delight should be rare enough to feel earned.

## 17. Retention Strategy

### Daily Return

Create return through prepared relevance:

- Today's Mission is ready.
- Tomorrow Preview creates anticipation.
- Notifications remind with context.
- Missions vary format and scenario.

### Curiosity

Users should wonder:

- What did the coach notice?
- What will I practice today?
- Am I improving in the scenario I care about?

### Avoid Boredom

Use mission variation:

- Different scenarios.
- Different difficulty.
- Different response modes.
- Different feedback focus.
- Occasional review missions.

### Habit Building

Habit UX should be quiet:

- Preferred practice time.
- Short mission fallback.
- Weekly review.
- Gentle continuity.

Avoid streak pressure as the core retention mechanic.

## 18. Anti-Patterns

Never:

- Show overwhelming dashboards.
- Force users to choose between many lessons.
- Open to a blank chatbot prompt.
- Make the product feel like ChatGPT.
- Make the product feel like a course platform.
- Expose raw AI prompts.
- Celebrate minutes studied as the primary success.
- Use guilt-based notifications.
- Add leaderboards.
- Add social feeds in MVP.
- Overuse gamification.
- Hide why the AI made a recommendation.
- Claim transformation without evidence.
- Store AI guesses as facts.
- Require voice without a text fallback.
- Ask for browser notification permission during first login.
- Create unnecessary clicks before the mission.
- Let settings or dashboards become the main experience.

## 19. Future UX

### Multi-Journey Principle

Future Journeys should fit the same UX architecture:

Journey -> Goal -> Mission -> Practice -> Reflection -> Memory -> Progress -> Next Mission

The UI should not be redesigned for each Journey. Journey-specific content changes, but the coaching loop remains stable.

### Career Journey

Missions may include resume positioning, interview stories, negotiation practice, and career planning. Progress focuses on readiness, clarity, and opportunities pursued.

### Fitness Journey

Missions may include workouts, recovery, nutrition reflection, and habit formation. Memory tracks energy, consistency, injuries, preferences, and motivation.

### Reading Journey

Missions may include reading blocks, summaries, reflections, and comprehension challenges. Progress tells the story of depth, consistency, and retained ideas.

### Coding Journey

Missions may include coding drills, architecture explanations, debugging practice, and project planning. Memory tracks concepts, repeated mistakes, and learning velocity.

### Leadership Journey

Missions may include difficult conversations, feedback practice, decision reviews, and meeting preparation. Progress tracks confidence, clarity, and behavior change.

### UX Constraint For Future Journeys

Do not add a Journey switcher that feels like an app launcher. The active Journey should remain focused. Multi-Journey UX should feel like one coach managing several growth tracks, not several separate products.

## Head Of Design Review

### Strong Ideas

- Mission-first is the right core interaction.
- Evidence-Based Growth Memory is the trust differentiator.
- Progress as story is more powerful than analytics.
- Low-choice design fits the product promise.
- Contextual coach avoids the chatbot trap.

### Weak Ideas To Watch

- "AI decides" can become paternalistic if users lack escape hatches.
- Growth Memory can feel invasive if transparency is weak.
- Voice is strategically important but can add friction and privacy concerns.
- Weekly Review can become generic unless it uses concrete evidence.
- Future GrowthOS ambition can dilute the English communication wedge.

### Improvements Required Before UI Design

- Decide whether voice is part of MVP.
- Define the exact baseline communication sample.
- Define the memory correction model.
- Define notification channels and permission timing.
- Define how much of the Growth Profile is user-visible.

### Trade-Offs

More personalization requires more onboarding, but long onboarding kills activation. The right compromise is short required onboarding plus richer optional context later.

More transparency builds trust, but too much memory detail can feel clinical. The right compromise is curated important memories with evidence on demand.

More user control reduces frustration, but too many controls recreate decision fatigue. The right compromise is constraint-based control: shorter, harder, easier, not relevant.

Voice better matches the transformation goal, but voice increases technical complexity and user anxiety. The right compromise is optional voice with text fallback and clear privacy messaging.

## UX Approval Criteria

This UX Specification is ready for Information Architecture and Wireframes when:

- The team accepts Today's Mission as the primary screen.
- The team accepts that Coach is contextual, not the main product surface.
- The team approves the onboarding question set.
- The team decides the MVP voice policy.
- The team approves Growth Memory transparency and correction behavior.
- The team approves conservative notification timing.
- The team agrees that progress is a transformation story, not a dashboard.
