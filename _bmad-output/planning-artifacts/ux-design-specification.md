---
stepsCompleted: ["Initialization", "Project Understanding", "Core User Experience", "Desired Emotional Response", "UX Pattern Analysis & Inspiration", "Design System Choice", "Defining Core Experience", "Visual Foundation", "Design Direction Choice", "User Journeys", "Component Strategy", "UX Patterns", "Responsive Design & Accessibility", "Completion"]
lastStep: 14
inputDocuments: 
  - "_bmad-output/planning-artifacts/prd.md"
  - "_bmad-output/planning-artifacts/architecture.md"
  - "_bmad-output/planning-artifacts/research/market-competitor-scale-2026-03-30.md"
---

# UX Design Specification: url_shortner

**Author:** Supun
**Date:** 2026-03-30

---

<!-- UX design content will be appended sequentially through collaborative workflow steps -->

## 1. Design Vision & Context

The **url_shortner** user experience is centered on **"Confidence in Every Click."** For internal HR personnel like Sarah, the experience must provide absolute confirmation of data sovereignty. For employees like David, the system must deliver a near-instant, branded, and trusted redirection.

### Core Design Principles

- **High-Trust Indicators**: Visual cues (badges, branded colors) that confirm the internal and secure nature of every link.
- **Enterprise-Grade Reliability**: A clean, balanced UI that conveys stability and professional data management.
- **SSO-Native Convenience**: Zero-friction authentication using organization identities.
- **Performance-First Feedback**: No "dead-air" during redirection; every interaction must feel responsive (targeting sub-50ms goals).

## 2. Project Understanding

### Executive Summary

The **url_shortner** project is an internal-only infrastructure tool designed to replace risky 3rd-party SaaS link shorteners. Its primary UX goal is to establish **Absolute Trust** between the organization's senders (HR) and recipients (Employees) while maintaining the highest levels of ISO-compliant auditability.

### Target Users

- **Sarah (The Sensitive Sender)**: An HR professional who needs to send payroll or performance links. She is highly risk-averse and needs constant visual confirmation that her data is "Staying Inside."
- **David (The Link Clicker)**: An employee who often hesitates to click shortened links. He needs to see branded, trusted domains that match the company's internal security guidelines.
- **Alex (The Silent Guardian)**: A SecOps professional who needs a "no-nonsense" dashboard to monitor traffic spikes and revoke access in real-time.

### Key Design Challenges

- **Phishing Anxiety**: Transforming the "short-link" pattern from a threat into a trusted organizational asset.
- **Bulk Utility at Scale**: Managing thousands of employee-specific tokens without visual clutter or risk of manual error.
- **Headless Confidence**: Ensuring that even though the redirection is instant, the sender feels 100% confident that the path is secure.

### Design Opportunities

- **The "Internal Trust" Badge**: A persistent visual indicator during link creation that validates the internal residency of the destination.
- **The "Kill Switch" Interaction**: A high-impact, high-feedback interaction that gives Alex instant confirmation that a threat has been neutralized.
- **Branded Shortcut Aliases**: Allowing custom human-readable links (e.g., `/benefits-2026`) to increase David’s click-through confidence.

## 3. Core User Experience

### Defining Experience

The core experience is **Link Fortification**. It transforms a raw, potentially risky internal destination into a trusted, branded, and audited organizational asset. High-trust is established the moment Sarah uploads her manifest and sees the "Residency Locked" badge across 5,000 rows.

### Platform Strategy

- **Primary Platform**: **Web (Desktop-First)**. The HR portal is optimized for keyboard precision, bulk CSV handling, and high-density audit-log management.
- **Mobile View**: A focused, responsive "Emergency View" for Alex (SecOps) to trigger the Kill Switch instantly from his phone if an alert spikes while he’s away from his desk.
- **Headless Engine**: The redirection itself is an "Invisible UI"—where the user experience is defined by the absolute absence of delay (sub-50ms).

### Effortless Interactions

- **Smart Bulk Processing**: Sarah should be able to drag-and-drop a CSV and have the system automatically infer department tags and mandatory 30-day expirations with zero configuration.
- **Zero-Credential SSO**: Absolute zero-friction entry using Microsoft Entra ID (OIDC); the system should feel like a native extension of the corporate environment.
- **Impactful Revocation**: A high-feedback "One-Click-to-Kill" pattern that provides instant visual confirmation that a token is dead globally.

### Critical Success Moments

- **The 2-Second Manifest**: Sarah sees 5,000 links generated, sharded, and validated in under two seconds.
- **The David Click**: An employee clicks a link and lands on their payroll page so quickly they never even see a "Redirecting..." page.
- **The Alex Save**: A high-feedback confirmation that a suspicious token has been successfully neutralized during a traffic anomaly.

### Experience Principles

- **Sovereignty First**: Every creation flow includes an explicit, non-intrusive "Internal Data residency" validation.
- **Zero-Latent Response**: The UI must mirror the speed of the .NET 8 backend—every button click and table filter must feel instantaneous.
- **Confidentiality by Default**: Link metadata (like sensitive destination URLs) is masked by default in the administrative UI until an authorized user performs a "Secure Reveal" action.

## 4. Desired Emotional Response

### Primary Emotional Goals

The primary goal is **Absolute Defensive Confidence.** Every user—whether they are creating, clicking, or revoking—must feel that the platform is 100% secure, sovereign, and "Official."

### Emotional Journey Mapping

- **Initial Entry (SSO)**: Feel **Recognized & Secure.** Immediate login via Entra ID means no password friction; Sarah feels like she’s already "inside" her workspace.
- **Creation Flow (Sarah)**: Feel **Empowered.** The bulk fortification process should make her feel highly efficient and responsible for protecting employee data.
- **The Redirection (David)**: Feel **Uninterrupted.** The sub-50ms speed means David feels a seamless, trusted transition from a communication (email/Teams) to the destination.
- **Revocation (Alex)**: Feel **Decisive.** Revoking a link must provide a visceral sense of "Threat Neutralized" without second-guessing if the cache has cleared.

### Micro-Emotions

- **Trust over Skepticism**: Achieved through branded domains (`links.internal/`) rather than generic public shortener tokens.
- **Clarity over Complexity**: Sarah should feel a sense of "Clean Governance" through intelligent defaults that remove the "Am I doing this right?" anxiety.
- **Confirmation over Mystery**: Explicit, easy-to-read status indicators (Active, Expired, Revoked) for every link in the management portal.

### Design Implications

- **Confidence → "Residency Locked" Visuals**: A persistent, subtle shield icon or "Internal Policy Applied" badge next to every link Sarah generates.
- **Trust → Corporate Brand Sync**: The portal must mirror the organization's primary design tokens (typography, professional color palette) to reinforce its "Official" status.
- **Decisiveness → High-Contrast Actions**: The Kill Switch should be high-contrast (Revoke Red) but transition into a definitive "Disabled" state instantly upon interaction via the optimistic UI pattern.

### Emotional Design Principles

- **Security as a Standard**: The most critical safety settings (expiration, access limits) are placed in the primary visual path, not hidden in "Advanced Settings."
- **Instantaneous Feedback**: To match our .NET 8 performance profile, every UI interaction (searching, filtering) must feel "pre-loaded" and instant.

## 2. Core User Experience

### 2.1 Defining Experience

The defining experience is **"Instant Fortification."** It’s the interaction where Sarah pastes an internal link and sees it visually "armor up"—gaining its sharded token, organizational branding, and compliance badges—before she even interacts with the settings. It should feel like the link was "born" inside the organization’s security perimeter.

### 2.2 User Mental Model

Sarah is moving from a mental model of "Sharing a Web Address" (risky/public) to **"Generating a Corporate Asset"** (governed/internal). The UI should reinforce the **"Safe Workspace"** metaphor, where the tool assumes everything is sensitive by default and handles the "Heavy Security" automatically.

### 2.3 Success Criteria

- **The "No-Box" Trust**: Sarah feels 100% confident without having to check extra "Security" or "Private" boxes; the UI confirms the residency and encryption status automatically.
- **Zero-Latency Morphs**: The link transformation (ShortCode generation) must feel like a physical, reactive change to the text, matching our sub-50ms performance goal.
- **Trust Ticks**: Immediate, background visual feedback that the destination is within the internal DNS and meets SSO requirements.

### 2.4 Novel UX Patterns

We will introduce **"Pre-Flight Validation Badging."** As Sarah pastes the URL, the system performs a non-blocking background check. Small, animated "Trust Ticks" appear next to the input field *before* she hits 'Create,' providing immediate confidence that the destination is ISO-compliant.

### 2.5 Experience Mechanics

1. **Initiation**: The main dashboard features a central, high-visibility **"Fortify Input"** that dominates the empty state.
2. **Interaction**: Upon pasting, the system initiates a "Fortification Sequence" (Sub-50ms) where parallel Citus sharding and encryption checks occur.
3. **Feedback**: The raw URL visually "condenses" into a branded internal link (`links.internal/...`) accompanied by a persistent **"Residency Locked"** seal.
4. **Completion**: Sarah is presented with high-efficiency **"Copy for Teams"** and **"Copy for Email"** buttons, which include slightly different metadata (like link previews) optimized for each platform.

## 8. Visual Design Foundation

### Color System

Our palette is anchored in **"Security Blue"** to convey stability and **"Policy Green"** to signal successful fortification. This isn't just about aesthetics; it’s about clear semantic feedback for Sarah and Alex.

- **Primary (Secure Blue)**: `hsl(217, 91%, 60%)` — Used for primary actions and navigating the "Safe Workspace."
- **Success (Policy Green)**: `hsl(142, 71%, 45%)` — Used exclusively for "Residency Locked" badges and valid link states.
- **Destructive (Revoke Red)**: `hsl(0, 84%, 60%)` — Reserved strictly for the Kill-Switch and revoked security states.
- **Surface (Registry Gray)**: `hsl(222, 15%, 15%)` — A deep, professional background for the management portal that reduces eye strain for HR power users.

### Typography System

- **Primary Typeface (Inter)**: Our high-performance "Workhorse" font. Chosen for its extreme legibility in high-density registries and small-font UI labels.
- **Monospace Typeface (JetBrains Mono)**: Used for displaying ShortCodes and encrypted metadata, ensuring that ambiguous characters (like 0 vs O) are crystal clear for audits.
- **Type Scale**: A **Minor Third (1.2)** scale ensures a stable, conservative hierarchy that feels appropriate for an infrastructure utility.

### Spacing & Layout Foundation

- **The 8px Registry**: All spacing—from padding to margins—is built on an **8px linear grid** to ensure mathematical consistency across our sharded data views.
- **Information Density**: The Management Portal uses a **Medium-High Density** layout, allowing Sarah to manage hundreds of links without excessive vertical scrolling.
- **Structural Framing**: We will use subtle, high-tint borders instead of heavy shadows to define boundaries, maintaining a "Clean-Room" aesthetic that feels modern and professional.

## 9. Design Direction Decision

### Design Directions Explored

We explored three primary visual directions:

1. **The Vault (01)**: Dark, high-security, and metadata-masked.
2. **The Clean Room (02)**: Light, high-productivity, and enterprise-grade.
3. **The Command Bridge (03)**: Live, observability-focused, and sec-heavy.

### Chosen Direction

We have selected **02. The Clean Room** (Light / High-Productivity) as our primary visual foundation.

### Design Rationale

- **HR Productivity**: Sarah needs to manage large volumes of links with zero friction. A light, airy, "Clean Room" aesthetic reduces cognitive load and makes bulk processing feel effortless.
- **Enterprise-Grade Professionalism**: The "Clean Room" look aligns perfectly with existing corporate portal standards, reinforcing the "Official internal utility" message.
- **High Information Density**: The medium-high density layout within the light theme allows for clear, long-form data management without the "Cave" feeling of a dark-mode-only system.

### Implementation Approach

- **Layout**: Clean, spacious sidebar navigation with a primary functional "Fortification Dashboard."
*   **Visual Weight**: Low-saturation surfaces punctuated by "Security Blue" and "Policy Green" accents.
*   **Typography Focus**: Heavy reliance on **Inter** for high-performance reading and **JetBrains Mono** for technical tokens.

## 10. User Journey Flows

### 10.1 Journey 1: Sarah's Bulk Fortification (Mass Creation)

*Goal: Secure 500+ payroll links in a single session with zero configuration errors.*

```mermaid
graph TD
    A["Sarah: Drops CSV Manifest into 'Clean Room'"] --> B{"Background Validation"}
    B -- "Internal DNS Match" --> C["System: Parallel Sharding & Encryption"]
    B -- "Non-Internal URL" --> D["Inline Warning: 'Verify Destination'"]
    C --> E["UI: Real-time 'Fortification' Success Ticks"]
    E --> F["Success: Download Branded Manifest"]
    F --> G["Contextual Action: 'Post to SharePoint' / 'Copy for Teams'"]
```

### 10.2 Journey 2: David's Seamless Navigation (Employee Click)

*Goal: Access a sensitive document with zero interstitial delay or "Redirecting..." pages.*

```mermaid
graph LR
    A["David: Clicks links.internal/pay-j23"] --> B{"HybridCache Hit?"}
    B -- "Yes (L1/L2)" --> C["Redirect: destination.internal/pay-details"]
    B -- "No" --> D["Citus: Distributed Shard Lookup"]
    D --> C
    C --> E["End: David reaches destination <50ms"]
    
    style E fill:#f0fdf4,stroke:#16a34a
```

### 10.3 Journey 3: Alex's Rapid Revocation (SecOps Emergency)

*Goal: Neutralize a compromised link globally across all shards in under 1 second.*

```mermaid
graph TD
    A["Alex: Receives Traffic Anomaly Alert"] --> B["Search Portal: Identify Target ShortCode"]
    B --> C["UI: High-Impact 'Revoke' Interaction"]
    C --> D["System: Write-Through Cache Inbound + DB Revoke"]
    D --> E["Status: 'Terminated' Visual Strikethrough"]
    E --> F["Audit: Auto-log 'Revoked by Alex' to Sharded Ledger"]
```

### Journey Patterns

- **The "Optimistic Update"**: When Sarah or Alex take an action (Create/Revoke), the UI updates *instantly* assuming success, while the backend syncs in the background (RFC 7807 for error handling).
- **The "Invisible Gateway"**: For David, the journey has zero persistent UI. The experience is defined by the absolute speed of the .NET 8 Minimal API.

### Flow Optimization Principles

- **Minimum Value Path**: Move Sarah from "Raw Link" to "Sharable Asset" in 2 clicks.
- **Error Prevention**: "Pre-flight" validation (DNS checks) happens *during* Sarah's paste action to prevent batch failures.

## 11. Component Strategy

### Design System Components

We leverage **Shadcn/ui** (Radix UI + Tailwind) for all foundational infrastructure. This allows our developers to focus on the custom "Sovereignty" features:

- **Registry Grid**: Using the `DataTable` primitive (TanStack Table) to handle Sarash's high-density link lists with server-side sorting/filtering.
- **System Actions**: Standardized `Button` variants (Primary: Secure Blue, Destructive: Revoke Red).
- **Commands**: Using the `Command` (FDK) palette for Sarah to perform rapid bulk searches across millions of links.
- **Feedback**: `Tooltips` and `Popovers` for explaining complex ISO-compliance metadata without cluttering the "Clean Room" UI.

### Custom Components

To fulfill our **"Defensive Confidence"** promise, we will build these high-trust React components:

#### 11.1 The "Fortify" Input Bar

- **Purpose**: Provide real-time security validation during link creation.
- **Anatomy**: A wide-format input field with an integrated "Validation Engine" on the right.
- **Interaction**: As Sarah pastes a URL, the bar shows inline animated **"Trust Ticks"** (Checkmarks) representing background DNS and internal-policy checks *before* she hits 'Create.'
- **States**: `Idle`, `Validating` (Subtle pulse), `Secure` (Green glow), `Policy-Violation` (Amber warning).

#### 11.2 The "Residency Seal" Badge

- **Purpose**: A high-visibility visual guarantee that the data is sharded and internal.
- **Mechanics**: A shield-shaped SVG badge with an integrated organizational logo.
- **Usage**: Displayed as a permanent status indicator next to every ShortCode to reinforce data sovereignty.

#### 11.3 The "Masked Link Card"

- **Purpose**: Securely display sensitive HR destinations in a shared audit view.
- **Behavior**: The destination URL is blurred/masked by default. Sarah must perform a **"Secure Reveal"** interaction (Eye icon) to view the full path, which is recorded in the audit log.
- **Quick-Actions**: Dedicated "Copy for Teams" and "Copy for Outlook" buttons that automatically include brand-compliant link previews.

#### 11.4 The "Spike Observer" (Mini-Sparkline)

- **Purpose**: Real-time request monitoring for Alex (SecOps).
- **Design**: A lightweight, high-refresh SVG sparkline showing request volume per shard over the last 60 seconds. High spikes trigger an immediate red "Revoke" button reveal.

### Component Implementation Strategy

- **Headless Foundation**: All custom components will be built as Radix-like primitives, ensuring absolute accessibility (ARIA labels, keyboard traps for models).
- **Tailwind Sync**: Styling is strictly bound to our `tailwind.config.js` theme tokens (Secure Blue, Policy Green).
- **RSC Optimization**: Core data components will use **React Server Components** to maintain our sub-50ms interaction goal while fetching large registries.

### Implementation Roadmap

- **Phase 1 (Core Environment)**: Fortify Input, Registry Grid (DataTable), and Base Actions.
- **Phase 2 (The Fortress Layer)**: Residency Seal, Masked Link Card, and SSO integration UI.
- **Phase 3 (Observability)**: Spike Observer and Advanced Audit Command Palette.

## 12. UX Patterns

### 12.1 Validation Patterns

- **The "Pre-emptive Shield"**: Validation is never a "Submit-and-Wait" experience. As Sarah types or pastes into any URL field, the UI provides real-time **"Trust Ticks"** or **"Risk Alerts"** to catch non-internal destinations before she even clicks 'Create.'
- **Bulk Recovery Pattern**: During a mass manifest upload, if 5 out of 500 links fail validation, the UI isolates those 5 in a dedicated **"Fix Bin"** while allowing the 495 successful links to be sharded and used immediately.

### 12.2 Navigation Patterns

- **Registry-to-Vault (Drill-Down)**: Users move from high-density registries to individual link details using a consistent **Side-Panel Overlay.** This prevents full page reloads and keeps Sarah’s scroll position in the primary list, maintaining her mental context.
- **Role-Scoped Command Palette**: The `Ctrl+K` command interface dynamically hides/shows actions based on Entra ID claims. Sarah won’t see "Global System Flush" options, keeping her interface uncluttered for HR tasks.

### 12.3 Confirmation Patterns

- **Optimistic Transactions**: For standard management actions (e.g., renaming a link or changing its department tag), the UI reflects the change **instantly.** If the Citus sharded write happens to fail, a non-blocking "Sync Error" toast appears with a single-click "Retry."
- **High-Stakes Checkpoint**: High-impact operations (like revoking a link with over 1,000 recent clicks) require a dedicated **"Neutralization Modal"** that displays the potential impact before Alex confirms.

### 12.4 Feedback & Status Patterns

- **Sovereignty Badging**: Every link in the UI is accompanied by its **"Residency Seal."** Secure, sharded internal links get the colored seal; any link pointing to an external domain is flagged with a high-visibility "External Gateway" warning.
- **Reaction Speed**: To match our architectural NFRs, every interactive element (buttons, tabs, filters) must provide visual feedback within **16ms (1 frame)** to ensure the "Fortress" feels as fast as it is secure.

## 13. Responsive Design & Accessibility

### 13.1 Responsive Strategy

- **Desktop (Primary)**: Optimized for Sarah’s high-density workflow. Features a persistent "Fortress Sidebar" and wide-format data tables with multi-select actions for bulk fortification.
- **Mobile (Emergency)**: A "Focused Response" view. The complex registries collapse into a vertical list of **"Security Cards."** Most importantly, the **Kill Switch** remains a high-visibility, thumb-accessible action for Alex’s rapid response.
- **Tablet (Auditing)**: A hybrid layout using Radix `Resizable` panels, allowing auditors to view a detailed "Security Proof" side-by-side with the link registry.

### 13.2 Breakpoint Strategy

We follow a **Desktop-First** approach tailored for enterprise hardware:
- **Desktop (L)**: 1024px and above (Full grid-density registry).
- **Dashboard (M)**: 768px to 1023px (Collapsed navigation, filtered data list).
- **Mobile (S)**: Below 767px (Single-column card view, floating "Fortify" action).

### 13.3 Accessibility Strategy

The platform targets **WCAG 2.1 Level AA** compliance, ensuring it meets the standards of a high-compliance corporate utility.
- **High-Contrast Semantics**: Every status badge (Secure, Revoked, Audit-Failure) is tested for 4.5:1 contrast against its background.
- **Keyboard-First Navigation**: Explicit "Focus Rings" and `Ctrl+K` command-palette shortcuts are built-in for power users who prefer keyboard-only interaction.
- **Screen Reader Clarity**: Custom components like the "Residency Seal" use explicit ARIA labels (e.g., `aria-label="ISO 27001 Residency Validated"`) so screen readers can accurately report security states.

### 13.4 Testing Strategy

- **Responsive Audit**: Manual validation on actual corporate-managed devices (Surface Pro, iPhone, Android) to ensure touch target sizes (min 44x44px).
- **A11y Audit**: Automated `axe-core` integration in the development pipeline, supplemented by manual screen-reader walkthroughs (VoiceOver/NVDA) for the primary "Bulk Upload" journey.
- **Color-Blindness Simulation**: Explicit testing for "Protanopia" and "Deuteranopia" to ensure the "Revoke Red" and "Policy Green" states remain distinguishable via iconography.

### Accessibility Considerations

- **WCAG AA Compliance**: All functional UI text must meet a minimum contrast ratio of 4.5:1 against its background.
- **Dual-Signal Icons**: Security states must never rely on color alone; every status change is accompanied by a specific icon (Shield for Secure, Warning for Expiring, Shield-Off for Revoked).

## 5. UX Pattern Analysis & Inspiration

### Inspiring Products Analysis

- **1Password / Password Vaults**: We will adopt the **"Secure Entry"** pattern where sensitive metadata (destination URLs) is masked by default. This reinforces the "Private" nature of the internal tool every time Sarah opens it.
- **Azure Portal / Enterprise Registries**: For the management dashboard, we’ll use the **"High-Density Grid"** pattern. HR Sarah needs to see 50+ links at once with clear, reactive filtering—not a playful "Social Media" style list.
- **GitHub / Security Logs**: We’ll emulate their **"Event Transparency"** pattern for Alex’s SecOps view, ensuring every revocation is clearly attributed, timestamped, and visually distinct.

### Transferable UX Patterns

- **Mask-to-Reveal**: Absolute requirement for ISO compliance during "Sarah's Secure Reveal" of sensitive internal endpoints within the portal.
- **Confidence Badges**: Using a distinct, high-trust "Security Green" badge for active/compliant links and "Warning Amber" for links expiring in <48 hours.
- **The "Fortified" Manifest**: A bulk-processing pattern that shows real-time validation checks (Internal DNS Check, SSO-Required Check) in real-time as Sarah's CSV uploads.

### Anti-Patterns to Avoid

- **Marketing-First UI**: Overly bubbly buttons or "Viral Analytics" charts that look like Bitly. That aesthetic undermines the "Fortress" message.
- **Non-Helpful Errors**: "Link not found" is a failure. We need: "Security Notice: This link was terminated by SecOps Policy [X]."
- **Click-Bait Dashboards**: Avoiding leaderboard-style analytics that encourage clicking over security. Focus instead on "Accessibility" and "Policy Compliance" stats.

### Design Inspiration Strategy

- **What to Adopt**: The "Management Registry" layout for the dashboard to maximize information density for Sarah.
- **What to Adapt**: The "Gateway Interstitial"—instead of a "Proceed with Caution" warning, we’ll use a **"Trusted Link Gateway"** that visually confirms "You are staying inside the organization’s firewall."
- **What to Avoid**: Any public-facing analytics or sharing features that might accidentally leak internal metadata outside the firewall.
